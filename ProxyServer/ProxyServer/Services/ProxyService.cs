using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using ProxyServer.Data;
using System;
using System.Diagnostics;
using System.Net.Sockets;
using System.Net;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ProxyServer.Services
{
    public class ProxyService : BackgroundService
    {
        private readonly ProxyManager _manager;
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<ProxyService> _logger;

        public ProxyService(ProxyManager manager, IServiceScopeFactory scopeFactory, ILogger<ProxyService> logger)
        {
            _manager = manager;
            _scopeFactory = scopeFactory;
            _logger = logger;
        }
        public enum DomainMode
        {
            Normal,  // Không chặn domain nào
            Black,   // Chặn domain trong blockedDomains, cho phép tất cả domain khác
            White    // Chỉ cho phép domain trong allowedDomains, chặn tất cả domain khác
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
//            using var scope = _scopeFactory.CreateScope();
//            var dbContext = scope.ServiceProvider.GetRequiredService<ProxyDbContext>();

//            var proxies = await dbContext.Proxies.ToListAsync();
//            foreach (var dbProxy in proxies)
//            {
//                if (dbProxy.IsRunning)
//                {
//                    await _manager.CreateProxyAsync(dbProxy.Port, dbProxy.UserId);
//                }
//            }

//            while (!stoppingToken.IsCancellationRequested)
//            {
//                foreach (var proxyInfo in await _manager.GetProxyInfo())
//                {
//                    int port = proxyInfo.Port;
//                    if (!proxyInfo.IsRunning)
//                        continue;

//                    var listener = _manager.GetListener(port);
//                    if (listener == null || !listener.Pending())
//                        continue;

//                    TcpClient client = await listener.AcceptTcpClientAsync();
//#pragma warning disable CS4014
//                    Task.Run(() => HandleClientAsync(client, port, stoppingToken), stoppingToken);
//#pragma warning restore CS4014
//                }

//                await Task.Delay(100, stoppingToken);
//            }

            while (!stoppingToken.IsCancellationRequested)
            {
                await Task.Delay(1000, stoppingToken); // Delay để giữ service chạy
            }
        }

        private async Task HandleClientAsync(TcpClient client, int port, CancellationToken stoppingToken)
        {
            try
            {
                var config = _manager.GetConfig(port);
                if (config == null)
                    return;

                using (client)
                using (NetworkStream clientStream = client.GetStream())
                {
                    IPEndPoint clientEndPoint = (IPEndPoint)client.Client.RemoteEndPoint;
                    string clientIP = clientEndPoint.Address.ToString();
                    int clientPort = clientEndPoint.Port;

                    byte[] buffer = new byte[4096];
                    int bytesRead = await clientStream.ReadAsync(buffer, 0, buffer.Length, stoppingToken);
                    string request = Encoding.ASCII.GetString(buffer, 0, bytesRead);

                    Stopwatch stopwatch = Stopwatch.StartNew();
                    string domain = ExtractDomain(request);
                    string method = ExtractMethod(request);

                    // Kiểm tra thời gian truy cập
                    TimeSpan currentTime = DateTime.Now.TimeOfDay;
                    if (currentTime < config.AllowedTime.Start || currentTime > config.AllowedTime.End)
                    {
                        await SendBlockedResponseAsync(clientStream, domain, "Access denied: Outside allowed time.", stoppingToken);
                        await LogAccessAsync(clientIP, clientPort, domain, method, request, 0, stopwatch.ElapsedMilliseconds, "Blocked (Time)", port, stoppingToken);
                        return;
                    }

                    // Kiểm tra token
                    string token = ExtractToken(request);
                    if (!await _manager.ValidateTokenAsync(token, port))
                    {
                        await SendAuthRequiredResponseAsync(clientStream, stoppingToken);
                        await LogAccessAsync(clientIP, clientPort, domain, method, request, 0, stopwatch.ElapsedMilliseconds, "Blocked (Auth)", port, stoppingToken);
                        return;
                    }

                    // Kiểm tra phương thức
                    if (method != "CONNECT" && !config.AllowedMethods.Contains(method))
                    {
                        await SendBlockedResponseAsync(clientStream, domain, $"Method {method} is not allowed.", stoppingToken);
                        await LogAccessAsync(clientIP, clientPort, domain, method, request, 0, stopwatch.ElapsedMilliseconds, $"Blocked (Method)", port, stoppingToken);
                        return;
                    }

                    // Kiểm tra domain
                    if (config.UseWhitelistMode)
                    {
                        if (!config.IsDomainAllowed(domain))
                        {
                            await SendBlockedResponseAsync(clientStream, domain, $"Domain {domain} is not in whitelist.", stoppingToken);
                            await LogAccessAsync(clientIP, clientPort, domain, method, request, 0, stopwatch.ElapsedMilliseconds, "Blocked (Whitelist)", port, stoppingToken);
                            return;
                        }
                    }
                    else
                    {
                        if (config.IsDomainBlocked(domain))
                        {
                            await SendBlockedResponseAsync(clientStream, domain, $"Domain {domain} is blocked.", stoppingToken);
                            await LogAccessAsync(clientIP, clientPort, domain, method, request, 0, stopwatch.ElapsedMilliseconds, "Blocked (Blacklist)", port, stoppingToken);
                            return;
                        }
                    }

                    // Xử lý yêu cầu
                    long totalBytes = 0;
                    string status = "Allowed";
                    if (config.IsForwardEnabled && config.ParseForwardProxy() is var (host, forwardPort, username, password))
                    {
                        status = $"Forwarded to {host}:{forwardPort}";
                        if (method == "CONNECT")
                        {
                            totalBytes = await HandleConnectForwardAsync(client, clientStream, host, forwardPort, username, password, config, stoppingToken);
                        }
                        else
                        {
                            totalBytes = await ForwardHttpRequestAsync(clientStream, request, host, forwardPort, username, password, config, stoppingToken);
                        }
                    }
                    else
                    {
                        if (method == "CONNECT")
                        {
                            totalBytes = await HandleConnectRequestAsync(client, clientStream, domain, config, stoppingToken);
                        }
                        else
                        {
                            totalBytes = await ForwardHttpRequestAsync(clientStream, request, domain, config, stoppingToken);
                        }
                    }

                    await LogAccessAsync(clientIP, clientPort, domain, method, request, totalBytes, stopwatch.ElapsedMilliseconds, status, port, stoppingToken);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Client error on port {port}: {ex.Message}");
            }
        }

        private string ExtractDomain(string request)
        {
            try
            {
                string[] lines = request.Split('\n');
                string firstLine = lines[0];

                if (firstLine.StartsWith("CONNECT"))
                {
                    string[] parts = firstLine.Split(' ')[1].Split(':');
                    return parts[0];
                }

                foreach (string line in lines)
                {
                    if (line.StartsWith("Host:"))
                    {
                        return line.Split(' ')[1].Trim();
                    }
                }
            }
            catch
            {
            }
            return string.Empty;
        }

        private string ExtractMethod(string request)
        {
            try
            {
                string[] lines = request.Split('\n');
                return lines[0].Split(' ')[0];
            }
            catch
            {
            }
            return string.Empty;
        }

        private string ExtractToken(string request)
        {
            try
            {
                string[] lines = request.Split('\n');
                foreach (string line in lines)
                {
                    if (line.StartsWith("X-Proxy-Token:"))
                    {
                        return line.Split(' ')[1].Trim();
                    }
                }
            }
            catch
            {
            }
            return string.Empty;
        }

        private async Task SendBlockedResponseAsync(NetworkStream clientStream, string domain, string reason, CancellationToken cancellationToken)
        {
            string response = "HTTP/1.1 403 Forbidden\r\n" +
                             "Content-Type: text/html\r\n" +
                             "\r\n" +
                             $"<html><body><h1>Access denied: {reason}</h1></body></html>";
            byte[] responseBytes = Encoding.ASCII.GetBytes(response);
            await clientStream.WriteAsync(responseBytes, 0, responseBytes.Length, cancellationToken);
        }

        private async Task SendAuthRequiredResponseAsync(NetworkStream clientStream, CancellationToken cancellationToken)
        {
            string response = "HTTP/1.1 407 Proxy Authentication Required\r\n" +
                             "Content-Type: text/html\r\n" +
                             "\r\n" +
                             "<html><body><h1>Token required</h1></body></html>";
            byte[] responseBytes = Encoding.ASCII.GetBytes(response);
            await clientStream.WriteAsync(responseBytes, 0, responseBytes.Length, cancellationToken);
        }
    }
}
