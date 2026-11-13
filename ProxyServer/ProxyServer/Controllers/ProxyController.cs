using BCrypt.Net;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using ProxyServer.Data;
using ProxyServer.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;

namespace ProxyServer.Controllers
{
    [Route("api")]
    [ApiController]
    public class ProxyController : ControllerBase
    {
        private readonly ProxyManager _manager;
        private readonly ProxyDbContext _dbContext;
        private readonly ProxyLogger _logger;
        public ProxyController(ProxyManager manager, ProxyDbContext dbContext, ProxyLogger logger)
        {
            _manager = manager;
            _dbContext = dbContext;
            _logger = logger;
        }

        [HttpGet("user/register")]
        public async Task<ActionResult> Register([FromQuery] string username, [FromQuery] string password)
        {
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
                return BadRequest(new { error = "Username and password are required." });

            if (await _dbContext.Users.AnyAsync(u => u.Username == username))
                return Conflict(new { error = "Username already exists." });

            var user = new User
            {
                Username = username,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(password),
                Token = Guid.NewGuid().ToString(),
                Role = 0 // Mặc định là user
            };

            _dbContext.Users.Add(user);
            await _dbContext.SaveChangesAsync();
            return Ok(new { user.Token, user.Id });
        }

        [HttpGet("user/login")]
        public async Task<ActionResult> Login([FromQuery] string username, [FromQuery] string password)
        {
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
                return BadRequest(new { error = "Username and password are required." });

            var user = await _dbContext.Users.FirstOrDefaultAsync(u => u.Username == username);
            if (user == null || !BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
                return Unauthorized(new { error = "Invalid credentials." });

            user.Token = Guid.NewGuid().ToString();
            await _dbContext.SaveChangesAsync();
            return Ok(new { user.Token, user.Id });
        }

        [HttpGet("proxy/create")]
        public async Task<ActionResult> CreateProxy([FromQuery] string token, [FromQuery] int port)
        {
            if (string.IsNullOrEmpty(token))
                return Unauthorized(new { error = "Token required." });

            var user = await _dbContext.Users.FirstOrDefaultAsync(u => u.Token == token);
            if (user == null)
                return Unauthorized(new { error = "Invalid token." });

            if (port < 1 || port > 65535)
                return BadRequest(new { error = "Invalid port. Must be between 1 and 65535." });

            try
            {
                bool created = await _manager.CreateProxyAsync(port, user.Id);
                if (!created)
                    return BadRequest(new { error = "Failed to create proxy in ProxyManager." });

                string ip = _manager.GetLocalIp();
                string ipPort = $"{ip}:{port}";
                return Ok(new { message = "Proxy created successfully.", ipPort });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = $"Failed to create proxy: {ex.Message}" });
            }
        }

