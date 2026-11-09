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
