using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.Data;

namespace ProxyServer.Data
{
    public class NetworkInterfaceConfig
    {
        [Key]
        public int Id { get; set; }
        public string SelectedIp { get; set; }
        public string InterfaceName { get; set; }
    }

    public class ProxyDbContext : DbContext
    {
        public DbSet<User> Users { get; set; }
        public DbSet<Proxy> Proxies { get; set; }
        public DbSet<Log> Logs { get; set; }

        public ProxyDbContext(DbContextOptions<ProxyDbContext> options) : base(options) { }
        public DbSet<NetworkInterfaceConfig> NetworkInterfaceConfigs { get; set; } 


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Username)
                .IsUnique();

            modelBuilder.Entity<Proxy>()
                .HasIndex(p => p.Port)
                .IsUnique();
            modelBuilder.Entity<NetworkInterfaceConfig>()
                .HasIndex(n => n.Id)
                .IsUnique();
        }
    }

    public class User
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Username { get; set; }
        [Required]
        public string PasswordHash { get; set; }
        public string? Token { get; set; } // Nullables

        public int Role { get; set; } // 0 = User, 1 = Admin

        public bool IsAdmin => Role == 1; // Admin nếu Role là 1
    }

    public class Proxy
    {
        [Key]
        public int Id { get; set; }
        public int UserId { get; set; }
        [Required]
        public int Port { get; set; }
        public string? AllowedDomains { get; set; } // Nullable
        public string? BlockedDomains { get; set; } // Nullable
        public bool UseWhitelistMode { get; set; } // Mặc định false
        public string? AllowedMethods { get; set; } // Nullable
        public int BandwidthLimit { get; set; } // Mặc định 0 (không giới hạn)
        public string? StartTime { get; set; } // Nullable
        public string? EndTime { get; set; } // Nullable
        public bool IsRunning { get; set; } // Mặc định false
        public string? ForwardProxy { get; set; } // Nullable
        public bool IsForwardEnabled { get; set; } // Mặc định false
        public User? User { get; set; } // Nullable
    }

    public class Log
    {
        [Key]
        public int Id { get; set; }
        public int ProxyId { get; set; }
        public string? Timestamp { get; set; } // Nullable
        public string? ClientIP { get; set; } // Nullable
        public int ClientPort { get; set; }
        public string? Domain { get; set; } // Nullable
        public string? Method { get; set; } // Nullable
        public string? Request { get; set; } // Nullable
        public long Bytes { get; set; }
        public long ResponseTime { get; set; }
        public string? Status { get; set; } // Nullable
        public Proxy? Proxy { get; set; } // Nullable
    }
}

// th