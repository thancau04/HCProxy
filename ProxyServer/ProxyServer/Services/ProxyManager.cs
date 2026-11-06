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

        private async Task HandleProxyAsync(int port, TcpListener listener, ProxyConfig config, CancellationToken cancellationToken)
        {
            try
            {
                while (!cancellationToken.IsCancellationRequested)
                {
                    var client = await listener.AcceptTcpClientAsync();
                    _ = Task.Run(() => HandleClientAsync(client, config, cancellationToken));
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in proxy on port {port}: {ex.Message}");
            }
        }

        private async Task HandleClientAsync(TcpClient client, ProxyConfig config, CancellationToken cancellationToken)
        {
            string status = "Allowed";
            try
            {
                IPEndPoint clientEndPoint = (IPEndPoint)client.Client.RemoteEndPoint;
                string clientIP = clientEndPoint.Address.ToString();
                int clientPort = clientEndPoint.Port;

                long limitInBytes = (long)config.BandwidthLimit * 1024 * 1024;
                long currentUsage = _portUsage.GetOrAdd(config.Port, 0);

                if (config.BandwidthLimit > 0 && currentUsage >= limitInBytes)
                {
                    Console.WriteLine($"[Quota] Port {config.Port} blocked. Usage: {currentUsage}/{limitInBytes} Bytes (Limit: {config.BandwidthLimit} MB)");

                    client.Close();
                    await _logger.SaveAsync(config.Port, clientIP, clientPort, "", "", "", "Blocked (Quota Exceeded)", cancellationToken);
                    return;
                }

                // --- 2. BỌC STREAM ĐỂ ĐẾM VÀ CẮT KẾT NỐI GIỮA CHỪNG ---
                using (var networkStream = client.GetStream())
                using (var clientStream = new MeteredStream(networkStream, (bytes) =>
                {
                    // 1. Cộng dồn dung lượng
                    long newTotal = _portUsage.AddOrUpdate(config.Port, bytes, (k, v) => v + bytes);

                    // 2. TÍNH TOÁN GIỚI HẠN (MB -> Bytes)
                    long limitInBytes = (long)config.BandwidthLimit * 1024 * 1024;

                    // 3. KIỂM TRA NGAY LẬP TỨC
                    if (config.BandwidthLimit > 0 && newTotal >= limitInBytes)
                    {
                        // Nếu vượt quá giới hạn -> CẮT CỨNG KẾT NỐI
                        // Việc close client sẽ khiến các hàm ReadAsync/WriteAsync bên dưới
                        // ném ra Exception và dừng vòng lặp ngay lập tức.
                        try
                        {
                            client.Close();
                            client.Dispose();
                        }
                        catch { }

                        Console.WriteLine($"[Quota] Cut connection mid-stream on port {config.Port}. Usage: {newTotal}/{limitInBytes}");
                    }
                }))
                {
                    // Từ đoạn này trở xuống, tất cả hàm dùng 'clientStream' (kiểu Stream)

                    var buffer = new byte[4096];
                    int bytesRead = await clientStream.ReadAsync(buffer, 0, buffer.Length, cancellationToken);
                    if (bytesRead == 0)
                    {
                        status = "Blocked (Empty Request)";
                        await _logger.SaveAsync(config.Port, clientIP, clientPort, "", "", "", status, cancellationToken);
                        return;
                    }

                    string request = Encoding.ASCII.GetString(buffer, 0, bytesRead);
                    if (string.IsNullOrEmpty(request))
                    {
                        status = "Blocked (Empty Request)";
                        await _logger.SaveAsync(config.Port, clientIP, clientPort, "", "", "", status, cancellationToken);
                        return;
                    }

                    string domain = ExtractDomain(request);
                    string method = ExtractMethod(request);
                    Console.WriteLine($"Received request: Method={method}, Domain={domain}");

                    if (config.AllowedMethods.Any() && method != "CONNECT" && !config.AllowedMethods.Contains(method))
                    {
                        await SendResponseAsync(clientStream, "HTTP/1.1 403 Forbidden\r\n\r\nMethod not allowed.", cancellationToken);
                        status = "Blocked (Method)";
                        await _logger.SaveAsync(config.Port, clientIP, clientPort, domain, method, request, status, cancellationToken);
                        return;
                    }

                    if (config.UseWhitelistMode)
                    {
                        if (config.AllowedDomains.Any() && !config.IsDomainAllowed(domain))
                        {
                            await SendResponseAsync(clientStream, "HTTP/1.1 403 Forbidden\r\n\r\nDomain not in whitelist.", cancellationToken);
                            status = "Blocked (Whitelist)";
                            await _logger.SaveAsync(config.Port, clientIP, clientPort, domain, method, request, status, cancellationToken);
                            return;
                        }
                    }
                    else
                    {
                        if (config.IsDomainBlocked(domain))
                        {
                            await SendResponseAsync(clientStream, "HTTP/1.1 403 Forbidden\r\n\r\nDomain blocked.", cancellationToken);
                            status = "Blocked (Blacklist)";
                            await _logger.SaveAsync(config.Port, clientIP, clientPort, domain, method, request, status, cancellationToken);
                            return;
                        }
                    }

                    var now = DateTime.Now.TimeOfDay;
                    if (config.AllowedTime.Start != TimeSpan.Zero && config.AllowedTime.End != TimeSpan.Zero)
                    {
                        if (now < config.AllowedTime.Start || now > config.AllowedTime.End)
                        {
                            await SendResponseAsync(clientStream, "HTTP/1.1 403 Forbidden\r\n\r\nAccess outside allowed time.", cancellationToken);
                            status = "Blocked (Time)";
                            await _logger.SaveAsync(config.Port, clientIP, clientPort, domain, method, request, status, cancellationToken);
                            return;
                        }
                    }

                    if (config.IsForwardEnabled && config.ParseForwardProxy() is var (forwardHost, forwardPort, username, password))
                    {
                        status = $"Forwarded to {forwardHost}:{forwardPort}";
                        if (method == "CONNECT")
                        {
                            await HandleConnectForwardAsync(client, clientStream, forwardHost, forwardPort, username, password, domain, cancellationToken);
                        }
                        else
                        {
                            await ForwardHttpRequestForwardAsync(clientStream, request, forwardHost, forwardPort, username, password, cancellationToken);
                        }
                    }
                    else
                    {
                        if (method == "CONNECT")
                        {
                            await HandleConnectRequestAsync(client, clientStream, domain, cancellationToken);
                        }
                        else
                        {
                            await ForwardHttpRequestAsync(clientStream, request, domain, cancellationToken);
                        }
                    }

                    if (!string.IsNullOrEmpty(domain)) await _logger.SaveAsync(config.Port, clientIP, clientPort, domain, method, request, status, cancellationToken);
                }
            }
            catch (Exception ex)
            {
                // Console.WriteLine($"Error handling client: {ex.Message}");
            }
        }

        // Đã đổi NetworkStream -> Stream để tương thích với MeteredStream
        private async Task HandleConnectForwardAsync(TcpClient client, Stream clientStream, string forwardHost, int forwardPort, string username, string password, string targetDomain, CancellationToken cancellationToken)
        {
            try
            {
                string response = "HTTP/1.1 200 Connection Established\r\n\r\n";
                byte[] responseBytes = Encoding.ASCII.GetBytes(response);
                await clientStream.WriteAsync(responseBytes, 0, responseBytes.Length, cancellationToken);
                await clientStream.FlushAsync(cancellationToken);
                Console.WriteLine($"Sent Connection Established to client for forwarding to {forwardHost}:{forwardPort} (target: {targetDomain})");

                using (var forwardClient = new TcpClient())
                {
                    await forwardClient.ConnectAsync(forwardHost, forwardPort, cancellationToken);
                    Console.WriteLine($"Connected to forward proxy {forwardHost}:{forwardPort}");

                    using (var forwardStream = forwardClient.GetStream())
                    {
                        string connectRequest = $"CONNECT {targetDomain}:443 HTTP/1.1\r\n" +
                                                $"Host: {targetDomain}:443\r\n";
                        if (!string.IsNullOrEmpty(username) && !string.IsNullOrEmpty(password))
                        {
                            string auth = Convert.ToBase64String(Encoding.ASCII.GetBytes($"{username}:{password}"));
                            connectRequest += $"Proxy-Authorization: Basic {auth}\r\n";
                        }
                        connectRequest += "\r\n";

                        byte[] connectBytes = Encoding.ASCII.GetBytes(connectRequest);
                        await forwardStream.WriteAsync(connectBytes, 0, connectBytes.Length, cancellationToken);
                        await forwardStream.FlushAsync(cancellationToken);
                        Console.WriteLine($"Sent CONNECT {targetDomain}:443 to forward proxy {forwardHost}:{forwardPort}");

                        byte[] buffer = new byte[4096];
                        int bytesRead = await forwardStream.ReadAsync(buffer, 0, buffer.Length, cancellationToken);
                        string proxyResponse = Encoding.ASCII.GetString(buffer, 0, bytesRead);
                        if (!proxyResponse.Contains("200"))
                        {
                            Console.WriteLine($"Forward proxy {forwardHost}:{forwardPort} rejected CONNECT request: {proxyResponse}");
                            await SendResponseAsync(clientStream, "HTTP/1.1 502 Bad Gateway\r\n\r\nForward proxy rejected CONNECT request.", cancellationToken);
                            return;
                        }
                        Console.WriteLine($"Received 200 Connection Established from forward proxy {forwardHost}:{forwardPort}");

                        var clientToForward = Task.Run(() => TransferDataAsync(clientStream, forwardStream, cancellationToken));
                        var forwardToClient = Task.Run(() => TransferDataAsync(forwardStream, clientStream, cancellationToken));
                        await Task.WhenAll(clientToForward, forwardToClient);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"HTTPS forward error to {forwardHost}:{forwardPort} for {targetDomain}: {ex.Message}");
                await SendResponseAsync(clientStream, $"HTTP/1.1 502 Bad Gateway\r\n\r\nForward proxy error: {ex.Message}", cancellationToken);
            }
        }

        // Đã đổi NetworkStream -> Stream
        private async Task ForwardHttpRequestForwardAsync(Stream clientStream, string request, string forwardHost, int forwardPort, string username, string password, CancellationToken cancellationToken)
        {
            try
            {
                using (var forwardClient = new TcpClient())
                {
                    await forwardClient.ConnectAsync(forwardHost, forwardPort, cancellationToken);
                    Console.WriteLine($"Connected to forward proxy {forwardHost}:{forwardPort}");

                    using (var forwardStream = forwardClient.GetStream())
                    {
                        string modifiedRequest = request;
                        if (!string.IsNullOrEmpty(username) && !string.IsNullOrEmpty(password))
                        {
                            string auth = Convert.ToBase64String(Encoding.ASCII.GetBytes($"{username}:{password}"));
                            modifiedRequest = request.Insert(request.IndexOf("\r\n") + 2, $"Proxy-Authorization: Basic {auth}\r\n");
                        }

                        byte[] requestBytes = Encoding.ASCII.GetBytes(modifiedRequest);
                        await forwardStream.WriteAsync(requestBytes, 0, requestBytes.Length, cancellationToken);
                        await forwardStream.FlushAsync(cancellationToken);
                        Console.WriteLine($"Sent HTTP request to forward proxy {forwardHost}:{forwardPort}");

                        byte[] buffer = new byte[4096];
                        int bytesRead;
                        while ((bytesRead = await forwardStream.ReadAsync(buffer, 0, buffer.Length, cancellationToken)) > 0)
                        {
                            await clientStream.WriteAsync(buffer, 0, bytesRead, cancellationToken);
                            await clientStream.FlushAsync(cancellationToken);
                            Console.WriteLine($"Forwarded {bytesRead} bytes to client from {forwardHost}:{forwardPort}");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"HTTP forward error to {forwardHost}:{forwardPort}: {ex.Message}");
                await SendResponseAsync(clientStream, $"HTTP/1.1 502 Bad Gateway\r\n\r\nForward proxy error: {ex.Message}", cancellationToken);
            }
        }

        private string ExtractDomain(string request)
        {
            try
            {
                string[] lines = request.Split(new[] { "\r\n", "\n" }, StringSplitOptions.None);
                string firstLine = lines[0];

                if (firstLine.StartsWith("CONNECT"))
                {
                    string[] parts = firstLine.Split(' ')[1].Split(':');
                    return parts[0].Trim();
                }

                foreach (string line in lines)
                {
                    if (line.StartsWith("Host:", StringComparison.OrdinalIgnoreCase))
                    {
                        return line.Substring(5).Trim();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error extracting domain: {ex.Message}");
            }
            return string.Empty;
        }

        private string ExtractMethod(string request)
        {
            try
            {
                string[] lines = request.Split(new[] { "\r\n", "\n" }, StringSplitOptions.None);
                string firstLine = lines[0];
                return firstLine.Split(' ')[0].Trim().ToUpper();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error extracting method: {ex.Message}");
            }
            return string.Empty;
        }

        // Đã đổi NetworkStream -> Stream
        private async Task HandleConnectRequestAsync(TcpClient client, Stream clientStream, string domain, CancellationToken cancellationToken)
        {
            try
            {
                string response = "HTTP/1.1 200 Connection Established\r\n\r\n";
                byte[] responseBytes = Encoding.ASCII.GetBytes(response);
                await clientStream.WriteAsync(responseBytes, 0, responseBytes.Length, cancellationToken);
                await clientStream.FlushAsync(cancellationToken);
                Console.WriteLine($"Sent Connection Established to client for {domain}");

                using (var targetClient = new TcpClient())
                {
                    await targetClient.ConnectAsync(domain, 443, cancellationToken);
                    Console.WriteLine($"Connected to target {domain}:443");

                    using (var targetStream = targetClient.GetStream())
                    {
                        var clientToServer = Task.Run(() => TransferDataAsync(clientStream, targetStream, cancellationToken));
                        var serverToClient = Task.Run(() => TransferDataAsync(targetStream, clientStream, cancellationToken));

                        await Task.WhenAll(clientToServer, serverToClient);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"HTTPS forward error for {domain}: {ex.Message}");
            }
        }

        // Đã đổi NetworkStream -> Stream
        private async Task TransferDataAsync(Stream source, Stream destination, CancellationToken cancellationToken)
        {
            try
            {
                byte[] buffer = new byte[4096];
                int bytesRead;
                while ((bytesRead = await source.ReadAsync(buffer, 0, buffer.Length, cancellationToken)) > 0)
                {
                    await destination.WriteAsync(buffer, 0, bytesRead, cancellationToken);
                    await destination.FlushAsync(cancellationToken);
                }
            }
            catch
            {
            }
        }

        // Đã đổi NetworkStream -> Stream
        private async Task ForwardHttpRequestAsync(Stream clientStream, string request, string domain, CancellationToken cancellationToken)
        {
            try
            {
                var targetHost = domain;
                var targetPort = 80;

                var requestLines = request.Split(new[] { "\r\n" }, StringSplitOptions.RemoveEmptyEntries);
                if (requestLines.Length == 0) return;

                var firstLineParts = requestLines[0].Split(' ');
                if (firstLineParts.Length < 3) return;

                var newRequest = new StringBuilder();
                newRequest.AppendLine($"{firstLineParts[0]} http://{targetHost}{firstLineParts[1]} {firstLineParts[2]}");

                bool hasHostHeader = false;
                for (int i = 1; i < requestLines.Length; i++)
                {
                    if (requestLines[i].StartsWith("Host:", StringComparison.OrdinalIgnoreCase))
                    {
                        newRequest.AppendLine($"Host: {targetHost}");
                        hasHostHeader = true;
                    }
                    else if (!requestLines[i].StartsWith("Proxy-", StringComparison.OrdinalIgnoreCase))
                    {
                        newRequest.AppendLine(requestLines[i]);
                    }
                }

                if (!hasHostHeader)
                {
                    newRequest.AppendLine($"Host: {targetHost}");
                }

                newRequest.AppendLine();

                using (var targetClient = new TcpClient())
                {
                    var addresses = await Dns.GetHostAddressesAsync(targetHost);
                    if (addresses.Length == 0)
                    {
                        await SendResponseAsync(clientStream, "HTTP/1.1 502 Bad Gateway\r\n\r\nFailed to resolve target host.", cancellationToken);
                        return;
                    }

                    await targetClient.ConnectAsync(addresses[0], targetPort, cancellationToken);
                    Console.WriteLine($"Connected to target {targetHost}:{targetPort}");

                    using (var targetStream = targetClient.GetStream())
                    {
                        byte[] requestBytes = Encoding.ASCII.GetBytes(newRequest.ToString());
                        await targetStream.WriteAsync(requestBytes, 0, requestBytes.Length, cancellationToken);
                        await targetStream.FlushAsync(cancellationToken);
                        Console.WriteLine($"Sent HTTP request to {targetHost}");

                        byte[] buffer = new byte[4096];
                        int bytesRead;
                        while ((bytesRead = await targetStream.ReadAsync(buffer, 0, buffer.Length, cancellationToken)) > 0)
                        {
                            await clientStream.WriteAsync(buffer, 0, bytesRead, cancellationToken);
                            await clientStream.FlushAsync(cancellationToken);
                            Console.WriteLine($"Forwarded {bytesRead} bytes to client from {targetHost}");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"HTTP forward error for {domain}: {ex}");
                try
                {
                    await SendResponseAsync(clientStream, $"HTTP/1.1 502 Bad Gateway\r\n\r\nProxy error: {ex.Message}", cancellationToken);
                }
                catch { }
            }
        }

        // Đã đổi NetworkStream -> Stream
        private async Task SendResponseAsync(Stream stream, string response, CancellationToken cancellationToken)
        {
            byte[] responseBytes = Encoding.ASCII.GetBytes(response);
            await stream.WriteAsync(responseBytes, 0, responseBytes.Length, cancellationToken);
            await stream.FlushAsync(cancellationToken);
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

    // Class hỗ trợ đếm dung lượng, kế thừa từ Stream
    public class MeteredStream : Stream
    {
        private readonly Stream _baseStream;
        private readonly Action<int> _onBytesTransferred;

        public MeteredStream(Stream baseStream, Action<int> onBytesTransferred)
        {
            _baseStream = baseStream;
            _onBytesTransferred = onBytesTransferred;
        }

        public override async Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
        {
            int read = await _baseStream.ReadAsync(buffer, offset, count, cancellationToken);
            if (read > 0) _onBytesTransferred(read); // Cộng dung lượng chiều Upload
            return read;
        }

        public override async Task WriteAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
        {
            await _baseStream.WriteAsync(buffer, offset, count, cancellationToken);
            _onBytesTransferred(count); // Cộng dung lượng chiều Download
        }

        public override bool CanRead => _baseStream.CanRead;
        public override bool CanSeek => _baseStream.CanSeek;
        public override bool CanWrite => _baseStream.CanWrite;
        public override long Length => _baseStream.Length;
        public override long Position { get => _baseStream.Position; set => _baseStream.Position = value; }
        public override void Flush() => _baseStream.Flush();
        public override int Read(byte[] buffer, int offset, int count) => _baseStream.Read(buffer, offset, count);
        public override long Seek(long offset, SeekOrigin origin) => _baseStream.Seek(offset, origin);
        public override void SetLength(long value) => _baseStream.SetLength(value);
        public override void Write(byte[] buffer, int offset, int count) => _baseStream.Write(buffer, offset, count);

        protected override void Dispose(bool disposing)
        {
            if (disposing) _baseStream.Dispose();
            base.Dispose(disposing);
        }
    }
}
