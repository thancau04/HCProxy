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
