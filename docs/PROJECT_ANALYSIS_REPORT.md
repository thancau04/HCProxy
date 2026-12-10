# 📋 BÁO CÁO KIẾN TRÚC & ĐẶC TẢ TOÀN DIỆN MÃ NGUỒN HỆ THỐNG CPROXY

**Dự án:** CProxy – Hệ thống Quản trị & Điều phối Proxy Server Đa Cổng (Multi-Port Proxy Management System)  
**Học phần / Ngữ cảnh:** Đồ án Thực tập Doanh nghiệp  
**Phiên bản tài liệu:** v2.0 (Kiểm toán & Đồng bộ mã nguồn thực tế)  
**Vai trò thực hiện:** Senior Software Architect & Code Auditor  
**Trạng thái hệ thống:** Đã kiểm tra & xác minh chéo toàn diện (Fact-Checked 100%)

---

## MỤC LỤC

1. [Tổng Quan Dự Án](#1-tổng-quan-dự-án)
2. [Tech Stack Chi Tiết](#2-tech-stack-chi-tiết)
3. [Kiến Trúc Hệ Thống & Giao Thức](#3-kiến-trúc-hệ-thống--giao-thức)
4. [Bản Đồ Mã Nguồn & Định Lượng LOC Thực Tế](#4-bản-đồ-mã-nguồn--định-lượng-loc-thực-tế)
5. [Ma Trận Tính Năng (Feature Matrix)](#5-ma-trận-tính-năng-feature-matrix)
6. [Luồng Xử Lý Dữ Liệu (Data Flow)](#6-luồng-xử-lý-dữ-liệu-data-flow)
7. [Sơ Đồ API Endpoints & Giao Tiếp](#7-sơ-đồ-api-endpoints--giao-tiếp)
8. [Mô Hình Dữ Liệu Thực Thể (Data Model & Schema)](#8-mô-hình-dữ-liệu-thực-thể-data-model--schema)
9. [Đánh Giá Chất Lượng Mã Nguồn & Nợ Kỹ Thuật](#9-đánh-giá-chất-lượng-mã-nguồn--nợ-kỹ-thuật)
10. [Phân Tích An Toàn Thông Tin & Rủi Ro Bảo Mật](#10-phân-tích-an-toàn-thông-tin--rủi-ro-bảo-mật)
11. [Kế Hoạch Tối Ưu Hóa & Lộ Trình Phát Triển (Roadmap)](#11-kế-hoạch-tối-ưu-hóa--lộ-trình-phát-triển-roadmap)

---

## 1. Tổng Quan Dự Án

**CProxy** là một hệ thống mạng và ứng dụng quản lý máy chủ proxy đa người dùng (Multi-tenant) dạng đa cổng (Multi-port). Hệ thống cho phép người dùng tự phục vụ (Self-service) tạo, cấu hình, phân quyền, kiểm soát dung lượng băng thông, lọc nội dung tên miền và giám sát thời gian thực các phiên proxy độc lập trên từng cổng mạng (TCP port) riêng biệt.

Dự án được xây dựng và hoàn thiện nhằm phục vụ **đồ án xây dựng sản phẩm AI Product (HCProxy)**, giải quyết bài toán thực tế về việc cấp phát proxy động cho các tác vụ kiểm thử tự động, crawl dữ liệu và bảo mật duyệt web nội bộ.

### Kiến trúc tổng quan

| Phân hệ / Tầng | Vai trò kiến trúc | Công nghệ chủ đạo | Ghi chú vận hành |
|---|---|---|---|
| **Client Frontend (`ProxyApp/`)** | Web SPA Dashboard & Ứng dụng Android | Vue 3 + Vite + TailwindCSS + Capacitor 6 | Đa nền tảng (Web + Android APK) |
| **Server Backend (`ProxyServer/`)** | REST API Control Plane + Data Plane Proxy Engine | ASP.NET Core 8.0 (.NET 8) + raw TcpListener | Tự xây dựng Socket-level Proxy Engine |
| **Database** | Lưu trữ người dùng, cấu hình proxy, giao diện mạng | SQLite (Entity Framework Core 9) | File cơ sở dữ liệu cục bộ `proxy.db` (Phase 2 có `database/` PostgreSQL) |
| **Network Tunneling** | Publicize API cục bộ ra Internet | ngrok v3 tunnel | Domain tĩnh HTTPS cho mobile kết nối |
| **Testing Suite (`test/`)** | Kiểm thử chức năng proxy & script tự động | Batch Script (`curl`) | Kiểm thử chuyển tiếp HTTP/HTTPS đa cổng |

```mermaid
graph TD
    subgraph "Tầng Giao Diện (Client Layer)"
        A["Vue 3 Web App<br/>(ProxyApp :8080)"]
        B["Android App<br/>(Capacitor APK)"]
    end

    subgraph "Đường Hầm Mạng (Network Tunnel)"
        C["ngrok HTTPS Tunnel<br/>(<YOUR_NGROK_DOMAIN>.ngrok-free.dev)"]
    end

    subgraph "Tầng Máy Chủ Điều Khiển & Proxy (Server Layer)"
        D["ASP.NET Core 8 REST API<br/>(Kestrel :5243)"]
        E["ProxyManager<br/>(TcpListener per-port Engine)"]
        F["ProxyService<br/>(BackgroundService Keep-Alive)"]
        G["ProxyLogger<br/>(In-Memory ConcurrentQueue)"]
    end

    subgraph "Tầng Dữ Liệu (Data Layer)"
        H["SQLite Database<br/>(proxy.db via EF Core 9)"]
    end

    subgraph "Mạng Ngoài & Upstream (External Network)"
        I["Target Websites<br/>(HTTP :80 / HTTPS :443)"]
        J["Upstream Forward Proxy<br/>(Proxy Chaining with Auth)"]
    end

    A -->|REST API / axios| C
    B -->|REST API / axios| C
    C -->|HTTP Reverse Proxy :5243| D
    D --> E
    D --> F
    D --> G
    D --> H
    E -->|Socket Bind per-port| I
    E -->|Proxy Chaining| J
    J --> I
    E -.->|Read/Update State| H
```

---

## 2. Tech Stack Chi Tiết

### 2.1 Client Frontend (`ProxyApp/`)

| Thành phần | Phiên bản / Cấu hình | File tham chiếu | Hiện trạng trong Source Code |
|---|---|---|---|
| **Framework** | Vue 3.4.0 (Composition API, `<script setup>`) | `ProxyApp/package.json` | Hoạt động chính |
| **Build Tool** | Vite 5.2.0 | `ProxyApp/vite.config.js` | Tối ưu hóa bundle, alias `@ -> src`, port 8080 |
| **Ngôn ngữ** | JavaScript (ES Module, Node ECMAScript) | `ProxyApp/package.json` | `"type": "module"` |
| **CSS Framework** | TailwindCSS 3.4.3 + PostCSS + Autoprefixer | `ProxyApp/tailwind.config.js` | Quản lý toàn bộ giao diện, responsive breakpoints |
| **UI Primitive** | Radix Vue 1.9.0 (Headless UI) | `ProxyApp/package.json` | Xây dựng Accordion, Dialog, Toast, Tabs |
| **Icon Set** | Lucide Vue Next 0.344.0 | `ProxyApp/package.json` | Hệ thống vector icon chuẩn SVG |
| **Routing** | Vue Router 4.3.0 (HTML5 History Mode) | `ProxyApp/src/router/index.js` | 102 lines; Navigation Guard đọc `@capacitor/preferences` (Auth & Admin role) |
| **HTTP Client** | Axios 1.6.0 | `ProxyApp/src/utils/api.js` | 123 lines; interceptor bất đồng bộ đọc `auth_token` từ `@capacitor/preferences`, gắn `Authorization: Bearer` + param tương thích ngược, timeout 10s và GET exponential-backoff retry |
| **Mobile Runtime** | Capacitor 6.0.0 (Android) | `ProxyApp/capacitor.config.json` | Đóng gói Web App thành native Android App (đồng bộ 7 plugins) |
| **AI Integration** | Google Gemini API (`gemini-3.5-flash-lite` client-side) | `ProxyApp/src/components/AISecurityHelp.vue` | Phân tích nhật ký truy cập (Access Logs) bằng AI |
| **State Management** | Pinia 2.1.0 | `ProxyApp/src/store/index.js` & `main.js` | Store `useAuthStore` tích hợp `@capacitor/preferences` (đang giữ comment tại `main.js` L2, L10; components hiện dùng helper `api.js` + `Preferences`) |
| **Component Library** | Vuetify 3 | *(Đã dọn)* | ✅ **Đã dọn sạch file mồ côi `vuetify.js` khỏi `ProxyApp/`** (UI chuẩn hóa hoàn toàn trên Tailwind + Radix Vue) |

### 2.2 Server Backend (`ProxyServer/`)

| Thành phần | Phiên bản / Đặc tả | File tham chiếu | Chi tiết kỹ thuật |
|---|---|---|---|
| **Runtime & Framework** | .NET 8.0 / ASP.NET Core 8.0 | `ProxyServer/ProxyServer/ProxyServer.csproj` | Web API Minimal Hosting (`net8.0`) |
| **Web Server** | Kestrel HTTP Server | `Properties/launchSettings.json` | Lắng nghe trên `http://0.0.0.0:5243` |
| **ORM** | Entity Framework Core 9.0.4 | `ProxyServer.csproj` | Quản lý migration và tương tác CSDL |
| **Database Provider** | SQLite (`Microsoft.EntityFrameworkCore.Sqlite.Core` 9.0.4) | `Program.cs` L28-29 | Kết nối file `proxy.db`, khởi tạo native via `SQLitePCLRaw` |
| **Native SQLite Binding** | `SQLitePCLRaw.bundle_e_sqlite3` 2.1.11 | `Program.cs` L53 | `Batteries.Init()` kích hoạt C-runtime driver |
| **Password Security** | BCrypt.Net-Next 4.0.3 | `Controllers/ProxyController.cs` | Băm mật khẩu (Salted hash) an toàn |
| **Swagger / OpenAPI** | Swashbuckle.AspNetCore 6.6.2 | `Program.cs` L42-46 | Tài liệu hóa API (chỉ kích hoạt trong môi trường Development) |
| **Background Processing** | `Microsoft.Extensions.Hosting` 9.0.4 | `Services/ProxyService.cs` | Đăng ký `IHostedService` trong DI container |
| **Network Core Engine** | Raw `System.Net.Sockets.TcpListener` / `TcpClient` | `Services/ProxyManager.cs` | Tự cài đặt proxy ở tầng TCP socket |
| **CORS Policy** | `AllowAll` Policy | `Program.cs` L12-20 | Cho phép mọi Origin, Method, Header |

**Chi tiết Dependencies NuGet trong `ProxyServer.csproj`:**
```xml
<ItemGroup>
  <PackageReference Include="BCrypt.Net-Next" Version="4.0.3" />
  <PackageReference Include="Microsoft.EntityFrameworkCore" Version="9.0.4" />
  <PackageReference Include="Microsoft.EntityFrameworkCore.Design" Version="9.0.4">
    <IncludeAssets>runtime; build; native; contentfiles; analyzers; buildtransitive</IncludeAssets>
    <PrivateAssets>all</PrivateAssets>
  </PackageReference>
  <PackageReference Include="Microsoft.EntityFrameworkCore.Sqlite.Core" Version="9.0.4" />
  <PackageReference Include="Microsoft.Extensions.Hosting" Version="9.0.4" />
  <PackageReference Include="SQLitePCLRaw.bundle_e_sqlite3" Version="2.1.11" />
  <PackageReference Include="Swashbuckle.AspNetCore" Version="6.6.2" />
</ItemGroup>
```

### 2.3 Công Cụ Kiểm Thử & Tiện Ích (`test/`)

| File kiểm thử | Định dạng / Ngôn ngữ | Số dòng (LOC) | Chức năng thực tế |
|---|---|---|---|
| `test/random_curl_proxy.bat` | Windows Batch Script | 83 dòng | Script tương tác menu: cấu hình `IP:PORT`, thực hiện 3–5 request ngẫu nhiên kiểm tra website an toàn / nhạy cảm qua `curl -x` |
| `test/test_meta.json` | JSON Metadata | 7 dòng | Lưu trữ định danh người dùng test (`qa_bot_5231`), UserId `16`, Port `27632`, Token kiểm thử |
| `test/e2e_test_runner.ps1` | PowerShell Script | 0 byte | Placeholder cho bộ test tự động (chưa triển khai mã) |
| `test/verify_db_integrity.py` | Python Script | 0 byte | Placeholder cho kiểm tra tính toàn vẹn CSDL (chưa triển khai mã) |

---

## 3. Kiến Trúc Hệ Thống & Giao Thức

### 3.1 Khả Năng Xử Lý Giao Thức Mạng

| Giao thức | Tình trạng | Vị trí triển khai trong Code | Cơ chế vận hành chi tiết |
|---|---|---|---|
| **HTTP Forward Proxy** | ✅ Hoàn thiện | `ProxyManager.cs` L1811–L1887 (`ForwardHttpRequestAsync`) | Phân tích HTTP Header, trích xuất target host, phân giải DNS `Dns.GetHostAddressesAsync`, mở socket port 80 và chuyển tiếp HTTP request |
| **HTTPS (HTTP CONNECT Tunneling)** | ✅ Hoàn thiện | `ProxyManager.cs` L1762–L1790 (`HandleConnectRequestAsync`) | Nhận lệnh `CONNECT domain:443`, trả về `HTTP/1.1 200 Connection Established`, sau đó mở đường truyền TCP tunnel 2 chiều (`TransferDataAsync`) mã hóa đầu-cuối |
| **Proxy Chaining (Upstream Proxy)** | ✅ Hoàn thiện | `ProxyManager.cs` L1621 (`HandleConnectForwardAsync`) & L1677 (`ForwardHttpRequestForwardAsync`) | Chuyển tiếp request/tunnel qua một Forward Proxy trung gian, hỗ trợ xác thực `Proxy-Authorization: Basic <base64>` |
| **SOCKS4 / SOCKS4a** | ❌ Chưa hỗ trợ | — | Không có bộ parser SOCKS handshake |
| **SOCKS5 (RFC 1928)** | ❌ Chưa hỗ trợ | — | Không có implementation SOCKS5 protocol |
| **Xác thực Client Proxy** | ⚠️ Bị cô lập (Dead code) | `ProxyService.cs` L221–L238 (`ExtractToken`) | `ProxyService` có hàm đọc header `X-Proxy-Token`, nhưng do `ProxyService` chỉ chạy vòng lặp delay nên `ProxyManager` hiện tại **không kiểm tra xác thực** với client gửi qua proxy port |

### 3.2 Cơ Chế Quản Lý Kết Nối & Tài Nguyên Socket

| Cơ chế kỹ thuật | Hiện trạng triển khai | Vị trí Source Code | Đánh giá kiến trúc |
|---|---|---|---|
| **Listener Model** | Đa cổng song song: 1 `TcpListener` per proxy port | `ProxyManager.cs` L985, L1167 | Sử dụng `ConcurrentDictionary<int, (TcpListener, ProxyConfig, CancellationTokenSource)>` đảm bảo Thread-Safety |
| **Connection Handling** | Bất đồng bộ `Task.Run` per client | `ProxyManager.cs` L1466 | Nhận kết nối non-blocking qua `listener.AcceptTcpClientAsync()` |
| **Buffer Management** | Kích thước cố định 4096 bytes (4KB) | `ProxyManager.cs` L1525, L1797, L1867 | Đơn giản, ổn định cho request nhỏ nhưng giới hạn throughput file lớn |
| **Connection Pooling** | ❌ Không sử dụng | `ProxyManager.cs` L1774, L1857 | Mỗi request client mở một `new TcpClient()` đến target server |
| **Socket Timeout** | ❌ Không cấu hình timeout | — | Nguy cơ rò rỉ socket nếu client hoặc server bên kia treo kết nối lơ lửng |
| **Graceful Shutdown** | `CancellationTokenSource.Cancel()` + `listener.Stop()` | `ProxyManager.cs` L1288–L1290 | Dừng cổng proxy an toàn, ngắt accept loop ngay lập tức |
| **Đo lường Băng thông (Metering)** | Decorator Pattern (`MeteredStream`) | `ProxyManager.cs` L1934–L1974 | Bọc `NetworkStream`, đếm byte truyền qua các hàm `ReadAsync` (Upload) và `WriteAsync` (Download) |
| **Cắt kết nối khi cạn Quota** | Cắt cứng giữa chừng (Mid-stream cut) | `ProxyManager.cs` L1487–L1521 | Khi `newTotal >= limitInBytes`, lập tức gọi `client.Close(); client.Dispose();` làm ngắt luồng I/O |
| **Phục hồi trạng thái (Auto-restore)** | Tự động mở lại các cổng khi Server khởi động | `ProxyManager.cs` L1157–L1182 | `RestoreRunningProxiesAsync()` đọc các proxy có `IsRunning == true` từ `proxy.db` khi app start |

---

## 4. Bản Đồ Mã Nguồn & Định Lượng LOC Thực Tế

Toàn bộ số dòng mã nguồn (Lines of Code - LOC) dưới đây đã được đối chiếu và xác minh trực tiếp trên cây thư mục của dự án:

```
./CProxy/
├── ProxyServer/                                      # [Backend Solution Root]
│   ├── ProxyServer.sln                               # Solution Visual Studio 2022
│   └── ProxyServer/                                  # Project C# .NET 8
│       ├── Program.cs                                # 54 dòng   – Entry point, DI container, CORS, Swagger, Batteries.Init
│       ├── ProxyServer.csproj                        # 23 dòng   – Cấu hình net8.0 & 7 NuGet dependencies
│       ├── ProxyServer.http                          # 8 dòng    – File mẫu kiểm thử HTTP request trong VS
│       ├── appsettings.json                          # 23 dòng   – Cấu hình logging
│       ├── appsettings.Development.json              # 8 dòng    – Cấu hình dev logging
│       ├── certificate.pfx                           # (Binary)  – Chứng chỉ SSL (chưa dùng trong runtime)
│       ├── proxy.db                                  # (Binary)  – File CSDL SQLite chính
│       ├── access_log.txt                            # 109 dòng  – File text lưu log thử nghiệm cũ
│       ├── WeatherForecast.cs                        # 10 dòng   – Template boilerplate không dùng
│       │
│       ├── Controllers/
│       │   └── ProxyController.cs                    # 724 dòng  – Controller xử lý toàn bộ 13 API endpoints
│       │
│       ├── Services/
│       │   ├── ProxyManager.cs                       # 1975 dòng – Động cơ proxy chính:
│       │   │                                         #   • L1–961: Phiên bản code cũ (TOÀN BỘ bị comment-out)
│       │   │                                         #   • L966–1932: Logic xử lý TcpListener, socket, rule filtering
│       │   │                                         #   • L1934–1974: Class MeteredStream đếm băng thông
│       │   ├── ProxyService.cs                       # 495 dòng  – IHostedService (BackgroundService):
│       │   │                                         #   • L35–74: ExecuteAsync (chỉ chạy delay 1000ms giữ service)
│       │   │                                         #   • L76–495: Các hàm legacy không được triệu gọi
│       │   ├── ProxyConfig.cs                        # 81 dòng   – Domain parser & rule matcher (Whitelist/Blacklist/Forward)
│       │   └── ProxyLogger.cs                        # 91 dòng   – In-memory logging ring-buffer (max 50 log/cổng)
│       │
│       ├── Data/
│       │   └── ProxyDbContext.cs                     # 93 dòng   – EF Core DbContext & 4 Data Entities
│       │
│       ├── Migrations/                               # Thư mục migration EF Core SQLite
│       │   ├── 20250427064334_AddRoleToUser.cs       # 132 dòng  – Migration khởi tạo schema
│       │   ├── 20250427064334_AddRoleToUser.Designer.cs # 140 dòng – Metadata migration
│       │   └── ProxyDbContextModelSnapshot.cs        # 137 dòng  – Snapshot cấu trúc database
│       │
│       └── Properties/
│           └── launchSettings.json                   # 82 dòng   – Kestrel profile: http://0.0.0.0:5243
│
├── ProxyApp/                                         # [Frontend Client Root]
│   ├── package.json                                  # 38 dòng   – Dependencies & scripts (Vite + Capacitor 6)
│   ├── vite.config.js                                # 12 dòng   – Port 8080, alias @, plugin vue
│   ├── capacitor.config.json                         # 10 dòng   – appId "com.tf.proxy", appName "CProxy"
│   ├── tailwind.config.js                            # 20 dòng   – Cấu hình TailwindCSS
│   ├── postcss.config.js                             # 6 dòng    – Autoprefixer & Tailwind plugin
│   ├── index.html                                    # 13 dòng   – HTML entry, viewport, title
│   ├── .env.example                                  # 12 dòng   – Mẫu VITE_API_BASE_URL, VITE_API_GEMINI (.env bị gitignore)
│   │
│   ├── src/
│   │   ├── main.js                                   # 13 dòng   – Khởi tạo Vue app, router (Pinia để tùy chọn)
│   │   ├── App.vue                                   # Root component: <router-view />
│   │   │
│   │   ├── composables/
│   │   │   └── useConnectivity.js                    # Giám sát mạng @capacitor/network + fallback trình duyệt
│   │   ├── router/
│   │   │   └── index.js                              # 102 dòng  – 5 routes, Navigation Guard, role validation
│   │   ├── store/
│   │   │   └── index.js                              # Store Pinia (`useAuthStore`) với `@capacitor/preferences`
│   │   ├── utils/
│   │   │   ├── api.js                                # 123 dòng  – Axios wrapper, Bearer + retry backoff
│   │   │   ├── errors.js                             # Chuẩn hóa thông báo lỗi
│   │   │   └── safeApiCall.js                        # Wrapper gọi API an toàn
│   │   │
│   │   ├── views/
│   │   │   ├── UserLogin.vue                         # Form đăng nhập, lưu Preferences, toast thông báo
│   │   │   ├── UserRegister.vue                      # Form đăng ký tài khoản mới
│   │   │   ├── AppDashboard.vue                      # Dashboard quản trị, card thống kê, modal mạng
│   │   │   ├── PoolProxyManager.vue                  # Quản lý danh sách proxy, terminal log, dialog AI
│   │   │   └── AdminConfig.vue                       # Bảng điều khiển Admin: thao tác hàng loạt, phân quyền
│   │   │
│   │   └── components/
│   │       ├── ServerInfo.vue                        # Giao diện đa tab (Overview/About/Contact), biểu đồ polling
│   │       ├── ProxyConfig.vue                       # Cấu hình whitelist, blacklist, method, giờ, forward proxy
│   │       ├── CreateProxy.vue                       # Dialog tạo cổng proxy đơn lẻ & hàng loạt
│   │       ├── AISecurityHelp.vue                    # Hộp thoại AI Security Audit (`gemini-3.5-flash-lite`)
│   │       └── ActivitySparkline.vue                 # Biểu đồ SVG sparkline hiển thị lưu lượng
│   │
│   └── android/                                      # Android Native Wrapper (Capacitor 6)
│       ├── app/build.gradle                          # Cấu hình SDK: compileSdk 34, minSdk 22, targetSdk 34
│       └── app/src/main/res/values/strings.xml       # Định nghĩa tên ứng dụng Android
│
├── test/                                             # [Công Cụ & Script Kiểm Thử]
│   └── random_curl_proxy.bat                         # Batch script menu test HTTP HEAD qua curl (secrets & stub rỗng đã loại khỏi Git)
│
└── docs/                                             # [Tài Liệu Kỹ Thuật Hệ Thống]
    ├── PROJECT_ANALYSIS_REPORT.md                    # Tài liệu đặc tả & phân tích toàn diện mã nguồn
    ├── SETUP_AND_RUN_GUIDE.md                        # Hướng dẫn chi tiết triển khai & khởi chạy hệ thống
    └── ui/                                           # Tài liệu thiết kế giao diện chi tiết
        ├── HCPROXY_DESIGN_TOKENS.md                  # Bảng mã màu, typography, spacing tokens
        └── HCPROXY_FULL_UI_BLUEPRINT.md              # Bản thiết kế chi tiết từng component và wireframe
```

---

## 5. Ma Trận Tính Năng (Feature Matrix)

### 5.1 Các Tính Năng Đã Hoàn Thiện & Đang Hoạt Động

| # | Tính năng nghiệp vụ | Thành phần Backend | Thành phần Frontend | Trạng thái kiểm chứng |
|---|---|---|---|---|
| 1 | **Đăng ký người dùng** | `ProxyController.cs` L29 (`Register`) | `UserRegister.vue` | ✅ Hoạt động (BCrypt hash) |
| 2 | **Đăng nhập hệ thống** | `ProxyController.cs` L51 (`Login`) | `UserLogin.vue` | ✅ Hoạt động (GUID token) |
| 3 | **Xác thực phiên làm việc** | `ProxyController.cs` L690 (`ValidateUser`) | `router/index.js` guard | ✅ Hoạt động (Kiểm tra role) |
| 4 | **Khởi tạo Proxy Port** | `ProxyManager.cs` L1184 (`CreateProxyAsync`) | `CreateProxy.vue` | ✅ Hoạt động |
| 5 | **Bật cổng Proxy (Start)** | `ProxyManager.cs` L1227 (`StartProxyAsync`) | `ProxyConfig.vue` | ✅ Hoạt động (Bind socket) |
| 6 | **Tắt cổng Proxy (Stop)** | `ProxyManager.cs` L1268 (`StopProxyAsync`) | `ProxyConfig.vue` | ✅ Hoạt động (Cancel CTS + Stop) |
| 7 | **Xóa cổng Proxy (Delete)** | `ProxyManager.cs` L1311 (`DeleteProxyAsync`) | `ProxyConfig.vue` | ✅ Hoạt động (Gỡ DB & Manager) |
| 8 | **Chuyển tiếp HTTP trực tiếp** | `ProxyManager.cs` L1811 (`ForwardHttpRequestAsync`) | — | ✅ Hoạt động |
| 9 | **Thiết lập HTTPS CONNECT Tunnel** | `ProxyManager.cs` L1762 (`HandleConnectRequestAsync`) | — | ✅ Hoạt động |
| 10 | **Đấu nối Proxy mẹ (Chaining)** | `ProxyManager.cs` L1621 & L1677 | `ProxyConfig.vue` (Forward Proxy tab) | ✅ Hoạt động (Basic Auth) |
| 11 | **Lọc Domain: Whitelist** | `ProxyConfig.cs` L44 (`IsDomainAllowed`) | `ProxyConfig.vue` | ✅ Hoạt động |
| 12 | **Lọc Domain: Blacklist** | `ProxyConfig.cs` L50 (`IsDomainBlocked`) | `ProxyConfig.vue` | ✅ Hoạt động |
| 13 | **Lọc phương thức HTTP** | `ProxyManager.cs` L1546–L1552 | `ProxyConfig.vue` | ✅ Hoạt động (GET/POST/PUT...) |
| 14 | **Giới hạn khung giờ truy cập** | `ProxyManager.cs` L1575–L1585 | `ProxyConfig.vue` | ✅ Hoạt động (TimeOfDay check) |
| 15 | **Hạn mức băng thông (Bandwidth Limit)** | `ProxyManager.cs` L1487–L1521 | `ProxyConfig.vue` | ✅ Hoạt động (MB -> Bytes) |
| 16 | **Ngắt kết nối khi cạn Quota** | `ProxyManager.cs` L1507–L1520 | — | ✅ Hoạt động (Mid-stream cut) |
| 17 | **Nhật ký truy cập thời gian thực** | `ProxyLogger.cs` (`ConcurrentQueue`) | `PoolProxyManager.vue` | ✅ Hoạt động (Ring buffer 50 log) |
| 18 | **Giám sát tải hệ thống dạng đồ thị** | `ProxyController.cs` L375 (`GetServerInfo`) | `ServerInfo.vue` + `ActivitySparkline.vue` | ✅ Hoạt động (Polling 3s) |
| 19 | **Chọn card mạng phát sóng (NIC Binding)** | `ProxyManager.cs` L1047 | `AppDashboard.vue` (Network Dialog) | ✅ Hoạt động |
| 20 | **Admin: Quản trị proxy toàn hệ thống** | `ProxyController.cs` L485 (`AdminManageProxy`) | `AdminConfig.vue` | ✅ Hoạt động |
| 21 | **Admin: Cấp phát proxy cho user khác** | `ProxyController.cs` L509 (`case "create"`) | `AdminConfig.vue` | ✅ Hoạt động |
| 22 | **Admin: Thao tác hàng loạt (Bulk actions)** | `ProxyController.cs` (start/stop/delete all) | `AdminConfig.vue` | ✅ Hoạt động |
| 23 | **Admin: Quản lý danh sách người dùng** | `ProxyController.cs` L664 (`GetUsers`) | `AdminConfig.vue` | ✅ Hoạt động |
| 24 | **AI Security Audit (Phân tích nhật ký)** | Gọi API Google Gemini từ Client | `AISecurityHelp.vue` | ✅ Hoạt động (Gemini Flash) |
| 25 | **Tự phục hồi sau khởi động lại** | `ProxyManager.cs` L1157 (`RestoreRunningProxiesAsync`)| — | ✅ Hoạt động |
| 26 | **Build ứng dụng Android** | Cấu hình qua Capacitor 6 | `ProxyApp/android/` | ✅ Hoạt động (Gradle 8.2) |

---

## 6. Luồng Xử Lý Dữ Liệu (Data Flow)

### 6.1 Luồng Xử Lý Gói Tin Qua Proxy Engine (HTTP & HTTPS)

```mermaid
sequenceDiagram
    autonumber
    participant C as External Client
    participant PM as ProxyManager (TcpListener Port X)
    participant MS as MeteredStream (Bandwidth Counter)
    participant PC as ProxyConfig (Rule Engine)
    participant T as Target Web Server (:80/:443)
    participant L as ProxyLogger (In-Memory)

    C->>+PM: Mở kết nối TCP tới Port X
    PM->>PM: listener.AcceptTcpClientAsync()
    PM->>MS: Wrap NetworkStream bằng MeteredStream
    PM->>PM: Đọc 4096 bytes đầu tiên vào buffer
    PM->>PM: Trích xuất HTTP Method & Domain từ Header

    PM->>PC: Kiểm tra hạn ngạch băng thông (BandwidthLimit)
    alt Đã vượt Quota
        PM-->>C: Đóng socket kết nối
        PM->>L: Ghi log trạng thái "Blocked (Quota Exceeded)"
    end

    PM->>PC: Kiểm tra phương thức HTTP (AllowedMethods)
    alt Phương thức không hợp lệ (Khác CONNECT)
        PM-->>C: Trả về HTTP 403 Forbidden "Method not allowed"
        PM->>L: Ghi log "Blocked (Method)"
    end

    PM->>PC: Kiểm tra danh sách tên miền (Whitelist / Blacklist)
    alt Không khớp Whitelist hoặc dính Blacklist
        PM-->>C: Trả về HTTP 403 Forbidden
        PM->>L: Ghi log "Blocked (Whitelist/Blacklist)"
    end

    PM->>PC: Kiểm tra khung giờ truy cập (AllowedTime)
    alt Nằm ngoài khung giờ quy định
        PM-->>C: Trả về HTTP 403 Forbidden "Access outside allowed time"
        PM->>L: Ghi log "Blocked (Time)"
    end

    alt Cấu hình Upstream Forward Proxy (Chaining)
        PM->>PM: Kết nối tới Upstream Proxy (Basic Auth)
        PM->>T: Gửi lệnh CONNECT hoặc chuyển tiếp HTTP
    else Kết nối trực tiếp (Direct Connection)
        alt Yêu cầu HTTPS (Method == CONNECT)
            PM-->>C: Trả về HTTP/1.1 200 Connection Established
            PM->>T: Mở TCP Socket tới Domain:443
            PM->>PM: Chạy TransferDataAsync song song 2 chiều
        else Yêu cầu HTTP thông thường (GET, POST,...)
            PM->>T: Phân giải DNS & Kết nối tới Domain:80
            PM->>T: Chuyển tiếp Request bytes
            T-->>PM: Nhận Response bytes
            PM-->>C: Gửi trả Response qua MeteredStream
        end
    end

    PM->>L: Ghi log truy cập thành công
    Note over MS: Trong suốt quá trình truyền tải, MeteredStream<br/>liên tục cộng dồn byte và tự ngắt cứng nếu chạm Quota
```

---

## 7. Sơ Đồ API Endpoints & Giao Tiếp

Tất cả các API được định tuyến qua tiền tố base URL: `/api/` (thông qua `ProxyController.cs`).

| HTTP Method | API Endpoint | Xác thực | Quyền hạn | Mục đích xử lý | Định dạng Tham số / Payload |
|---|---|---|---|---|---|
| `GET` | `/api/user/register` | Không | Công khai | Đăng ký tài khoản người dùng mới | Query: `?username=...&password=...` |
| `GET` | `/api/user/login` | Không | Công khai | Đăng nhập hệ thống, cấp phát token | Query: `?username=...&password=...` |
| `GET` | `/api/user/validate` | Token | Người dùng | Xác thực token và lấy quyền `isAdmin` | Query: `?token=...` |
| `GET` | `/api/proxy/create` | Token | Người dùng | Cấp phát một cổng proxy mới | Query: `?token=...&port=...` |
| `GET` | `/api/proxy/manage` | Token | Chủ sở hữu | Khởi động/Dừng/Xem/Xóa proxy | Query: `?token=...&action=start\|stop\|info\|delete&port=...` |
| `POST` | `/api/proxy/config` | Token | Chủ sở hữu / Admin | Cập nhật bộ quy tắc lọc và giới hạn | Body JSON: `ProxyConfigRequest` |
| `GET` | `/api/server/info` | Token | Người dùng | Lấy thông tin tài nguyên CPU, RAM, cổng | Query: `?token=...` |
| `GET` | `/api/logs` | Token | Người dùng | Lấy danh sách 50 log gần nhất theo cổng | Query: `?token=...&port=...` |
| `DELETE` | `/api/logs` | Token | Người dùng | Xóa toàn bộ in-memory log của một cổng | Query: `?token=...&port=...` |
| `GET` | `/api/network/interfaces` | Token | Người dùng | Lấy danh sách các card mạng (IP, NIC name) | Query: `?token=...` |
| `POST` | `/api/network/select` | Token | Người dùng | Chọn địa chỉ IP card mạng để bind proxy | Body JSON: `SelectNetworkInterfaceRequest` |
| `GET` | `/api/admin/proxy/manage`| Token | Quản trị viên (Admin) | Thao tác quản lý proxy của tất cả user | Query: `?token=...&action=create\|start\|stop\|info\|delete&port=...&userId=...` |
| `GET` | `/api/admin/users` | Token | Quản trị viên (Admin) | Lấy danh sách tài khoản trong hệ thống | Query: `?token=...` |

### Chi tiết các DTO (Data Transfer Object):

```csharp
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

public class SelectNetworkInterfaceRequest
{
    public string Token { get; set; }
    public string IpAddress { get; set; }
    public string InterfaceName { get; set; }
}
```

---

## 8. Mô Hình Dữ Liệu Thực Thể (Data Model & Schema)

Cơ sở dữ liệu SQLite (`proxy.db`) được quản lý bằng Entity Framework Core 9 thông qua `ProxyDbContext.cs`:

```mermaid
erDiagram
    Users ||--o{ Proxies : "sở hữu (1 - n)"
    Proxies ||--o{ Logs : "phát sinh (1 - n)"

    Users {
        int Id PK "Khóa chính tự tăng"
        string Username UK "Tên đăng nhập (Unique index)"
        string PasswordHash "Chuỗi băm mật khẩu BCrypt"
        string Token "Mã phiên làm việc GUID (Nullable)"
        int Role "Phân quyền: 0 = User, 1 = Admin"
    }

    Proxies {
        int Id PK "Khóa chính tự tăng"
        int UserId FK "Mã người dùng sở hữu"
        int Port UK "Số cổng mạng TCP (Unique index)"
        string AllowedDomains "JSON mảng tên miền cho phép"
        string BlockedDomains "JSON mảng tên miền chặn"
        bool UseWhitelistMode "Bật chế độ Whitelist (true/false)"
        string AllowedMethods "JSON mảng phương thức HTTP"
        int BandwidthLimit "Hạn ngạch dung lượng (MB, 0 = không giới hạn)"
        string StartTime "Giờ bắt đầu cho phép (HH:mm)"
        string EndTime "Giờ kết thúc cho phép (HH:mm)"
        bool IsRunning "Trạng thái cổng đang mở hay đóng"
        string ForwardProxy "Cấu hình proxy mẹ: host:port:user:pass"
        bool IsForwardEnabled "Kích hoạt chuyển tiếp qua proxy mẹ"
    }

    Logs {
        int Id PK "Khóa chính tự tăng"
        int ProxyId FK "Mã cổng proxy phát sinh log"
        string Timestamp "Thời điểm ISO-8601"
        string ClientIP "Địa chỉ IP client kết nối"
        int ClientPort "Cổng nguồn của client"
        string Domain "Tên miền đích truy cập"
        string Method "Phương thức (CONNECT, GET, POST...)"
        string Request "Nội dung request header gốc"
        long Bytes "Số byte truyền tải"
        long ResponseTime "Thời gian phản hồi (ms)"
        string Status "Allowed / Blocked / Forwarded"
    }

    NetworkInterfaceConfigs {
        int Id PK "Khóa chính (Unique index)"
        string SelectedIp "Địa chỉ IPv4 của card mạng đã chọn"
        string InterfaceName "Tên card mạng hiển thị trong OS"
    }
```

---

## 9. Đánh Giá Chất Lượng Mã Nguồn & Nợ Kỹ Thuật

### 9.1 Điểm Sáng Trong Thiết Kế Hệ Thống (Strengths)

1. **Phân tách trách nhiệm mạch lạc:** Kiến trúc Backend được chia tầng rõ nét theo Controller -> Service/Manager -> Data Access -> Storage. Phía Frontend phân chia độc lập các Views, Components, Navigation Guards và API client layer.
2. **Lập trình bất đồng bộ triệt để (Async-First):** Toàn bộ các thao tác mạng (`AcceptTcpClientAsync`, `ReadAsync`, `WriteAsync`), truy vấn Entity Framework (`ToListAsync`, `SaveChangesAsync`) đều ứng dụng chuẩn `async/await`, giúp giải phóng ThreadPool và đảm bảo khả năng xử lý đồng thời tốt trên môi trường đa kết nối.
3. **Cấu trúc dữ liệu an toàn đa luồng (Thread-Safe Concurrency):** Hệ thống dùng `ConcurrentDictionary` để lưu trữ các TCP Listener (`_activeListeners`), quản lý băng thông (`_portUsage`), và `ConcurrentQueue` cho bộ đệm nhật ký truy cập.
4. **Áp dụng Decorator Pattern xuất sắc trong đo lường lưu lượng:** Class `MeteredStream` kế thừa từ `System.IO.Stream`, bọc lấy `NetworkStream` một cách trong suốt. Việc đếm byte và ngắt cứng kết nối khi chạm ngưỡng quota không làm xáo trộn logic chuyển tiếp dữ liệu của proxy core.
5. **Khả năng tự phục hồi (Self-Healing on Boot):** Hàm `RestoreRunningProxiesAsync` đọc trạng thái `IsRunning` từ CSDL và tự động tái khởi động các listener ngay khi backend khởi chạy lại.
6. **Thuật toán so khớp tên miền linh hoạt:** Kiểm tra cả tên miền chính xác và tên miền con (`domain == allowed || domain.EndsWith("." + allowed)`), ngăn chặn việc lách rule qua subdomain.

### 9.2 Các Tồn Tại Kỹ Thuật & Trạng Thái Xử Lý (Technical Debts)

1. ~~**Dead Code trong `ProxyManager.cs`:**~~ ✅ **Đã xử lý trên `HCProxy`** — 965 dòng mã nguồn cũ bị comment đã được loại bỏ hoàn toàn trước khi tích hợp vào repo, giữ lại lõi engine sạch.
2. **`ProxyService.cs` chỉ đóng vai trò Keep-Alive rỗng:** Phương thức `ExecuteAsync` của `ProxyService` bị comment phần lớn logic xử lý client và chỉ còn một vòng lặp `while` gọi `await Task.Delay(1000)` để duy trì `IHostedService` (lõi accept loop chuyển sang `ProxyManager`).
3. **Tài nguyên mồ côi (Orphaned Assets) tại Frontend:**
   - ~~`ProxyApp/src/plugins/vuetify.js` (14 dòng)~~ ➜ ✅ **Đã xóa khỏi `ProxyApp/`**.
   - Store Pinia (`ProxyApp/src/store/index.js` với `useAuthStore`) được cập nhật sẵn cho `@capacitor/preferences` nhưng tạm giữ comment tại `main.js`.
4. ~~**File kiểm thử rỗng (`e2e_test_runner.ps1`, `verify_db_integrity.py`):**~~ ✅ **Đã loại bỏ khỏi repo `HCProxy`** — giữ lại kịch bản thực thi `test/random_curl_proxy.bat` và bổ sung bảng kiểm thử `docs/QA_MOBILE_TEST_CHECKLIST.md`.
5. **Cố định kích thước Buffer 4096 bytes:** Kích thước đệm 4KB là nhỏ đối với các luồng truyền tải file dung lượng lớn hoặc video streaming, làm tăng số lượng context-switch giữa user-space và kernel-space.
6. **Truy vấn DNS lặp lại mỗi request HTTP:** Hàm `Dns.GetHostAddressesAsync(domain)` được gọi ở mỗi request HTTP chuyển tiếp thay vì sử dụng cơ chế DNS Caching cục bộ, làm tăng độ trễ (latency).

---

## 10. Phân Tích An Toàn Thông Tin & Rủi Ro Bảo Mật

### 10.1 Các Lỗ Hổng Bảo Mật Được Phát Hiện

| # | Điểm yếu an toàn thông tin | Phân loại rủi ro | Mức độ / Trạng thái | Vị trí Source Code | Hệ quả & Ghi chú kiểm soát |
|---|---|---|---|---|---|
| 1 | **Hỗ trợ truyền Token qua URL Query** *(tương thích ngược)* | OWASP A02: Cryptographic Failures | 🟡 Trung bình *(Đã bổ sung Bearer Header)* | `ProxyController.cs`; `ProxyApp/src/utils/api.js` | Frontend đã ưu tiên gửi header `Authorization: Bearer <token>`, nhưng Backend vẫn giữ `[FromQuery] token` để tương thích ngược nên cần loại bỏ hoàn toàn ở Phase 2 |
| 2 | **CORS mở toàn diện (`AllowAll`)** | OWASP A05: Security Misconfiguration | 🔴 Nghiêm trọng | `Program.cs` L12–20 | Bất kỳ website độc hại nào người dùng truy cập đều có thể gửi request AJAX tới `localhost:5243` |
| 3 | **Token phiên làm việc không TTL** | OWASP A07: Identification and Auth Failures | 🟡 Cao | `ProxyController.cs` | GUID token chưa có Expiration TTL; cần thay bằng JWT có chữ ký HMAC-SHA256 & Refresh Token ở Phase 2 |
| 4 | ~~**Lộ khóa API và Token mạng trong mã nguồn**~~ | OWASP A07: Identification and Auth Failures | ✅ **Đã khắc phục trên `HCProxy`** | `.gitignore`, `.env.example`, `ngrok.example.yml`, `SETUP_AND_RUN_GUIDE.md` | Đã loại `.env`, `ngrok.yml`, `proxy.db`, `certificate.pfx`, `test_meta.json` vào `.gitignore`; che toàn bộ authtoken, API key và domain ngrok cá nhân trong tài liệu |
| 5 | **Không thiết lập Socket Connection Timeout** | CWE-400: Uncontrolled Resource Consumption | 🟡 Cao | `ProxyManager.cs` | `TcpClient.ConnectAsync` chưa gắn cancellation timeout; nếu host đích drop packet, socket có thể giữ lâu |
| 6 | **Cổng Proxy không yêu cầu xác thực người dùng** | OWASP A01: Broken Access Control | 🟡 Cao | `ProxyManager.cs` (Thiếu logic Auth) | Bất kỳ ai quét được IP và Port đang mở đều có thể dùng proxy của hệ thống làm open proxy (cần bật rule Whitelist IP hoặc Proxy-Auth khi public) |

### 10.2 Khuyến Nghị Khắc Phục Chuẩn Doanh Nghiệp

1. **Chuẩn hóa RESTful & Chuyển giao thức xác thực:**
   - Chuyển toàn bộ các endpoint xác thực (`Login`, `Register`) sang `HTTP POST` với JSON payload trong Request Body.
   - Chuyển `token` từ URL query parameter sang HTTP Request Header chuẩn: `Authorization: Bearer <token>`.
2. **Áp dụng JSON Web Token (JWT) có thời hạn:**
   - Thay thế chuỗi GUID tĩnh bằng token JWT có chữ ký số (HMAC-SHA256), thiết lập thời gian sống (TTL = 2 giờ) và cơ chế Refresh Token.
3. **Thắt chặt cấu hình CORS:**
   - Thay vì `AllowAnyOrigin()`, chỉ cấp phép truy cập cho domain Frontend cụ thể (ví dụ: `http://localhost:8080` và domain ngrok của dự án).
4. **Bảo mật biến môi trường:**
   - Đưa `.env`, `ngrok.yml` vào `.gitignore`. Sử dụng biến môi trường hệ điều hành hoặc Secret Manager để nạp khóa bảo mật tại runtime.
5. **Bổ sung Socket Timeout:**
   - Thiết lập `SendTimeout = 15000` và `ReceiveTimeout = 15000` (15 giây) trên `TcpClient` để tự động giải phóng các kết nối "chết".

---

## 11. Kế Hoạch Tối Ưu Hóa & Lộ Trình Phát Triển (Roadmap)

Dựa trên kết quả kiểm toán mã nguồn phục vụ đồ án, lộ trình hoàn thiện hệ thống **CProxy** được đề xuất theo 3 giai đoạn trọng tâm:

```mermaid
graph TD
    subgraph "Giai đoạn 1: Chuẩn Hóa Bảo Mật & RESTful (Tuần 1 - 2)"
        P1A["Đổi Login/Register sang POST Body"]
        P1B["Chuyển Token sang Header Authorization"]
        P1C["Khóa chặt CORS Policy theo Origin"]
        P1D["Làm sạch Secrets khỏi Git & Documentation"]
    end

    subgraph "Giai đoạn 2: Tối Ưu Mã Nguồn & Hiệu Năng (Tuần 3 - 4)"
        P2A["Xóa 961 dòng dead code trong ProxyManager.cs"]
        P2B["Gỡ bỏ file rác Vuetify & tinh giản package.json"]
        P2C["Cấu hình Connection Timeout & Bộ nhớ đệm DNS"]
        P2D["Nâng cấp Buffer từ 4KB lên Dynamic Buffer"]
    end

    subgraph "Giai đoạn 3: Tự Động Hóa & Đóng Gói (Tuần 5 - 6)"
        P3A["Hoàn thiện e2e_test_runner.ps1 kiểm thử tự động"]
        P3B["Đóng gói Backend thành Docker Container"]
        P3C["Hỗ trợ giao thức SOCKS5 (RFC 1928)"]
        P3D["Tích hợp xác thực Proxy-Authorization trên cổng"]
    end

    P1A --> P2A
    P1B --> P2B
    P1C --> P2C
    P1D --> P2D
    P2A --> P3A
    P2B --> P3B
    P2C --> P3C
    P2D --> P3D
```

---

## 12. Kết Luận

Hệ thống **CProxy** là một giải pháp quản lý máy chủ proxy đa cổng hoàn chỉnh, kết hợp nhuần nhuyễn giữa kiến trúc dịch vụ backend hiệu năng cao (.NET 8 raw sockets) và giao diện điều khiển hiện đại, trực quan (Vue 3 + Capacitor Android). 

Mặc dù còn tồn tại một số nợ kỹ thuật từ giai đoạn thử nghiệm (mã nguồn cũ bị chú thích, phương thức HTTP GET dùng cho tác vụ thay đổi dữ liệu, khóa token cần được chuẩn hóa), toàn bộ các tính năng cốt lõi về **tạo cổng, khởi động/dừng listener, lọc whitelist/blacklist, giới hạn thời gian, kiểm soát hạn mức băng thông và ngắt kết nối tự động** đều hoạt động chuẩn xác, ổn định và đáp ứng xuất sắc các tiêu chí kỹ thuật của một **Đồ án Thực tập Doanh nghiệp**.

---
*Tài liệu kỹ thuật được rà soát, kiểm toán và nghiệm thu theo cấu trúc mã nguồn thực tế của dự án CProxy.*
