# ⚙️ HCProxy Server Engine & REST API Gateway (`.NET 8`)

Backend điều khiển trung tâm và lõi chuyển tiếp TCP Proxy của hệ thống **HCProxy**, xây dựng trên **ASP.NET Core 8.0 / Kestrel** (mặc định lắng nghe trên `http://0.0.0.0:5243`).

---

## 📁 Cấu trúc thư mục

```text
ProxyServer/
├── ProxyServer.sln                  # Solution .NET 8
└── ProxyServer/
    ├── Controllers/ProxyController.cs   # REST API (Auth, Proxy CRUD, Hot-reload Config, Logs, NIC Admin)
    ├── Data/ProxyDbContext.cs           # EF Core DbContext & Entity models
    ├── Migrations/                      # EF Core SQLite migrations
    ├── Services/
    │   ├── ProxyManager.cs              # Lõi TcpListener engine, HTTPS CONNECT, Proxy Chaining & MeteredStream
    │   ├── ProxyService.cs              # IHostedService keep-alive container
    │   ├── ProxyConfig.cs               # Bộ quy tắc hot-reload (Whitelist/Blacklist, Bandwidth, AllowedTime)
    │   └── ProxyLogger.cs               # Ring-buffer logger theo từng cổng (`ConcurrentQueue`)
    ├── Properties/launchSettings.json   # Cấu hình profile Kestrel (:5243)
    ├── appsettings.Example.json         # Mẫu cấu hình runtime an toàn
    └── Program.cs                       # Entry point, CORS, Swagger & SQLite bootstrap (`proxy.db`)
```

---

## 🚀 Lệnh chạy nhanh

```powershell
# Từ thư mục gốc HCProxy/
dotnet restore ProxyServer/ProxyServer.sln
dotnet build ProxyServer/ProxyServer.sln
dotnet run --project ProxyServer/ProxyServer/ProxyServer.csproj --launch-profile http
```

- **Swagger UI (Local):** `http://localhost:5243/swagger`
- **Ghi chú kiến trúc (ADR):** Phase 1 MVP sử dụng **SQLite + EF Core** (`proxy.db`, tự khởi tạo khi chạy lần đầu); khi mở rộng cụm đa node Phase 2, tham khảo thư mục [../database/](../database/README.md) và [../skills/sqlite-to-postgres-migration.md](../skills/sqlite-to-postgres-migration.md).