        [HttpGet("proxy/manage")]
        public async Task<ActionResult> ManageProxy(
            [FromQuery] string token,
            [FromQuery] string action,
            [FromQuery] int? port)
        {
            if (string.IsNullOrEmpty(token))
                return Unauthorized(new { error = "Token required." });

            var user = await _dbContext.Users.FirstOrDefaultAsync(u => u.Token == token);
            if (user == null)
                return Unauthorized(new { error = "Invalid token." });

            if (string.IsNullOrEmpty(action))
                return BadRequest(new { error = "Action is required." });

            string ip = _manager.GetLocalIp();

            switch (action.ToLower())
            {

                case "start":
                    if (!port.HasValue)
                        return BadRequest(new { error = "Port is required." });

                    var startProxy = await _dbContext.Proxies.FirstOrDefaultAsync(p => p.Port == port.Value);
                    if (startProxy == null)
                        return NotFound(new { error = "Proxy not found." });

                    if (startProxy.UserId != user.Id)
                        return Unauthorized(new { error = $"You are not the owner of port {port.Value}." });

                    try
                    {
                        bool started = await _manager.StartProxyAsync(port.Value, user.Id);
                        if (!started)
                            return BadRequest(new { error = "Proxy is already running." });

                        string ipPort = $"{ip}:{port.Value}";
                        return Ok(new { message = "Proxy started successfully.", ipPort });
                    }
                    catch (Exception ex)
                    {
                        return StatusCode(500, new { error = $"Failed to start proxy: {ex.Message}" });
                    }

                case "stop":
                    if (!port.HasValue)
                        return BadRequest(new { error = "Port is required." });

                    var stopProxy = await _dbContext.Proxies.FirstOrDefaultAsync(p => p.Port == port.Value);
                    if (stopProxy == null)
                        return NotFound(new { error = "Proxy not found." });

                    if (stopProxy.UserId != user.Id)
                        return Unauthorized(new { error = $"You are not the owner of port {port.Value}." });

                    try
                    {
                        if (!stopProxy.IsRunning)
                            return BadRequest(new { error = "Proxy is not running." });

                        bool stopped = await _manager.StopProxyAsync(port.Value, user.Id);
                        if (!stopped)
                            return BadRequest(new { error = "Failed to stop proxy. It may not exist in ProxyManager." });

                        stopProxy.IsRunning = false;
                        await _dbContext.SaveChangesAsync();

                        ip = _manager.GetLocalIp();
                        string ipPort = $"{ip}:{port.Value}";
                        return Ok(new { message = "Proxy stopped successfully.", ipPort });
                    }
                    catch (Exception ex)
                    {
                        return StatusCode(500, new { error = $"Failed to stop proxy: {ex.Message}" });
                    }

                case "info":
                    if (!port.HasValue)
                    {
                        var proxies = await _dbContext.Proxies
                            .Where(p => p.UserId == user.Id)
                            .Select(p => new
                            {
                                p.Port,
                                IpPort = $"{ip}:{p.Port}",
                                p.IsRunning
                            })
                            .ToListAsync();
                        return Ok(proxies);
                    }

                    var infoProxy = await _dbContext.Proxies.FirstOrDefaultAsync(p => p.Port == port.Value);
                    if (infoProxy == null)
                        return NotFound(new { error = "Proxy not found." });

                    if (infoProxy.UserId != user.Id)
                        return Unauthorized(new { error = $"You are not the owner of port {port.Value}." });

                    return Ok(new
                    {
                        infoProxy.Port,
                        IpPort = $"{ip}:{infoProxy.Port}",
                        infoProxy.IsRunning,
                        AllowedDomains = string.IsNullOrEmpty(infoProxy.AllowedDomains) ? new List<string>() : JsonSerializer.Deserialize<List<string>>(infoProxy.AllowedDomains),
                        BlockedDomains = string.IsNullOrEmpty(infoProxy.BlockedDomains) ? new List<string>() : JsonSerializer.Deserialize<List<string>>(infoProxy.BlockedDomains),
                        UseWhitelistMode = infoProxy.UseWhitelistMode,
                        AllowedMethods = string.IsNullOrEmpty(infoProxy.AllowedMethods) ? new List<string>() : JsonSerializer.Deserialize<List<string>>(infoProxy.AllowedMethods),
                        infoProxy.BandwidthLimit,
                        infoProxy.StartTime,
                        infoProxy.EndTime,
                        infoProxy.ForwardProxy,
                        IsForwardEnabled = infoProxy.IsForwardEnabled
                    });

                case "delete":
                    if (!port.HasValue)
                        return BadRequest(new { error = "Port is required." });

                    var proxyToDelete = await _dbContext.Proxies.FirstOrDefaultAsync(p => p.Port == port.Value);
                    if (proxyToDelete == null)
                        return NotFound(new { error = "Proxy not found." });

                    if (proxyToDelete.UserId != user.Id)
                        return Unauthorized(new { error = $"You are not the owner of port {port.Value}." });

                    try
                    {
                        if (proxyToDelete.IsRunning)
                        {
                            bool stopped = await _manager.StopProxyAsync(port.Value, user.Id);
                            if (!stopped)
                                return BadRequest(new { error = "Failed to stop proxy before deletion." });
                        }

                        // Call DeleteProxyAsync before removing from database
                        await _manager.DeleteProxyAsync(port.Value, user.Id);

                        // Remove from database after deleting from ProxyManager
                        _dbContext.Proxies.Remove(proxyToDelete);
                        await _dbContext.SaveChangesAsync();

                        string deleteIp = _manager.GetLocalIp();
                        string deleteIpPort = $"{deleteIp}:{port.Value}";
                        return Ok(new { message = "Proxy deleted successfully.", ipPort = deleteIpPort });
                    }
                    catch (Exception ex)
                    {
                        return StatusCode(500, new { error = $"Failed to delete proxy: {ex.Message}" });
                    }

                default:
                    return BadRequest(new { error = "Invalid action. Use start, stop, info, or delete." });
            }
        }

