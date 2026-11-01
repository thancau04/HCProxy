using ProxyServer.Data;
using System;
using System.Collections.Generic;
using System.Text.Json;

namespace ProxyServer.Services
{
    public class ProxyConfig
    {
        public int Port { get; }
        public List<string> AllowedDomains { get; set; }
        public List<string> BlockedDomains { get; set; }
        public bool UseWhitelistMode { get; set; }
        public List<string> AllowedMethods { get; set; }
        public int BandwidthLimit { get; set; }
        public (TimeSpan Start, TimeSpan End) AllowedTime { get; set; }
        public string ForwardProxy { get; set; }
        public bool IsForwardEnabled { get; set; }
        public bool IsRunning { get; set; } // Thêm thuộc tính này

        public ProxyConfig(Proxy proxy)
        {
            Port = proxy.Port; // Gán Port
            AllowedDomains = string.IsNullOrEmpty(proxy.AllowedDomains)
                ? new List<string>()
                : JsonSerializer.Deserialize<List<string>>(proxy.AllowedDomains);
            BlockedDomains = string.IsNullOrEmpty(proxy.BlockedDomains)
                ? new List<string>()
                : JsonSerializer.Deserialize<List<string>>(proxy.BlockedDomains);
            UseWhitelistMode = proxy.UseWhitelistMode;
            AllowedMethods = string.IsNullOrEmpty(proxy.AllowedMethods)
                ? new List<string>()
                : JsonSerializer.Deserialize<List<string>>(proxy.AllowedMethods);
            BandwidthLimit = proxy.BandwidthLimit;
            AllowedTime = (
                string.IsNullOrEmpty(proxy.StartTime) ? TimeSpan.Zero : TimeSpan.Parse(proxy.StartTime),
                string.IsNullOrEmpty(proxy.EndTime) ? TimeSpan.Zero : TimeSpan.Parse(proxy.EndTime)
            );
            ForwardProxy = proxy.ForwardProxy;
            IsForwardEnabled = proxy.IsForwardEnabled;
            IsRunning = proxy.IsRunning;
        }

        public bool IsDomainAllowed(string domain)
        {
            if (string.IsNullOrEmpty(domain)) return false;
            return AllowedDomains.Any(allowed => domain == allowed || domain.EndsWith("." + allowed));
        }

        public bool IsDomainBlocked(string domain)
        {
            if (string.IsNullOrEmpty(domain)) return false;
            return BlockedDomains.Any(blocked => domain == blocked || domain.EndsWith("." + blocked));
        }

        public (string Host, int Port, string Username, string Password)? ParseForwardProxy()
        {
            if (string.IsNullOrEmpty(ForwardProxy))
                return null;

            var parts = ForwardProxy.Split(':');
            if (parts.Length < 2)
                return null;

            string host = parts[0];
            if (!int.TryParse(parts[1], out int port))
                return null;

            string username = null, password = null;
            if (parts.Length >= 4)
            {
                username = parts[2];
                password = parts[3];
            }

            return (host, port, username, password);
        }
    }
}

//the