using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using ProxyServer.Data;

namespace ProxyServer.Services
{
    public class ProxyLogger
    {
        private readonly ConcurrentDictionary<int, ConcurrentQueue<Log>> _logsByPort;
        private const int MaxLogsPerPort = 50;

        public ProxyLogger()
        {
            _logsByPort = new ConcurrentDictionary<int, ConcurrentQueue<Log>>();
        }

        public async Task SaveAsync(int port, string clientIP, int clientPort,
            string domain, string method, string request, string status,
            CancellationToken cancellationToken)
        {
            if (port <= 0) return;

            var queue = _logsByPort.GetOrAdd(port, _ => new ConcurrentQueue<Log>());

            var log = new Log
            {
                Id = queue.Count + 1,
                ProxyId = port,
                Timestamp = DateTime.Now.ToString("o"),
                ClientIP = clientIP,
                ClientPort = clientPort,
                Domain = domain,
                Method = method,
                Request = request,
                Bytes = 0,
                ResponseTime = 0,
                Status = status
            };

            queue.Enqueue(log);

            // Giữ số lượng log không vượt quá MaxLogsPerPort
            while (queue.Count > MaxLogsPerPort)
            {
                queue.TryDequeue(out _);
            }

            await Task.CompletedTask;
        }

        public async Task<List<Log>> LoadAsync(int port, CancellationToken cancellationToken)
        {
            if (port <= 0) return new List<Log>();

            if (_logsByPort.TryGetValue(port, out var queue))
            {
                // Copy để tránh modify trong khi đọc
                return queue.OrderByDescending(log => log.Timestamp).ToList();
            }

            return new List<Log>();
        }
        public async Task ClearAsync(int port, CancellationToken cancellationToken)
        {
            try
            {
                if (port <= 0)
                {
                    return;
                }
                if (_logsByPort.TryGetValue(port, out var logs))
                {
                    lock (logs)
                    {
                        logs.Clear();
                    }
                }
            }
            catch (Exception ex)
            {
                // Handle exception (e.g., log it)
            }

            await Task.CompletedTask;
        }
    }
}