        [HttpPost("proxy/config")]
        public async Task<ActionResult> ConfigureProxy([FromBody] ProxyConfigRequest request)
        {
            if (string.IsNullOrEmpty(request.Token))
                return Unauthorized(new { error = "Token required." });

            var user = await _dbContext.Users.FirstOrDefaultAsync(u => u.Token == request.Token);
            if (user == null)
                return Unauthorized(new { error = "Invalid token." });

            var proxy = await _dbContext.Proxies.FirstOrDefaultAsync(p => p.Port == request.Port);
            if (proxy == null)
                return NotFound(new { error = "Proxy not found." });

            if (!user.IsAdmin && proxy.UserId != user.Id)
                return Unauthorized(new { error = $"You are not the owner of port {request.Port}." });

            try
            {
                // Update bandwidth (only if valid)
                if (request.Bandwidth.HasValue && request.Bandwidth.Value >= 0)
                    proxy.BandwidthLimit = request.Bandwidth.Value;

                // Update startTime (only if valid)
                if (!string.IsNullOrEmpty(request.StartTime))
                {
                    if (!TimeSpan.TryParse(request.StartTime, out var start))
                        return BadRequest(new { error = "Invalid startTime format (HH:mm)." });
                    proxy.StartTime = request.StartTime;
                }
                else
                {
                    // Nếu client gửi lên rỗng hoặc null -> Xóa giờ
                    proxy.StartTime = null;
                }

                // Update endTime (only if valid)
                if (!string.IsNullOrEmpty(request.EndTime))
                {
                    if (!TimeSpan.TryParse(request.EndTime, out var end))
                        return BadRequest(new { error = "Invalid endTime format (HH:mm)." });
                    proxy.EndTime = request.EndTime;
                }
                else
                {
                    // Nếu client gửi lên rỗng hoặc null -> Xóa giờ
                    proxy.EndTime = null;
                }

                // Update forwardProxy and IsForwardEnabled
                if (!string.IsNullOrEmpty(request.ForwardProxy))
                {
                    proxy.ForwardProxy = request.ForwardProxy;
                    proxy.IsForwardEnabled = true;
                }
                else
                {
                    proxy.ForwardProxy = null;
                    proxy.IsForwardEnabled = false;
                }

                // Update AllowedDomains and UseWhitelistMode
                if (request.AllowedDomains != null)
                {
                    var domains = request.AllowedDomains
                        .Select(d => d.Trim().ToLower())
                        .Where(d => !string.IsNullOrEmpty(d))
                        .Distinct()
                        .ToList();
                    proxy.AllowedDomains = JsonSerializer.Serialize(domains);
                    proxy.UseWhitelistMode = domains.Any();
                }

                // Update BlockedDomains
                if (request.BlockedDomains != null)
                {
                    var domains = request.BlockedDomains
                        .Select(d => d.Trim().ToLower())
                        .Where(d => !string.IsNullOrEmpty(d))
                        .Distinct()
                        .ToList();
                    proxy.BlockedDomains = JsonSerializer.Serialize(domains);
                }

                // Update AllowedMethods
                if (request.AllowedMethods != null)
                {
                    var methods = request.AllowedMethods
                        .Select(m => m.Trim().ToUpper())
                        .Where(m => !string.IsNullOrEmpty(m))
                        .Distinct()
                        .ToList();
                    proxy.AllowedMethods = JsonSerializer.Serialize(methods);
                }

                await _dbContext.SaveChangesAsync();

                // Update configuration in ProxyManager
                var config = _manager.GetConfig(request.Port);
                if (config != null)
                {
                    config.UseWhitelistMode = proxy.UseWhitelistMode;
                    config.BandwidthLimit = proxy.BandwidthLimit;
                    config.AllowedTime = (
                        string.IsNullOrEmpty(proxy.StartTime) ? TimeSpan.Zero : TimeSpan.Parse(proxy.StartTime ?? "00:00"),
                        string.IsNullOrEmpty(proxy.EndTime) ? TimeSpan.Zero : TimeSpan.Parse(proxy.EndTime ?? "00:00")
                    );
                    config.ForwardProxy = proxy.ForwardProxy;
                    config.IsForwardEnabled = proxy.IsForwardEnabled;
                    config.AllowedDomains = string.IsNullOrEmpty(proxy.AllowedDomains) ? new List<string>() : JsonSerializer.Deserialize<List<string>>(proxy.AllowedDomains);
                    config.BlockedDomains = string.IsNullOrEmpty(proxy.BlockedDomains) ? new List<string>() : JsonSerializer.Deserialize<List<string>>(proxy.BlockedDomains);
                    config.AllowedMethods = string.IsNullOrEmpty(proxy.AllowedMethods) ? new List<string>() : JsonSerializer.Deserialize<List<string>>(proxy.AllowedMethods);
                }

                var owner = await _dbContext.Users.FirstOrDefaultAsync(u => u.Id == proxy.UserId);
                return Ok(new { message = "Proxy configured successfully.", port = request.Port, owner = owner?.Username ?? "Unknown" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = $"Failed to configure proxy: {ex.Message}" });
            }
        }

