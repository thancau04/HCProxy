using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ProxyServer.Data;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace ProxyServer.Services
{
    public class ProxyManager : IDisposable
    {
        private readonly ConcurrentDictionary<int, (TcpListener Listener, ProxyConfig Config, CancellationTokenSource Cts)> _activeListeners;

        // Thêm biến lưu trữ dung lượng đã dùng (Key: Port, Value: TotalBytes)
        private readonly ConcurrentDictionary<int, long> _portUsage = new ConcurrentDictionary<int, long>();

        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ProxyLogger _logger;
        private IPAddress _localIp;
        private bool _disposed = false;

        public ProxyManager(IServiceScopeFactory scopeFactory, ProxyLogger logger)
        {
            _activeListeners = new ConcurrentDictionary<int, (TcpListener Listener, ProxyConfig Config, CancellationTokenSource Cts)>();
            _scopeFactory = scopeFactory;
            _logger = logger;
            UpdateLocalIp();
            Task.Run(() => RestoreRunningProxiesAsync()).GetAwaiter().GetResult();
        }

        // Hàm hỗ trợ reset dung lượng (gọi từ Controller khi gia hạn gói)
        public void ResetUsage(int port)
        {
            _portUsage.AddOrUpdate(port, 0, (k, v) => 0);
            Console.WriteLine($"[Quota] Reset usage for port {port}");
        }

        public async Task<List<(string IpAddress, string InterfaceName)>> GetAvailableNetworkInterfacesAsync()
        {
            var interfaces = new List<(string IpAddress, string InterfaceName)>();
            try
            {
                var networkInterfaces = System.Net.NetworkInformation.NetworkInterface.GetAllNetworkInterfaces();
                var activeInterfaces = networkInterfaces
                    .Where(n => n.OperationalStatus == System.Net.NetworkInformation.OperationalStatus.Up &&
                               n.NetworkInterfaceType != System.Net.NetworkInformation.NetworkInterfaceType.Loopback &&
                               !n.Name.StartsWith("VMware") &&
                               !n.Name.StartsWith("Virtual"));

                foreach (var networkInterface in activeInterfaces)
                {
                    var ipProperties = networkInterface.GetIPProperties();
                    var ipAddress = ipProperties.UnicastAddresses
                        .FirstOrDefault(ip => ip.Address.AddressFamily == AddressFamily.InterNetwork)?.Address;

                    if (ipAddress != null)
                    {
                        interfaces.Add((ipAddress.ToString(), networkInterface.Name));
                    }
                }
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Failed to retrieve network interfaces: {ex.Message}", ex);
            }
            return interfaces;
        }

        public async Task<bool> SetSelectedNetworkInterfaceAsync(string ipAddress, string interfaceName)
        {
            using var scope = _scopeFactory.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<ProxyDbContext>();

            try
            {
                if (!IPAddress.TryParse(ipAddress, out var parsedIp) ||
                    !GetAvailableNetworkInterfacesAsync().Result.Any(i => i.IpAddress == ipAddress))
                {
                    throw new ArgumentException("Invalid or unavailable IP address.");
                }

                var config = await dbContext.NetworkInterfaceConfigs.FirstOrDefaultAsync();
                if (config == null)
                {
                    config = new NetworkInterfaceConfig
                    {
                        SelectedIp = ipAddress,
                        InterfaceName = interfaceName
                    };
                    dbContext.NetworkInterfaceConfigs.Add(config);
                }
                else
                {
                    config.SelectedIp = ipAddress;
                    config.InterfaceName = interfaceName;
                }
                await dbContext.SaveChangesAsync();
                _localIp = IPAddress.Parse(ipAddress);
                await RestartAllListenersAsync();

                return true;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Failed to set network interface: {ex.Message}", ex);
            }
        }

        private async Task RestartAllListenersAsync()
        {
            var runningProxies = _activeListeners.ToList();
            foreach (var proxyEntry in _activeListeners)
            {
                try
                {
                    proxyEntry.Value.Cts.Cancel();
                    proxyEntry.Value.Listener.Stop();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Failed to stop listener on port {proxyEntry.Key}: {ex.Message}");
                }
            }
            _activeListeners.Clear();

            foreach (var proxy in runningProxies)
            {
                try
                {
                    var listener = new TcpListener(_localIp, proxy.Key);
                    listener.Start();
                    var cts = new CancellationTokenSource();
                    _activeListeners.TryAdd(proxy.Key, (listener, proxy.Value.Config, cts));
                    _ = Task.Run(() => HandleProxyAsync(proxy.Key, listener, proxy.Value.Config, cts.Token));
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Failed to restart proxy on port {proxy.Key}: {ex.Message}");
                }
            }
        }

        private void UpdateLocalIp()
        {
            using var scope = _scopeFactory.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<ProxyDbContext>();

            var config = dbContext.NetworkInterfaceConfigs.FirstOrDefault();
            if (config != null && IPAddress.TryParse(config.SelectedIp, out var selectedIp))
            {
                _localIp = selectedIp;
                return;
            }
            try
            {
                var networkInterfaces = System.Net.NetworkInformation.NetworkInterface.GetAllNetworkInterfaces();
                var activeInterfaces = networkInterfaces
                    .Where(n => n.OperationalStatus == System.Net.NetworkInformation.OperationalStatus.Up &&
                               n.NetworkInterfaceType != System.Net.NetworkInformation.NetworkInterfaceType.Loopback &&
                               !n.Name.StartsWith("VMware") &&
                               !n.Name.StartsWith("Virtual"));

                foreach (var networkInterface in activeInterfaces)
                {
                    var ipProperties = networkInterface.GetIPProperties();
                    var ipAddress = ipProperties.UnicastAddresses
                        .FirstOrDefault(ip => ip.Address.AddressFamily == AddressFamily.InterNetwork)?.Address;

                    if (ipAddress != null)
                    {
                        _localIp = ipAddress;
                        Console.WriteLine($"Selected default IP: {_localIp} from interface: {networkInterface.Name}");
                        return;
                    }
                }
                throw new InvalidOperationException("Could not find a valid local IPv4 address.");
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Failed to determine local IP address: {ex.Message}", ex);
            }
        }

        private async Task RestoreRunningProxiesAsync()
        {
            using var scope = _scopeFactory.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<ProxyDbContext>();

            var proxies = await dbContext.Proxies.Where(p => p.IsRunning).ToListAsync();
            foreach (var proxy in proxies)
            {
                try
                {
                    var listener = new TcpListener(_localIp, proxy.Port);
                    listener.Start();

                    var config = new ProxyConfig(proxy);
                    var cts = new CancellationTokenSource();
                    _activeListeners.TryAdd(proxy.Port, (listener, config, cts));

                    config.IsRunning = true;
                    _ = Task.Run(() => HandleProxyAsync(proxy.Port, listener, config, cts.Token));
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Failed to restore proxy on port {proxy.Port}: {ex.Message}");
                }
            }
        }

        public async Task<bool> CreateProxyAsync(int port, int userId)
        {
            using var scope = _scopeFactory.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<ProxyDbContext>();

            var existingProxy = await dbContext.Proxies.FirstOrDefaultAsync(p => p.Port == port);
            if (existingProxy != null)
            {
                if (existingProxy.UserId != userId)
                    throw new InvalidOperationException($"Port {port} has already been used by another user.");
                else
                    throw new InvalidOperationException($"Port {port} already exists. Please create with another port.");
            }

            try
            {
                var proxy = new Proxy
                {
                    UserId = userId,
                    Port = port,
                    AllowedDomains = JsonSerializer.Serialize(new List<string>()),
                    BlockedDomains = JsonSerializer.Serialize(new List<string>()),
                    UseWhitelistMode = false,
                    AllowedMethods = JsonSerializer.Serialize(new List<string>()),
                    BandwidthLimit = 0,
                    StartTime = null,
                    EndTime = null,
                    IsRunning = false,
                    ForwardProxy = null,
                    IsForwardEnabled = false
                };

                dbContext.Proxies.Add(proxy);
                await dbContext.SaveChangesAsync();

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to create proxy on port {port}: {ex.Message}", ex);
            }
        }

        public async Task<bool> StartProxyAsync(int port, int userId)
        {
            using var scope = _scopeFactory.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<ProxyDbContext>();

            var dbProxy = await dbContext.Proxies.FirstOrDefaultAsync(p => p.Port == port);
            if (dbProxy == null)
                throw new InvalidOperationException($"Port {port} not found in database.");

            if (dbProxy.UserId != userId)
                throw new InvalidOperationException($"You are not the owner of port {port}.");

            if (dbProxy.IsRunning && _activeListeners.ContainsKey(port))
                return false;

            try
            {
                if (_activeListeners.TryRemove(port, out var existing))
                {
                    existing.Cts.Cancel();
                    existing.Listener.Stop();
                }
// Khởi tạo điểm lắng nghe (Socket Binding & Listening):
// Hệ thống dùng lớp TcpListener(_localIp, port) để yêu cầu Hệ điều hành cấp phát một cổng mạng vật lý và chuyển cổng đó sang trạng thái LISTEN.
                var listener = new TcpListener(_localIp, port);
                listener.Start();
// Sau khi Socket đã mở thành công ở chế độ Lắng nghe, service tạo ra một ProxyConfig mới và một TokenSource (cts) để quản lý vòng đời của tác vụ xử lý proxy này
                var config = new ProxyConfig(dbProxy);
                var cts = new CancellationTokenSource();
                _activeListeners.TryAdd(port, (listener, config, cts));
// Cập nhật trạng thái IsRunning trong Cả hai nơi: Config và Database
                config.IsRunning = true;
                dbProxy.IsRunning = true;
                await dbContext.SaveChangesAsync();
// Khởi tạo luồng xử lý (Asynchronous Proxy Handling):
// Hàm HandleProxyAsync được gọi trong một luồng riêng biệt (_ = Task.Run(...)). Luồng này sẽ tiếp tục chạy nền để lắng nghe và xử lý các kết nối đến cổng proxy đã mở.
                _ = Task.Run(() => HandleProxyAsync(port, listener, config, cts.Token));

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to start proxy on port {port}: {ex.Message}", ex);
            }
        }

        public async Task<bool> StopProxyAsync(int port, int userId)
        {
            using var scope = _scopeFactory.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<ProxyDbContext>();

            var dbProxy = await dbContext.Proxies.FirstOrDefaultAsync(p => p.Port == port);
            if (dbProxy == null)
                throw new InvalidOperationException($"Port {port} not found in database.");

            if (dbProxy.UserId != userId)
                throw new InvalidOperationException($"You are not the owner of port {port}.");

            if (!_activeListeners.TryRemove(port, out var proxyEntry))
                return false;

            try
            {
                proxyEntry.Cts.Cancel();
                proxyEntry.Listener.Stop();
                proxyEntry.Config.IsRunning = false;
                dbProxy.IsRunning = false;
                await dbContext.SaveChangesAsync();

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to stop proxy on port {port}: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> RemoveProxyAsync(int port, int userId)
        {
            using var scope = _scopeFactory.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<ProxyDbContext>();

            var dbProxy = await dbContext.Proxies.FirstOrDefaultAsync(p => p.Port == port);
            if (dbProxy == null)
                throw new InvalidOperationException($"Port {port} not found in database.");

            if (dbProxy.UserId != userId)
                throw new InvalidOperationException($"You are not the owner of port {port}.");

            if (_activeListeners.TryRemove(port, out var proxyEntry))
            {
                proxyEntry.Cts.Cancel();
                proxyEntry.Listener.Stop();
            }

            try
            {
                dbContext.Proxies.Remove(dbProxy);
                await dbContext.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to remove proxy on port {port}: {ex.Message}");
                return false;
            }
        }

        public async Task DeleteProxyAsync(int port, int userId)
        {
            using var scope = _scopeFactory.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<ProxyDbContext>();

            var dbProxy = await dbContext.Proxies.FirstOrDefaultAsync(p => p.Port == port);
            if (dbProxy == null)
                throw new InvalidOperationException($"Port {port} not found in database.");

            if (dbProxy.UserId != userId)
                throw new InvalidOperationException($"You are not the owner of port {port}.");

            // Try to remove from active listeners, but don't throw if not found
            if (_activeListeners.TryRemove(port, out var proxyEntry))
            {
                try
                {
                    proxyEntry.Cts.Cancel();
                    proxyEntry.Listener.Stop();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Failed to stop TcpListener for port {port}: {ex.Message}");
                }
            }
        }

        public ProxyConfig GetConfig(int port)
        {
            if (_activeListeners.TryGetValue(port, out var proxyEntry))
                return proxyEntry.Config;

            using var scope = _scopeFactory.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<ProxyDbContext>();
            var proxy = dbContext.Proxies.FirstOrDefault(p => p.Port == port);
            return proxy != null ? new ProxyConfig(proxy) : null;
        }

        public TcpListener GetListener(int port)
        {
            return _activeListeners.TryGetValue(port, out var proxy) ? proxy.Listener : null;
        }

        public async Task<List<(int Port, bool IsRunning, int UserId)>> GetProxyInfo()
        {
            using var scope = _scopeFactory.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<ProxyDbContext>();

            var proxies = await dbContext.Proxies
                .Select(p => new { p.Port, p.IsRunning, p.UserId })
                .ToListAsync();
            return proxies.Select(p => (p.Port, p.IsRunning, p.UserId)).ToList();
        }

        public Dictionary<string, string> GetServerInfo()
        {
            var info = new Dictionary<string, string>();
            string hostName = Dns.GetHostName();
            string selectedIp = null;

            try
            {
                using var scope = _scopeFactory.CreateScope();
                var dbContext = scope.ServiceProvider.GetRequiredService<ProxyDbContext>();
                var config = dbContext.NetworkInterfaceConfigs.FirstOrDefault();
                selectedIp = config?.SelectedIp;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to retrieve selected IP from NetworkInterfaceConfig: {ex.Message}");
            }

            if (string.IsNullOrEmpty(selectedIp))
            {
                try
                {
                    var networkInterfaces = System.Net.NetworkInformation.NetworkInterface.GetAllNetworkInterfaces();
                    var activeInterfaces = networkInterfaces
                        .Where(n => n.OperationalStatus == System.Net.NetworkInformation.OperationalStatus.Up &&
                                   n.NetworkInterfaceType != System.Net.NetworkInformation.NetworkInterfaceType.Loopback &&
                                   !n.Name.StartsWith("VMware") &&
                                   !n.Name.StartsWith("Virtual"));

                    foreach (var networkInterface in activeInterfaces)
                    {
                        var ipProperties = networkInterface.GetIPProperties();
                        var ipAddress = ipProperties.UnicastAddresses
                            .FirstOrDefault(ip => ip.Address.AddressFamily == AddressFamily.InterNetwork)?.Address;

                        if (ipAddress != null)
                        {
                            selectedIp = ipAddress.ToString();
                            break;
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Failed to determine default IP: {ex.Message}");
                }
            }

            info["HostName"] = hostName;
            info["IP"] = selectedIp ?? "N/A";
            return info;
        }

        public async Task<bool> ValidateTokenAsync(string token, int port)
        {
            using var scope = _scopeFactory.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<ProxyDbContext>();

            var proxy = await dbContext.Proxies
                .Include(p => p.User)
                .FirstOrDefaultAsync(p => p.Port == port);
            return proxy != null && proxy.User.Token == token;
        }

        public string GetLocalIp()
        {
            if (_localIp == null)
                throw new InvalidOperationException("Local IP address is not initialized.");
            return _localIp.ToString();
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!_disposed)
            {
                if (disposing)
                {
                    foreach (var proxyEntry in _activeListeners)
                    {
                        try
                        {
                            proxyEntry.Value.Cts.Cancel();
                            proxyEntry.Value.Listener.Stop();
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Failed to stop TcpListener for port {proxyEntry.Key}: {ex.Message}");
                        }
                    }
                    _activeListeners.Clear();
                }
                _disposed = true;
            }
        }

        ~ProxyManager()
        {
            Dispose(false);
        }
    }
}