        [HttpGet("server/info")]
        public async Task<ActionResult> GetServerInfo([FromQuery] string token)
        {
            if (string.IsNullOrEmpty(token))
                return Unauthorized(new { error = "Token required." });

            var user = await _dbContext.Users.FirstOrDefaultAsync(u => u.Token == token);
            if (user == null)
                return Unauthorized(new { error = "Invalid token." });

            try
            {
                var info = _manager.GetServerInfo();
                var proxies = (await _manager.GetProxyInfo())
                    .Select(p => new { p.Port, IpPort = $"{_manager.GetLocalIp()}:{p.Port}", p.IsRunning })
                    .ToList();
                info["Proxies"] = JsonSerializer.Serialize(proxies);
                return Ok(info);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = $"Failed to get server info: {ex.Message}" });
            }
        }

        [HttpGet("logs")]
        public async Task<ActionResult<IEnumerable<Log>>> GetLogs(string token, int port)
        {
            try
            {
                var user = await _dbContext.Users.FirstOrDefaultAsync(u => u.Token == token);
                if (user == null)
                {
                    return Unauthorized("Invalid token.");
                }

                var logs = await _logger.LoadAsync(port, CancellationToken.None);
                return Ok(logs);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error retrieving logs: {ex.Message}");
            }
        }
        [HttpDelete("logs")]
        public async Task<ActionResult> ClearLogs(string token, int port)
        {
            try
            {
                var user = await _dbContext.Users.FirstOrDefaultAsync(u => u.Token == token);
                if (user == null)
                {
                    return Unauthorized("Invalid token.");
                }

                await _logger.ClearAsync(port, CancellationToken.None);
                return Ok("Logs cleared successfully.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error clearing logs: {ex.Message}");
            }
        }

        [HttpGet("network/interfaces")]
        public async Task<ActionResult> GetNetworkInterfaces([FromQuery] string token)
        {
            if (string.IsNullOrEmpty(token))
                return Unauthorized(new { error = "Token required." });

            var user = await _dbContext.Users.FirstOrDefaultAsync(u => u.Token == token);
            if (user == null)
                return Unauthorized(new { error = "Invalid token." });

            try
            {
                var interfaces = await _manager.GetAvailableNetworkInterfacesAsync();
                return Ok(interfaces.Select(i => new { IpAddress = i.IpAddress, InterfaceName = i.InterfaceName }));
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = $"Failed to get network interfaces: {ex.Message}" });
            }
        }

        [HttpPost("network/select")]
        public async Task<ActionResult> SelectNetworkInterface([FromBody] SelectNetworkInterfaceRequest request)
        {
            if (string.IsNullOrEmpty(request.Token))
                return Unauthorized(new { error = "Token required." });

            var user = await _dbContext.Users.FirstOrDefaultAsync(u => u.Token == request.Token);
            if (user == null)
                return Unauthorized(new { error = "Invalid token." });

            try
            {
                bool success = await _manager.SetSelectedNetworkInterfaceAsync(request.IpAddress, request.InterfaceName);
                if (!success)
                    return BadRequest(new { error = "Failed to select network interface." });

                return Ok(new { message = $"Network interface set to IP {request.IpAddress} ({request.InterfaceName})." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = $"Failed to select network interface: {ex.Message}" });
            }
        }

        //ADMIN
        [HttpGet("admin/proxy/manage")]
        public async Task<ActionResult> AdminManageProxy(
            [FromQuery] string token,
            [FromQuery] string action,
            [FromQuery] int? port,
            [FromQuery] int? userId = null) // Optional userId for creating proxies for specific users
        {
            if (string.IsNullOrEmpty(token))
                return Unauthorized(new { error = "Token required." });

            var user = await _dbContext.Users.FirstOrDefaultAsync(u => u.Token == token);
            if (user == null)
                return Unauthorized(new { error = "Invalid token." });

            if (user.Role != 1)
                return Unauthorized(new { error = "Admin access required." });

            if (string.IsNullOrEmpty(action))
                return BadRequest(new { error = "Action is required." });

            string ip = _manager.GetLocalIp();

            switch (action.ToLower())
            {
                case "create":
                    if (!port.HasValue)
                        return BadRequest(new { error = "Port is required." });
                    if (!userId.HasValue)
                        return BadRequest(new { error = "UserId is required for creating proxy." });

                    var targetUser = await _dbContext.Users.FirstOrDefaultAsync(u => u.Id == userId.Value);
                    if (targetUser == null)
                        return NotFound(new { error = "Target user not found." });

                    if (port.Value < 1 || port.Value > 65535)
                        return BadRequest(new { error = "Invalid port. Must be between 1 and 65535." });

                    try
                    {
                        bool created = await _manager.CreateProxyAsync(port.Value, targetUser.Id);
                        if (!created)
                            return BadRequest(new { error = "Failed to create proxy in ProxyManager." });

                        string ipPort = $"{ip}:{port.Value}";
                        return Ok(new { message = "Proxy created successfully.", ipPort, owner = targetUser.Username });
                    }
                    catch (Exception ex)
                    {
                        return StatusCode(500, new { error = $"Failed to create proxy: {ex.Message}" });
                    }

                case "start":
                    if (!port.HasValue)
                        return BadRequest(new { error = "Port is required." });

                    var startProxy = await _dbContext.Proxies.FirstOrDefaultAsync(p => p.Port == port.Value);
                    if (startProxy == null)
                        return NotFound(new { error = "Proxy not found." });

                    try
                    {
                        bool started = await _manager.StartProxyAsync(port.Value, startProxy.UserId);
                        if (!started)
                            return BadRequest(new { error = "Proxy is already running." });

                        string ipPort = $"{ip}:{port.Value}";
                        var owner = await _dbContext.Users.FirstOrDefaultAsync(u => u.Id == startProxy.UserId);
                        return Ok(new { message = "Proxy started successfully.", ipPort, owner = owner?.Username ?? "Unknown" });
                    }
                    catch (Exception ex)
                    {
                        return StatusCode(500, new { error = $"Failed to start proxy: {ex.Message}" });
                    }

                case "stop":
                    if (!port.HasValue)
                        return BadRequest(new { error = "Port is required." });

                    var stopProxy = await _dbContext.Proxies.FirstOrDefaultAsync(p => p.Port == port.Value);
                    if (stopProxy == null)
                        return NotFound(new { error = "Proxy not found." });

                    try
                    {
                        if (!stopProxy.IsRunning)
                            return BadRequest(new { error = "Proxy is not running." });

                        bool stopped = await _manager.StopProxyAsync(port.Value, stopProxy.UserId);
                        if (!stopped)
                            return BadRequest(new { error = "Failed to stop proxy. It may not exist in ProxyManager." });

                        stopProxy.IsRunning = false;
                        await _dbContext.SaveChangesAsync();

                        string ipPort = $"{ip}:{port.Value}";
                        var owner = await _dbContext.Users.FirstOrDefaultAsync(u => u.Id == stopProxy.UserId);
                        return Ok(new { message = "Proxy stopped successfully.", ipPort, owner = owner?.Username ?? "Unknown" });
                    }
                    catch (Exception ex)
                    {
                        return StatusCode(500, new { error = $"Failed to stop proxy: {ex.Message}" });
                    }

                case "info":
                    if (!port.HasValue)
                    {
                        var proxies = await _dbContext.Proxies
                            .Join(_dbContext.Users,
                                p => p.UserId,
                                u => u.Id,
                                (p, u) => new
                                {
                                    p.Port,
                                    IpPort = $"{ip}:{p.Port}",
                                    p.IsRunning,
                                    Owner = u.Username
                                })
                            .ToListAsync();
                        return Ok(proxies);
                    }

                    var infoProxy = await _dbContext.Proxies.FirstOrDefaultAsync(p => p.Port == port.Value);
                    if (infoProxy == null)
                        return NotFound(new { error = "Proxy not found." });

                    var infoOwner = await _dbContext.Users.FirstOrDefaultAsync(u => u.Id == infoProxy.UserId);
                    return Ok(new
                    {
                        infoProxy.Port,
                        IpPort = $"{ip}:{infoProxy.Port}",
                        infoProxy.IsRunning,
                        Owner = infoOwner?.Username ?? "Unknown",
                        AllowedDomains = string.IsNullOrEmpty(infoProxy.AllowedDomains) ? new List<string>() : JsonSerializer.Deserialize<List<string>>(infoProxy.AllowedDomains),
                        BlockedDomains = string.IsNullOrEmpty(infoProxy.BlockedDomains) ? new List<string>() : JsonSerializer.Deserialize<List<string>>(infoProxy.BlockedDomains),
                        UseWhitelistMode = infoProxy.UseWhitelistMode,
                        AllowedMethods = string.IsNullOrEmpty(infoProxy.AllowedMethods) ? new List<string>() : JsonSerializer.Deserialize<List<string>>(infoProxy.AllowedMethods),
                        infoProxy.BandwidthLimit,
                        infoProxy.StartTime,
                        infoProxy.EndTime,
                        infoProxy.ForwardProxy,
                        IsForwardEnabled = infoProxy.IsForwardEnabled
                    });

                case "delete":
                    if (!port.HasValue)
                        return BadRequest(new { error = "Port is required." });

                    var proxyToDelete = await _dbContext.Proxies.FirstOrDefaultAsync(p => p.Port == port.Value);
                    if (proxyToDelete == null)
                        return NotFound(new { error = "Proxy not found." });

                    try
                    {
                        if (proxyToDelete.IsRunning)
                        {
                            bool stopped = await _manager.StopProxyAsync(port.Value, proxyToDelete.UserId);
                            if (!stopped)
                                return BadRequest(new { error = "Failed to stop proxy before deletion." });
                        }

                        await _manager.DeleteProxyAsync(port.Value, proxyToDelete.UserId);
                        _dbContext.Proxies.Remove(proxyToDelete);
                        await _dbContext.SaveChangesAsync();

                        string deleteIp = _manager.GetLocalIp();
                        string deleteIpPort = $"{deleteIp}:{port.Value}";
                        var owner = await _dbContext.Users.FirstOrDefaultAsync(u => u.Id == proxyToDelete.UserId);
                        return Ok(new { message = "Proxy deleted successfully.", ipPort = deleteIpPort, owner = owner?.Username ?? "Unknown" });
                    }
                    catch (Exception ex)
                    {
                        return StatusCode(500, new { error = $"Failed to delete proxy: {ex.Message}" });
                    }

                default:
                    return BadRequest(new { error = "Invalid action. Use create, start, stop, info, or delete." });
            }
        }

        [HttpGet("admin/users")]
        public async Task<ActionResult> GetUsers([FromQuery] string token)
        {
            if (string.IsNullOrEmpty(token))
                return Unauthorized(new { error = "Token required." });

            var user = await _dbContext.Users.FirstOrDefaultAsync(u => u.Token == token);
            if (user == null)
                return Unauthorized(new { error = "Invalid token." });

            if (user.Role != 1)
                return Unauthorized(new { error = "Admin access required." });

            try
            {
                var users = await _dbContext.Users
                    .Select(u => new { u.Id, u.Username, u.Role })
                    .ToListAsync();
                return Ok(users);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = $"Failed to fetch users: {ex.Message}" });
            }
        }

        [HttpGet("user/validate")]
        public async Task<ActionResult> ValidateUser([FromQuery] string token)
        {
            if (string.IsNullOrEmpty(token))
                return Unauthorized(new { error = "Token required." });

            var user = await _dbContext.Users.FirstOrDefaultAsync(u => u.Token == token);
            if (user == null)
                return Unauthorized(new { error = "Invalid token." });

            return Ok(new { isAdmin = user.IsAdmin });
        }

    }

    public class SelectNetworkInterfaceRequest
    {
        public string Token { get; set; }
        public string IpAddress { get; set; }
        public string InterfaceName { get; set; }
    }

    public class ProxyConfigRequest
    {
        public string Token { get; set; }
        public int Port { get; set; }
        public int? Bandwidth { get; set; }
        public string? StartTime { get; set; }
        public string? EndTime { get; set; }
        public string? ForwardProxy { get; set; }
        public List<string>? AllowedDomains { get; set; }
        public List<string>? BlockedDomains { get; set; }
        public List<string>? AllowedMethods { get; set; }
    }
}
