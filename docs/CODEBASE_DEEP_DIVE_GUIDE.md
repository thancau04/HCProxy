# 📘 CODEBASE DEEP DIVE GUIDE — CProxy

> **Tài liệu nắm bắt mã nguồn chuyên sâu**  
> Phiên bản: 1.0 | Ngày biên soạn: 2026-10-22  
> Dự án: **CProxy** — Hệ thống Proxy Server tự xây dựng bằng .NET 8 + Vue 3 + Capacitor

---

## MỤC LỤC

- [PHẦN 1: BỨC TRANH TỔNG THỂ & MỐI LIÊN KẾT GIỮA CÁC FILE](#phần-1-bức-tranh-tổng-thể--mối-liên-kết-giữa-các-file)
- [PHẦN 2: GIẢI PHẪU CHI TIẾT BACKEND (.NET 8)](#phần-2-giải-phẫu-chi-tiết-backend-net-8)
- [PHẦN 3: GIẢI PHẪU CHI TIẾT FRONTEND (VUE 3 + CAPACITOR)](#phần-3-giải-phẫu-chi-tiết-frontend-vue-3--capacitor)
- [PHẦN 4: 4 LUỒNG CHẠY THỰC TẾ TỪ ĐẦU ĐẾN CUỐI](#phần-4-4-luồng-chạy-thực-tế-từ-đầu-đến-cuối)
- [PHẦN 5: BỘ CÂU HỎI & TRẢ LỜI VẤN ĐÁP BẢO VỆ ĐỒ ÁN](#phần-5-bộ-câu-hỏi--trả-lời-vấn-đáp-bảo-vệ-đồ-án)

---

# PHẦN 1: BỨC TRANH TỔNG THỂ & MỐI LIÊN KẾT GIỮA CÁC FILE

## 1.1 Sơ đồ phụ thuộc tổng thể (Dependency Graph)

```mermaid
graph TD
    subgraph "🖥️ BACKEND — .NET 8 Web API"
        ProgramCS["Program.cs<br/>(Entry Point)"]
        ProxyService["Services/ProxyService.cs<br/>(BackgroundService)"]
        ProxyManager["Services/ProxyManager.cs<br/>(Singleton — Trái tim hệ thống)"]
        ProxyConfig["Services/ProxyConfig.cs<br/>(Bộ quy tắc cấu hình)"]
        ProxyLogger["Services/ProxyLogger.cs<br/>(Singleton — Log RAM)"]
        ProxyDbContext["Data/ProxyDbContext.cs<br/>(SQLite DbContext)"]
        ProxyController["Controllers/ProxyController.cs<br/>(REST API Gateway)"]
        MeteredStream["Services/ProxyManager.cs<br/>class MeteredStream<br/>(Decorator Stream)"]

        ProgramCS -->|"AddSingleton"| ProxyManager
        ProgramCS -->|"AddSingleton"| ProxyLogger
        ProgramCS -->|"AddHostedService"| ProxyService
        ProgramCS -->|"AddDbContext"| ProxyDbContext
        ProgramCS -->|"AddControllers"| ProxyController

        ProxyController -->|"inject"| ProxyManager
        ProxyController -->|"inject"| ProxyDbContext
        ProxyController -->|"inject"| ProxyLogger

        ProxyManager -->|"tạo scope → lấy"| ProxyDbContext
        ProxyManager -->|"inject"| ProxyLogger
        ProxyManager -->|"new ProxyConfig(proxy)"| ProxyConfig
        ProxyManager -->|"new MeteredStream()"| MeteredStream

        ProxyService -->|"inject"| ProxyManager
        ProxyService -->|"tạo scope → lấy"| ProxyDbContext
    end

    subgraph "🌐 FRONTEND — Vue 3 + Vite + Capacitor"
        MainJS["src/main.js"]
        Router["src/router/index.js"]
        ApiJS["src/utils/api.js"]
        
        LoginView["views/UserLogin.vue"]
        RegisterView["views/UserRegister.vue"]
        DashboardView["views/AppDashboard.vue"]
        PoolView["views/PoolProxyManager.vue"]
        AdminView["views/AdminConfig.vue"]
        
        ServerInfoComp["components/ServerInfo.vue"]
        CreateProxyComp["components/CreateProxy.vue"]
        ProxyConfigComp["components/ProxyConfig.vue"]
        AISecurityComp["components/AISecurityHelp.vue"]
        SparklineComp["components/ActivitySparkline.vue"]

        MainJS -->|"app.use(router)"| Router
        Router -->|"lazy import"| LoginView
        Router -->|"lazy import"| RegisterView
        Router -->|"lazy import"| DashboardView
        Router -->|"lazy import"| PoolView
        Router -->|"lazy import"| AdminView
        Router -->|"beforeEach → gọi"| ApiJS

        DashboardView -->|"import"| ServerInfoComp
        ServerInfoComp -->|"import"| SparklineComp
        ServerInfoComp -->|"gọi API"| ApiJS

        PoolView -->|"import"| CreateProxyComp
        PoolView -->|"import"| ProxyConfigComp
        ProxyConfigComp -->|"import"| AISecurityComp
        
        CreateProxyComp -->|"gọi API"| ApiJS
        ProxyConfigComp -->|"gọi API"| ApiJS
        AISecurityComp -->|"gọi API + Gemini"| ApiJS
    end

    subgraph "🔗 GIAO TIẾP HTTP"
        ApiJS <-->|"HTTP Request/Response"| ProxyController
        AISecurityComp -.->|"Direct HTTPS"| GeminiAPI["Google Gemini API"]
    end
```

## 1.2 Vòng đời khởi động hệ thống (Bootstrapping)

Khi gõ `dotnet run`, quá trình khởi động diễn ra theo thứ tự chính xác sau:

### Bước 1: `Program.cs` (L1–L54) — Cấu hình DI Container

```csharp
// Program.cs L9: Tạo builder
var builder = WebApplication.CreateBuilder(args);

// L12-L19: Đăng ký CORS cho phép mọi origin (AllowAll)
builder.Services.AddCors(options => { ... AllowAnyOrigin() ... });

// L28-L29: Đăng ký SQLite DbContext — SCOPED (mỗi request 1 instance)
builder.Services.AddDbContext<ProxyDbContext>(options =>
    options.UseSqlite("Data Source=proxy.db"));

// L32: Đăng ký ProxyService — BackgroundService (chạy ngầm)
builder.Services.AddHostedService<ProxyService>();

// L33-L34: Đăng ký SINGLETON — DUY NHẤT 1 instance suốt vòng đời app
builder.Services.AddSingleton<ProxyManager>();   // ← TRÁI TIM
builder.Services.AddSingleton<ProxyLogger>();     // ← BỘ NHỚ LOG

// L53: Khởi tạo SQLite engine
Batteries.Init();
```

**Tại sao `ProxyManager` phải là Singleton?** Vì nó quản lý `ConcurrentDictionary<int, (TcpListener, ProxyConfig, CancellationTokenSource)>` — bộ nhớ chứa tất cả các listener TCP đang mở. Nếu là Scoped/Transient thì mỗi request sẽ tạo instance mới → mất hết listener cũ.

**Tại sao `ProxyDbContext` phải là Scoped?** Vì Entity Framework Core quản lý Change Tracking theo từng request. Dùng Singleton sẽ gây race condition khi nhiều request cùng truy cập 1 DbContext.

### Bước 2: Constructor `ProxyManager` (L995–L1002) — Tự động phục hồi

Khi DI Container tạo instance Singleton `ProxyManager`, constructor chạy:

```csharp
// ProxyManager.cs L995-L1002
public ProxyManager(IServiceScopeFactory scopeFactory, ProxyLogger logger)
{
    _activeListeners = new ConcurrentDictionary<...>();  // Khởi tạo RAM store
    _scopeFactory = scopeFactory;   // Lưu factory để tự tạo scope khi cần
    _logger = logger;
    UpdateLocalIp();                // Bước 2a: Xác định IP bind
    Task.Run(() => RestoreRunningProxiesAsync()).GetAwaiter().GetResult(); // Bước 2b: BLOCKING WAIT
}
```

### Bước 2a: `UpdateLocalIp()` (L1116–L1155)

```
1. Tạo scope → lấy DbContext → đọc bảng NetworkInterfaceConfigs
2. Nếu có config đã lưu → parse IP → gán vào _localIp → return
3. Nếu không có → quét tất cả Network Interface vật lý:
   - Lọc: phải UP, không phải Loopback, không phải VMware/Virtual
   - Lấy IP IPv4 đầu tiên tìm thấy → gán _localIp
```

### Bước 2b: `RestoreRunningProxiesAsync()` (L1157–L1182)

```
1. Tạo scope → lấy DbContext
2. Query: SELECT * FROM Proxies WHERE IsRunning = true
3. Với mỗi proxy đang chạy:
   a. new TcpListener(_localIp, proxy.Port) → listener.Start()
   b. new ProxyConfig(proxy) → parse cấu hình từ DB record
   c. new CancellationTokenSource()
   d. Lưu tuple (listener, config, cts) vào _activeListeners[port]
   e. Fire-and-forget: Task.Run(() => HandleProxyAsync(port, listener, config, cts.Token))
```

**Kết quả:** Khi server restart, tất cả proxy có `IsRunning=true` trong DB sẽ tự động mở lại cổng TCP mà không cần user can thiệp.

### Bước 3: `ProxyService.ExecuteAsync()` (L70–L73) — Heartbeat

```csharp
// ProxyService.cs L70-73
protected override async Task ExecuteAsync(CancellationToken stoppingToken)
{
    while (!stoppingToken.IsCancellationRequested)
    {
        await Task.Delay(1000, stoppingToken); // Giữ service sống
    }
}
```

Lưu ý quan trọng: `ProxyService` hiện tại **KHÔNG** xử lý connection. Toàn bộ logic proxy đã được chuyển sang `ProxyManager.HandleProxyAsync()`. `ProxyService` chỉ là "keep-alive" cho `BackgroundService` framework.

---

# PHẦN 2: GIẢI PHẪU CHI TIẾT BACKEND (.NET 8)

## 2.1 `Services/ProxyManager.cs` — Trái tim của hệ thống

> **File: `ProxyServer/ProxyServer/Services/ProxyManager.cs`**  
> **Code thực tế bắt đầu từ dòng 966** (dòng 1–965 là phiên bản cũ đã comment out)  
> **Tổng cộng: ~1010 dòng code hoạt động (L966–L1975)**

### 2.1.1 Cấu trúc lưu trữ trong RAM (State Variables)

```csharp
// L985: Dictionary chính — KEY là Port, VALUE là tuple chứa 3 thứ
private readonly ConcurrentDictionary<int, 
    (TcpListener Listener, ProxyConfig Config, CancellationTokenSource Cts)
> _activeListeners;

// L988: Bộ đếm băng thông — KEY là Port, VALUE là tổng bytes đã dùng
private readonly ConcurrentDictionary<int, long> _portUsage = new();

// L992: IP address đang bind tất cả listener
private IPAddress _localIp;
```

**Tại sao dùng `ConcurrentDictionary`?**
- Nhiều thread cùng truy cập: Thread A đang `AcceptTcpClient`, Thread B gọi `StopProxyAsync`, Thread C đang ghi `_portUsage`.
- `ConcurrentDictionary` cung cấp lock-free reads và fine-grained locking cho writes → thread-safe mà không cần `lock()` thủ công.

### 2.1.2 Nhóm hàm Quản lý vòng đời Proxy

#### `CreateProxyAsync(int port, int userId)` — L1184–L1225

```
Mục đích: Tạo record proxy MỚI trong DB (chưa mở port TCP)

Luồng xử lý:
1. Tạo DB scope → kiểm tra port đã tồn tại chưa
   - Nếu tồn tại nhưng khác userId → throw "used by another user"
   - Nếu tồn tại cùng userId → throw "already exists"
2. Tạo object Proxy với tất cả trường mặc định:
   - AllowedDomains = "[]", BlockedDomains = "[]" (JSON empty array)
   - BandwidthLimit = 0, IsRunning = false, IsForwardEnabled = false
3. dbContext.Proxies.Add(proxy) → SaveChangesAsync()
4. Return true

Tham số: port (int) — cổng TCP, userId (int) — ID người tạo
Trả về: Task<bool> — true nếu thành công
```

#### `StartProxyAsync(int port, int userId)` — L1227–L1269

```
Mục đích: MỞ cổng TCP thực sự và bắt đầu lắng nghe kết nối

Luồng xử lý:
1. Tạo DB scope → tìm proxy theo port
2. Kiểm tra ownership: dbProxy.UserId != userId → throw
3. Nếu đã IsRunning VÀ có trong _activeListeners → return false (đã chạy)
4. Cleanup listener cũ nếu có (TryRemove → Cancel CTS → Stop listener)
5. ★ MỞ CỔNG TCP:
   var listener = new TcpListener(_localIp, port);  // L1250
   listener.Start();                                  // L1251 ← CỔNG MỞ TẠI ĐÂY
6. Tạo ProxyConfig từ DB record
7. Tạo CancellationTokenSource mới (để có thể huỷ sau này)
8. Lưu vào RAM: _activeListeners.TryAdd(port, (listener, config, cts))
9. Cập nhật DB: dbProxy.IsRunning = true → SaveChangesAsync()
10. ★ FIRE-AND-FORGET — khởi chạy vòng lặp lắng nghe trên thread riêng:
    _ = Task.Run(() => HandleProxyAsync(port, listener, config, cts.Token));
```

**Giải thích `_ = Task.Run(...)` (L1261):** Toán tử `_` (discard) bỏ qua Task trả về — đây là fire-and-forget pattern. `HandleProxyAsync` chạy vô tận trên ThreadPool cho đến khi CancellationToken bị cancel.

#### `StopProxyAsync(int port, int userId)` — L1271–L1301

```
Mục đích: ĐÓNG cổng TCP, giải phóng tài nguyên

Luồng xử lý:
1. Tạo DB scope → tìm proxy → kiểm tra ownership
2. ★ GỠ KHỎI RAM: _activeListeners.TryRemove(port, out proxyEntry)
   - Nếu không tìm thấy → return false
3. ★ DỪNG CỔNG TCP:
   proxyEntry.Cts.Cancel();      // ← Signal cho HandleProxyAsync thoát while loop
   proxyEntry.Listener.Stop();   // ← Giải phóng port TCP
4. Cập nhật trạng thái: config.IsRunning = false, dbProxy.IsRunning = false
5. SaveChangesAsync()

Cơ chế giải phóng port:
- Khi Cts.Cancel() chạy, CancellationToken bị đánh dấu cancelled
- HandleProxyAsync() kiểm tra while(!cancellationToken.IsCancellationRequested)
  → thoát vòng lặp
- listener.AcceptTcpClientAsync() ném ObjectDisposedException khi listener.Stop()
- Port TCP được OS giải phóng ngay lập tức
```

#### `RemoveProxyAsync()` (L1303–L1332) và `DeleteProxyAsync()` (L1334–L1359)

```
RemoveProxyAsync: Stop listener (nếu đang chạy) + XOÁ record khỏi DB
DeleteProxyAsync: Stop listener (nếu đang chạy) NHƯNG KHÔNG xoá DB (chỉ cleanup listener)
  → Controller sẽ tự xoá DB record sau khi gọi hàm này
```

### 2.1.3 Nhóm hàm Xử lý kết nối & Lọc (Rules Engine)

#### `HandleProxyAsync(port, listener, config, cancellationToken)` — L1459–L1473

```csharp
// PSEUDOCODE — Vòng lặp lắng nghe chính
private async Task HandleProxyAsync(int port, TcpListener listener, 
    ProxyConfig config, CancellationToken cancellationToken)
{
    while (!cancellationToken.IsCancellationRequested)  // Chạy mãi đến khi Stop
    {
        TcpClient client = await listener.AcceptTcpClientAsync(); // BLOCKING WAIT
        _ = Task.Run(() => HandleClientAsync(client, config, cancellationToken));
        // ^ Mỗi kết nối mới = 1 Task riêng trên ThreadPool
    }
}
```

**Tại sao dùng `Task.Run(() => HandleClientAsync(...))`?**
- Nếu KHÔNG dùng Task.Run, hàm `HandleClientAsync` sẽ block vòng while → không nhận kết nối mới cho đến khi client hiện tại xong.
- Với Task.Run, mỗi client được xử lý song song trên ThreadPool → 100 client kết nối cùng lúc = 100 Task chạy đồng thời.

#### `HandleClientAsync(client, config, cancellationToken)` — L1475–L1618

Đây là hàm xử lý **MỖI KẾT NỐI** từ đầu đến cuối. Luồng xử lý chi tiết:

```
BƯỚC 1 — Lấy thông tin client (L1480–L1482):
├── IPEndPoint clientEndPoint = client.Client.RemoteEndPoint
├── clientIP = "192.168.1.100"
└── clientPort = 54321

BƯỚC 2 — Kiểm tra Quota TRƯỚC KHI đọc data (L1484–L1494):
├── limitInBytes = config.BandwidthLimit * 1024 * 1024  (MB → Bytes)
├── currentUsage = _portUsage.GetOrAdd(config.Port, 0)
├── Nếu BandwidthLimit > 0 VÀ currentUsage >= limitInBytes:
│   ├── client.Close()
│   ├── Log: "Blocked (Quota Exceeded)"
│   └── return  ← CHẶN NGAY, KHÔNG ĐỌC DATA
└── (Nếu chưa vượt → tiếp tục)

BƯỚC 3 — Bọc stream với MeteredStream (L1497–L1521):
├── networkStream = client.GetStream()
├── clientStream = new MeteredStream(networkStream, callback)
│   └── callback(bytes) {
│       newTotal = _portUsage.AddOrUpdate(port, bytes, (k,v) => v+bytes)
│       if (newTotal >= limitInBytes) {
│           client.Close()  ← CẮT GIỮA CHỪNG!
│           client.Dispose()
│       }
│   }
└── (Từ đây dùng clientStream thay vì networkStream)

BƯỚC 4 — Đọc request đầu tiên (L1525–L1540):
├── buffer = new byte[4096]
├── bytesRead = await clientStream.ReadAsync(buffer, 0, 4096)
├── Nếu bytesRead == 0 → "Blocked (Empty Request)" → return
├── request = Encoding.ASCII.GetString(buffer, 0, bytesRead)
└── Nếu request rỗng → "Blocked (Empty Request)" → return

BƯỚC 5 — Trích xuất Domain & Method (L1542–L1543):
├── domain = ExtractDomain(request)   // "google.com"
└── method = ExtractMethod(request)   // "CONNECT" hoặc "GET"

BƯỚC 6 — KIỂM TRA METHOD (L1546–L1552):
├── Nếu AllowedMethods không rỗng
│   VÀ method KHÔNG phải "CONNECT" (CONNECT luôn được phép)
│   VÀ method KHÔNG nằm trong AllowedMethods
│   → Gửi "403 Forbidden — Method not allowed" → Log → return
└── (CONNECT được miễn trừ vì HTTPS bắt buộc dùng CONNECT)

BƯỚC 7 — KIỂM TRA DOMAIN (L1554–L1573):
├── Nếu UseWhitelistMode = true (Chế độ danh sách trắng):
│   └── Nếu AllowedDomains không rỗng VÀ domain KHÔNG match
│       → "403 Forbidden — Domain not in whitelist" → return
├── Nếu UseWhitelistMode = false (Chế độ danh sách đen):
│   └── Nếu domain MATCH trong BlockedDomains
│       → "403 Forbidden — Domain blocked" → return
└── (Domain match bao gồm subdomain: "mail.google.com".EndsWith(".google.com"))

BƯỚC 8 — KIỂM TRA KHUNG GIỜ (L1575–L1585):
├── now = DateTime.Now.TimeOfDay
├── Nếu StartTime VÀ EndTime đều != TimeSpan.Zero:
│   └── Nếu now < Start HOẶC now > End
│       → "403 Forbidden — Access outside allowed time" → return
└── (Nếu không cấu hình giờ → cho phép 24/7)

BƯỚC 9 — CHUYỂN TIẾP LƯU LƯỢNG (L1587–L1611):
├── Nếu IsForwardEnabled = true (Proxy chaining):
│   ├── CONNECT → HandleConnectForwardAsync()
│   └── HTTP → ForwardHttpRequestForwardAsync()
├── Nếu không (Proxy trực tiếp):
│   ├── method == "CONNECT" → HandleConnectRequestAsync()
│   └── method != "CONNECT" → ForwardHttpRequestAsync()
└── Log request thành công
```

### 2.1.4 Nhóm hàm Chuyển tiếp lưu lượng (Core Proxy Protocols)

#### `ForwardHttpRequestAsync(clientStream, request, domain, ct)` — L1811–L1887

```
Mục đích: Chuyển tiếp HTTP request (GET, POST, PUT, DELETE...)

Luồng xử lý chi tiết:
1. targetHost = domain, targetPort = 80
2. Parse request line: "GET http://example.com/path HTTP/1.1"
   → Tách thành: method="GET", url="/path", version="HTTP/1.1"
3. Xây dựng request MỚI (loại bỏ Proxy-* headers):
   "GET http://example.com/path HTTP/1.1\r\n"
   "Host: example.com\r\n"
   "[giữ các header khác, BỎ Proxy-Authorization, Proxy-Connection]\r\n"
   "\r\n"
4. ★ Phân giải DNS: addresses = await Dns.GetHostAddressesAsync(targetHost)
   → Nếu không resolve được → "502 Bad Gateway"
5. ★ Kết nối TCP đến máy chủ đích:
   targetClient.ConnectAsync(addresses[0], 80)
6. Gửi request đã chỉnh sửa qua targetStream
7. ★ Copy response ngược về client (vòng lặp):
   while (bytesRead = await targetStream.ReadAsync(buffer)) > 0:
       await clientStream.WriteAsync(buffer, 0, bytesRead)
   → Lưu ý: clientStream là MeteredStream → mỗi WriteAsync sẽ cộng dồn _portUsage
```

#### `HandleConnectRequestAsync(client, clientStream, domain, ct)` — L1762–L1790

```
Mục đích: Xử lý HTTPS qua giao thức CONNECT (Tunneling)

Tại sao HTTPS khác HTTP?
- HTTPS data được mã hoá TLS end-to-end (client ↔ server đích)
- Proxy KHÔNG THỂ đọc/sửa nội dung bên trong
- Proxy chỉ đóng vai trò "ống dẫn" (tunnel) truyền byte thô 2 chiều

Luồng xử lý:
1. ★ Gửi phản hồi cho client (L1766–L1770):
   "HTTP/1.1 200 Connection Established\r\n\r\n"
   → Browser nhận được → biết tunnel đã sẵn sàng → bắt đầu TLS handshake
   
2. ★ Kết nối đến server đích port 443 (L1772–L1774):
   targetClient.ConnectAsync(domain, 443)
   
3. ★ Tạo 2 pipeline song song (L1779–L1782):
   clientToServer = Task.Run(() => TransferDataAsync(clientStream, targetStream))
   serverToClient = Task.Run(() => TransferDataAsync(targetStream, clientStream))
   await Task.WhenAll(clientToServer, serverToClient)
   
   → 2 luồng dữ liệu chạy ĐỒNG THỜI:
   [Browser] ←→ [clientStream(MeteredStream)] ←→ [targetStream] ←→ [google.com:443]
   
   → Task.WhenAll: Đợi cho đến khi CẢ HAI chiều đều đóng (EOF hoặc lỗi)
```

**Pseudocode trực quan cho HTTPS tunnel:**
```
Browser                    CProxy                     Google.com:443
  │                          │                              │
  │── CONNECT google.com ──→│                              │
  │                          │── TCP Connect ──────────────→│
  │←── 200 Established ─────│                              │
  │                          │                              │
  │══ TLS ClientHello ══════►│══ copy bytes ══════════════►│
  │                          │                              │
  │◄══ TLS ServerHello ═════│◄══ copy bytes ══════════════│
  │                          │                              │
  │══ Encrypted HTTP ═══════►│══ raw bytes (ko đọc được) ═►│
  │◄══ Encrypted Response ══│◄══ raw bytes ═══════════════│
```

#### `HandleConnectForwardAsync(...)` — L1621–L1674 (Proxy Chaining)

```
Mục đích: Nối chuỗi qua proxy trung gian (Forward Proxy)
Ví dụ: Client → CProxy → Proxy B → google.com

Luồng xử lý:
1. Trả "200 Connection Established" cho client (giống HTTPS thường)
2. ★ Kết nối đến PROXY TRUNG GIAN (không phải server đích):
   forwardClient.ConnectAsync(forwardHost, forwardPort)
3. ★ Gửi CONNECT request đến proxy trung gian + Auth header:
   "CONNECT google.com:443 HTTP/1.1\r\n"
   "Host: google.com:443\r\n"
   "Proxy-Authorization: Basic base64(user:pass)\r\n"
   "\r\n"
4. Đọc response từ proxy trung gian, kiểm tra có chứa "200" không
5. Nếu OK → copy 2 chiều: client ↔ forwardProxy
```

#### `ForwardHttpRequestForwardAsync(...)` — L1677–L1716 (HTTP Chaining)

```
Mục đích: Chuyển tiếp HTTP (không phải HTTPS) qua proxy trung gian

Khác biệt với Forward CONNECT:
- Không cần gửi CONNECT trước
- Chèn header "Proxy-Authorization: Basic base64(user:pass)" vào request gốc
- Gửi toàn bộ request qua proxy trung gian
- Copy response ngược về client
```

### 2.1.5 Hàm trích xuất thông tin từ HTTP request

#### `ExtractDomain(string request)` — L1718–L1744

```csharp
// Thuật toán:
// 1. Tách request thành các dòng
// 2. Nếu dòng đầu bắt đầu bằng "CONNECT":
//    "CONNECT google.com:443 HTTP/1.1"
//    → Split(' ')[1] = "google.com:443" → Split(':')[0] = "google.com"
// 3. Nếu không phải CONNECT → tìm header "Host:":
//    "Host: example.com" → Substring(5).Trim() = "example.com"
```

#### `ExtractMethod(string request)` — L1746–L1759

```csharp
// Thuật toán đơn giản:
// Lấy dòng đầu tiên → Split(' ')[0] → ToUpper()
// "GET http://example.com HTTP/1.1" → "GET"
// "CONNECT google.com:443 HTTP/1.1" → "CONNECT"
```

### 2.1.6 Cơ chế đếm và cắt băng thông (`MeteredStream`) — L1934–L1974

```csharp
// L1934: MeteredStream KẾ THỪA từ Stream — đây là Decorator Pattern
public class MeteredStream : Stream
{
    private readonly Stream _baseStream;               // Stream gốc (NetworkStream)
    private readonly Action<int> _onBytesTransferred;  // Callback khi có data đi qua

    // L1945-L1950: Override ReadAsync — mỗi lần ĐỌC (client upload)
    public override async Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken ct)
    {
        int read = await _baseStream.ReadAsync(buffer, offset, count, ct);
        if (read > 0) _onBytesTransferred(read); // ← CỘNG DỒN bytes upload
        return read;
    }

    // L1952-L1956: Override WriteAsync — mỗi lần GHI (download về client)
    public override async Task WriteAsync(byte[] buffer, int offset, int count, CancellationToken ct)
    {
        await _baseStream.WriteAsync(buffer, offset, count, ct);
        _onBytesTransferred(count); // ← CỘNG DỒN bytes download
    }
}
```

**Cách callback cắt kết nối giữa chừng (Mid-stream cut-off):**
```csharp
// L1498-L1521 (bên trong HandleClientAsync):
var clientStream = new MeteredStream(networkStream, (bytes) =>
{
    // 1. Cộng dồn thread-safe:
    long newTotal = _portUsage.AddOrUpdate(config.Port, bytes, (k, v) => v + bytes);
    
    // 2. Tính giới hạn: 10 MB = 10 * 1024 * 1024 = 10485760 bytes
    long limitInBytes = (long)config.BandwidthLimit * 1024 * 1024;
    
    // 3. Kiểm tra NGAY LẬP TỨC sau mỗi lần Read/Write:
    if (config.BandwidthLimit > 0 && newTotal >= limitInBytes)
    {
        // ★ CẮT CỨNG — đóng socket ngay giữa chừng
        client.Close();
        client.Dispose();
        // → Các hàm ReadAsync/WriteAsync đang chạy song song sẽ ném IOException
        // → Vòng lặp TransferDataAsync bắt exception → thoát
    }
});
```

**Ví dụ thực tế:** User đặt giới hạn 10MB cho port 8080. Đang tải file 50MB:
```
Chunk 1: Read 4096 bytes → callback → newTotal = 4096 → OK
Chunk 2: Read 4096 bytes → callback → newTotal = 8192 → OK
... (tiếp tục 2559 chunks)
Chunk 2560: Read 4096 bytes → callback → newTotal = 10,489,856 → VỚI limitInBytes = 10,485,760
→ newTotal >= limitInBytes → client.Close() → MỌI THỨ DỪNG!
→ TransferDataAsync ném IOException → catch → thoát
```

### 2.1.7 Các hàm hỗ trợ khác

#### `GetConfig(int port)` — L1361–L1370
```
1. Nếu port đang chạy (có trong _activeListeners) → trả Config từ RAM (nhanh)
2. Nếu không → tạo scope → đọc DB → new ProxyConfig(proxy) → trả về
```

#### `GetServerInfo()` — L1388–L1439
```
Trả về Dictionary { "HostName": "PC-NAME", "IP": "192.168.1.100" }
Ưu tiên: DB NetworkInterfaceConfigs → fallback quét interface vật lý
```

#### `ValidateTokenAsync(string token, int port)` — L1441–L1450
```
Query: SELECT Proxy JOIN User WHERE Port = port AND User.Token = token
Return: true/false
```

#### `ResetUsage(int port)` — L1005–L1009
```
_portUsage.AddOrUpdate(port, 0, (k, v) => 0)
→ Reset bộ đếm băng thông về 0 cho port cụ thể
```

#### `Dispose()` — L1897–L1930
```
Duyệt tất cả _activeListeners:
  → Cancel CTS → Stop TcpListener → Clear dictionary
Pattern: IDisposable + Finalizer (~ProxyManager)
```

---

## 2.2 `Services/ProxyConfig.cs` — Bộ quy tắc cấu hình

> **File: `ProxyServer/ProxyServer/Services/ProxyConfig.cs` (L1–L81)**

### Constructor — Parse từ DB entity sang runtime config (L21–L42)

```csharp
public ProxyConfig(Proxy proxy)
{
    Port = proxy.Port;
    // JSON string "["google.com","facebook.com"]" → List<string>
    AllowedDomains = string.IsNullOrEmpty(proxy.AllowedDomains)
        ? new List<string>()
        : JsonSerializer.Deserialize<List<string>>(proxy.AllowedDomains);
    // Tương tự cho BlockedDomains, AllowedMethods
    
    BandwidthLimit = proxy.BandwidthLimit; // Đơn vị: MB
    
    // "08:00" → TimeSpan(8,0,0); null → TimeSpan.Zero
    AllowedTime = (
        string.IsNullOrEmpty(proxy.StartTime) ? TimeSpan.Zero : TimeSpan.Parse(proxy.StartTime),
        string.IsNullOrEmpty(proxy.EndTime) ? TimeSpan.Zero : TimeSpan.Parse(proxy.EndTime)
    );
    
    ForwardProxy = proxy.ForwardProxy;     // "host:port:user:pass"
    IsForwardEnabled = proxy.IsForwardEnabled;
}
```

### `IsDomainAllowed(string domain)` — L44–L48

```csharp
// Thuật toán so khớp domain có hỗ trợ subdomain:
return AllowedDomains.Any(allowed => 
    domain == allowed ||                        // Exact match: "google.com" == "google.com"
    domain.EndsWith("." + allowed)              // Subdomain: "mail.google.com".EndsWith(".google.com")
);

// Ví dụ: AllowedDomains = ["google.com"]
// "google.com" → TRUE (exact match)
// "mail.google.com" → TRUE (subdomain match: "mail.google.com".EndsWith(".google.com"))
// "fakegoogle.com" → FALSE ("fakegoogle.com".EndsWith(".google.com") = false)
```

### `IsDomainBlocked(string domain)` — L50–L54

Tương tự `IsDomainAllowed` nhưng kiểm tra `BlockedDomains`.

### `ParseForwardProxy()` — L56–L77

```csharp
// Tách chuỗi format "host:port:user:pass"
// Ví dụ: "proxy.example.com:3128:admin:secret123"
var parts = ForwardProxy.Split(':');
// parts[0] = "proxy.example.com" (host)
// parts[1] = "3128" (port)  
// parts[2] = "admin" (username, optional)
// parts[3] = "secret123" (password, optional)

return (host: "proxy.example.com", port: 3128, username: "admin", password: "secret123");
// Nếu chỉ có host:port → username và password = null
```

---

## 2.3 `Services/ProxyLogger.cs` — Cơ chế Log thời gian thực trong RAM

> **File: `ProxyServer/ProxyServer/Services/ProxyLogger.cs` (L1–L91)**

### Cấu trúc dữ liệu — L13–L14

```csharp
// KEY: Port number (int), VALUE: Queue các bản ghi Log
private readonly ConcurrentDictionary<int, ConcurrentQueue<Log>> _logsByPort;
private const int MaxLogsPerPort = 50; // Giới hạn cứng: tối đa 50 log/port
```

**Tại sao dùng `ConcurrentQueue` thay vì `List`?**
- Queue là FIFO → log mới vào cuối, log cũ bị đẩy ra đầu
- `ConcurrentQueue` thread-safe cho cả Enqueue và TryDequeue
- Không cần lock khi nhiều connection cùng ghi log vào 1 port

### `SaveAsync(...)` — L21–L53

```
Luồng xử lý:
1. Nếu port <= 0 → return (bảo vệ invalid port)
2. GetOrAdd: Nếu chưa có queue cho port → tạo mới
3. Tạo Log object:
   - Id = queue.Count + 1
   - ProxyId = port (dùng port làm key, KHÔNG phải DB Id)
   - Timestamp = DateTime.Now.ToString("o") (ISO 8601)
   - ClientIP, ClientPort, Domain, Method, Request, Status
4. Enqueue vào queue
5. ★ CHỐNG TRÀN RAM:
   while (queue.Count > 50)   // MaxLogsPerPort = 50
       queue.TryDequeue(out _); // Xoá log cũ nhất (FIFO)
```

### `LoadAsync(int port, ...)` — L55–L66

```
Trả về: List<Log> sắp xếp theo Timestamp giảm dần (mới nhất trước)
Cách hoạt động: Copy toàn bộ queue ra List → OrderByDescending → return
(Copy để tránh modify queue trong khi đọc)
```

### `ClearAsync(int port, ...)` — L67–L89

```
Dùng lock(logs) để đảm bảo thread-safe khi gọi Clear() trên ConcurrentQueue
(ConcurrentQueue.Clear() bản thân đã thread-safe nhưng lock thêm cho an toàn)
```

---

## 2.4 `Data/ProxyDbContext.cs` — Cơ sở dữ liệu SQLite

> **File: `ProxyServer/ProxyServer/Data/ProxyDbContext.cs` (L1–L93)**

### Bảng `Users` (class User — L40–L53)

| Trường | Kiểu | Ý nghĩa |
|--------|------|---------|
| `Id` | int [Key] | Khoá chính tự tăng |
| `Username` | string [Required, Unique] | Tên đăng nhập |
| `PasswordHash` | string [Required] | Hash BCrypt của mật khẩu |
| `Token` | string? | GUID token phiên đăng nhập (tạo mới mỗi lần login) |
| `Role` | int | 0 = User thường, 1 = Admin |
| `IsAdmin` | bool (computed) | `=> Role == 1` — property tính toán, không lưu DB |

### Bảng `Proxies` (class Proxy — L55–L73)

| Trường | Kiểu | Ý nghĩa |
|--------|------|---------|
| `Id` | int [Key] | Khoá chính tự tăng |
| `UserId` | int | **Khoá ngoại** → Users.Id (chủ sở hữu) |
| `Port` | int [Required, Unique] | Cổng TCP duy nhất |
| `AllowedDomains` | string? | JSON: `["google.com","github.com"]` |
| `BlockedDomains` | string? | JSON: `["facebook.com"]` |
| `UseWhitelistMode` | bool | true = chỉ cho phép whitelist, false = dùng blacklist |
| `AllowedMethods` | string? | JSON: `["GET","POST"]` |
| `BandwidthLimit` | int | Giới hạn băng thông (đơn vị MB), 0 = không giới hạn |
| `StartTime` | string? | Giờ bắt đầu cho phép (format "HH:mm") |
| `EndTime` | string? | Giờ kết thúc cho phép |
| `IsRunning` | bool | Trạng thái: đang mở port TCP hay không |
| `ForwardProxy` | string? | Chuỗi "host:port:user:pass" |
| `IsForwardEnabled` | bool | Bật/tắt proxy chaining |
| `User` | User? | Navigation property (EF Core) |

### Bảng `Logs` (class Log — L75–L90)

| Trường | Kiểu | Ý nghĩa |
|--------|------|---------|
| `Id` | int [Key] | Khoá chính |
| `ProxyId` | int | **Khoá ngoại** → Proxies.Id |
| `Timestamp` | string? | ISO 8601 datetime |
| `ClientIP` | string? | IP máy client kết nối |
| `ClientPort` | int | Port nguồn của client |
| `Domain` | string? | Domain đích (vd: "google.com") |
| `Method` | string? | HTTP method (GET, POST, CONNECT...) |
| `Request` | string? | Nội dung request gốc (raw text) |
| `Bytes` | long | Tổng bytes truyền |
| `ResponseTime` | long | Thời gian phản hồi (ms) |
| `Status` | string? | "Allowed", "Blocked (Whitelist)", "Forwarded to X:Y"... |

### Bảng `NetworkInterfaceConfigs` (class NetworkInterfaceConfig — L7–L13)

| Trường | Kiểu | Ý nghĩa |
|--------|------|---------|
| `Id` | int [Key] | Khoá chính |
| `SelectedIp` | string | IP đã chọn bind (vd: "192.168.1.100") |
| `InterfaceName` | string | Tên card mạng (vd: "Ethernet") |

### Indexes (OnModelCreating — L25–L37)

```csharp
modelBuilder.Entity<User>().HasIndex(u => u.Username).IsUnique();     // Username duy nhất
modelBuilder.Entity<Proxy>().HasIndex(p => p.Port).IsUnique();         // Port duy nhất
modelBuilder.Entity<NetworkInterfaceConfig>().HasIndex(n => n.Id).IsUnique();
```

---

## 2.5 `Controllers/ProxyController.cs` — Cổng giao tiếp REST API

> **File: `ProxyServer/ProxyServer/Controllers/ProxyController.cs` (L1–L724)**  
> **Route prefix: `/api`**

### Danh sách 13 API Endpoints

| # | HTTP | Route | Auth | Hàm | Mô tả |
|---|------|-------|------|-----|-------|
| 1 | GET | `/api/user/register` | ❌ | `Register()` L29 | Đăng ký: hash BCrypt, tạo GUID token |
| 2 | GET | `/api/user/login` | ❌ | `Login()` L51 | Đăng nhập: verify BCrypt, tạo token mới |
| 3 | GET | `/api/user/validate` | ✅ Token | `ValidateUser()` L690 | Kiểm tra token hợp lệ, trả `{ isAdmin }` |
| 4 | GET | `/api/proxy/create` | ✅ Token | `CreateProxy()` L66 | Tạo proxy mới: validate port → `_manager.CreateProxyAsync()` |
| 5 | GET | `/api/proxy/manage` | ✅ Token+Owner | `ManageProxy()` L95 | Switch action: start/stop/info/delete |
| 6 | POST | `/api/proxy/config` | ✅ Token+Owner/Admin | `ConfigureProxy()` L252 | Cập nhật cấu hình: bandwidth, domain, time, forward |
| 7 | GET | `/api/server/info` | ✅ Token | `GetServerInfo()` L375 | Hostname, IP, danh sách proxy |
| 8 | GET | `/api/logs` | ✅ Token | `GetLogs()` L400 | Lấy log từ `_logger.LoadAsync()` (RAM) |
| 9 | DELETE | `/api/logs` | ✅ Token | `ClearLogs()` L419 | Xoá log: `_logger.ClearAsync()` |
| 10 | GET | `/api/network/interfaces` | ✅ Token | `GetNetworkInterfaces()` L439 | Liệt kê card mạng khả dụng |
| 11 | POST | `/api/network/select` | ✅ Token | `SelectNetworkInterface()` L460 | Đổi IP bind → restart tất cả listener |
| 12 | GET | `/api/admin/proxy/manage` | ✅ Admin | `AdminManageProxy()` L485 | CRUD proxy bất kỳ (không check ownership) |
| 13 | GET | `/api/admin/users` | ✅ Admin | `GetUsers()` L664 | Liệt kê tất cả user |

### Luồng xử lý chi tiết của `ConfigureProxy()` (POST `/api/proxy/config`) — L252–L373

Đây là endpoint phức tạp nhất, thực hiện **hot-reload cấu hình**:

```
1. Validate token → lấy user
2. Tìm proxy theo Port trong request body
3. Kiểm tra quyền: Admin HOẶC chủ sở hữu
4. Cập nhật DB record:
   - Bandwidth: chỉ cập nhật nếu >= 0
   - StartTime/EndTime: parse TimeSpan, cho phép xoá (gửi rỗng)
   - ForwardProxy: gửi rỗng = tắt forward
   - AllowedDomains: lowercase, trim, distinct → JSON serialize
   - BlockedDomains: tương tự
   - AllowedMethods: uppercase, trim, distinct → JSON serialize
5. ★ SaveChangesAsync() → Lưu xuống SQLite

6. ★ HOT-RELOAD CONFIG VÀO RAM (L350–L363):
   var config = _manager.GetConfig(request.Port);
   if (config != null)  // Config chỉ tồn tại nếu proxy đang running
   {
       config.UseWhitelistMode = proxy.UseWhitelistMode;
       config.BandwidthLimit = proxy.BandwidthLimit;
       config.AllowedTime = (...);
       config.AllowedDomains = JsonSerializer.Deserialize<List<string>>(...);
       // ... cập nhật trực tiếp object trong RAM
   }
   // → Vì ProxyConfig là reference type, HandleClientAsync sẽ đọc được
   //   giá trị mới NGAY LẬP TỨC mà KHÔNG cần restart proxy!
```

### Cơ chế kiểm tra quyền

```
User Endpoints (/api/proxy/manage):
  → Kiểm tra Token → Tìm User → Kiểm tra proxy.UserId == user.Id

Admin Endpoints (/api/admin/proxy/manage):
  → Kiểm tra Token → Tìm User → user.Role != 1 → 401 "Admin access required"
  → Admin có thể thao tác proxy CỦA BẤT KỲ USER NÀO

Config Endpoint (/api/proxy/config):
  → Kiểm tra: !user.IsAdmin && proxy.UserId != user.Id → 401
  → Cả Admin VÀ Owner đều có quyền config
```

---

# PHẦN 3: GIẢI PHẪU CHI TIẾT FRONTEND (VUE 3 + CAPACITOR)

## 3.1 `src/utils/api.js` — Cầu nối HTTP

> **File: `ProxyApp/src/utils/api.js` (L1–L123)**

### Axios Instance (L4–L14)

```javascript
const API_BASE_URL = import.meta.env.VITE_API_BASE_URL || 'http://localhost:5243/api';

export const apiClient = axios.create({
  baseURL: API_BASE_URL,
  timeout: 10000, // Timeout 10s theo chuẩn resilience
  headers: {
    'ngrok-skip-browser-warning': 'true',  // ← Bypass trang cảnh báo ngrok
    'Content-Type': 'application/json',
    'Accept': '*/*',
  },
});
```

### Request Interceptor — Đọc Preferences & Gắn Token (L16–L42)

```javascript
apiClient.interceptors.request.use(async (config) => {
  const { value: token } = await Preferences.get({ key: 'auth_token' });
  if (token) {
    config.headers['Authorization'] = `Bearer ${token}`; // ← Chuẩn Bearer cho REST API
    config.params = { ...config.params, token: token };  // ← Giữ param token tương thích ngược
  }
  config.headers['ngrok-skip-browser-warning'] = 'true'; // ← Gắn lại mỗi request
  return config;
});
```

**Tại sao kết hợp `Preferences` + `Bearer` + retry backoff?**
- `@capacitor/preferences` bền vững hơn `localStorage` trên WebView Android khi app bị thu hồi bộ nhớ
- Response interceptor tự động retry tối đa 2 lần (exponential backoff 1s → 2s) **chỉ với request `GET`** đọc dữ liệu tĩnh bị lỗi mạng/timeout/5xx (tuyệt đối không retry `POST/PUT/DELETE` hay `/probe`, `/ping`, `/health`)

### `apiRequest()` — Wrapper function (L94–L111)

```javascript
export const apiRequest = async (url, method = 'GET', params = {}, data = {}) => {
  const response = await apiClient({ method, url, params, data });
  return response.data;  // Trả về trực tiếp response body
};
```

## 3.2 `src/router/index.js` — Điều hướng & Bảo vệ Route

> **File: `ProxyApp/src/router/index.js` (L1–L102)**

### Route Map

```javascript
'/'          → redirect '/login'
'/login'     → UserLogin.vue (lazy load)
'/register'  → UserRegister.vue (lazy load)
'/dashboard' → AppDashboard.vue (meta: requiresAuth)
'/proxy-pool-manager' → PoolProxyManager.vue (meta: requiresAuth)
'/admin'     → AdminConfig.vue (meta: requiresAuth + requiresAdmin)
'/:pathMatch(.*)*' → redirect '/dashboard' (Catch-all 404)
```

### Navigation Guard — `router.beforeEach()` (L64–L100)

```
KIỂM TRA 1: Route yêu cầu auth + chưa có token → redirect /login
KIỂM TRA 2: Đã có token + vào /login hoặc /register → redirect /dashboard
KIỂM TRA 3: Route requiresAdmin:
  → Gọi API: GET /api/user/validate
  → Nếu response.isAdmin = true → cho phép
  → Nếu không phải admin → redirect /dashboard
  → Nếu API lỗi → xoá localStorage → redirect /login
```

## 3.3 Các Views & Components cốt lõi

### 3.3.1 `views/UserLogin.vue` (L1–L209)

**State:**
```javascript
const username = ref('');
const password = ref('');
const loading = ref(false);
```

**Luồng `handleLogin()` (L143–L190):**
```
1. Validate: username không rỗng, password không rỗng
2. Gọi API: GET /api/user/login?username=X&password=Y
3. Nhận response: { token: "guid-xxx", id: 5 }
4. Lưu localStorage:
   - token = "guid-xxx"
   - userId = 5
   - username = "admin"
5. Toast "Success" → setTimeout 1s → router.push('/dashboard')
```

### 3.3.2 `views/UserRegister.vue` (L1–L232)

Tương tự Login nhưng thêm:
- Trường `confirmPassword` + validate match
- Validate password length >= 6
- Gọi `GET /api/user/register?username=X&password=Y`
- Auto-login sau khi đăng ký thành công (lưu token + redirect dashboard)

### 3.3.3 `views/AppDashboard.vue` (L1–L355) & `components/ServerInfo.vue` (L1–L1052)

**AppDashboard** là shell chính chứa:
- Header: logo, nút Interface, nút Admin (nếu isAdmin), nút Profile
- Dialog chọn Network Interface
- `<ServerInfo />` component (chiếm toàn bộ main area)

**ServerInfo — Cơ chế biểu đồ thời gian thực (L858–L958):**

```javascript
// L951-L954: Khi component mount
onMounted(() => {
  fetchInfo();                                           // Lấy server info lần đầu
  chartUpdateInterval = setInterval(updateChartsFromRealLogs, 3000); // Cập nhật mỗi 3 giây
});

// L859-L919: Hàm cập nhật biểu đồ
const updateChartsFromRealLogs = async () => {
  // 1. Lọc proxy đang chạy
  const activeProxies = proxies.value.filter(p => p.IsRunning);
  
  // 2. Với MỖI proxy, gọi API GET /api/logs?port=XXXX
  await Promise.all(activeProxies.map(async (proxy) => {
    const logsData = await apiRequest('/logs', 'GET', { port: proxy.Port });
    
    // 3. Lọc log trong 4 giây gần nhất (time window)
    const timeWindow = new Date(now.getTime() - 4000);
    const recentLogs = logsData.filter(log => new Date(log.timestamp) >= timeWindow);
    
    // 4. Tạo data point: { value: số_request, domain, clientIP, timestamp }
    const dataPoint = { value: recentLogs.length, ... };
    
    // 5. Push vào mảng activityHistory (giữ tối đa 15 điểm)
    proxy.activityHistory.push(dataPoint);
    if (proxy.activityHistory.length > 15) proxy.activityHistory.shift();
  }));
  
  // 6. Tổng hợp cho biểu đồ system (giữ tối đa 60 điểm ~ 3 phút)
  systemActivityData.value.push(systemPoint);
  if (systemActivityData.value.length > 60) systemActivityData.value.shift();
};
```

### 3.3.4 `components/ActivitySparkline.vue` (L1–L130)

**Mục đích:** Vẽ biểu đồ sparkline SVG tương tác (hover hiện tooltip).

**Props:** `data: Array` (mảng data points), `color: String` (màu line)

**Thuật toán vẽ đường cong Bézier (L85–L97):**
```javascript
const linePath = computed(() => {
  let d = `M ${pts[0].x},${pts[0].y}`;  // Move to điểm đầu
  for (let i = 0; i < pts.length - 1; i++) {
    const midX = (pts[i].x + pts[i+1].x) / 2;
    // Cubic Bézier: control points ở giữa → đường cong mượt
    d += ` C ${midX},${pts[i].y} ${midX},${pts[i+1].y} ${pts[i+1].x},${pts[i+1].y}`;
  }
  return d;
});
```

### 3.3.5 `components/CreateProxy.vue` (L1–L218)

**State:** `portInput` (chuỗi nhập), `ports` (mảng port đã chọn), `usedPorts` (port đã dùng)

**Luồng tạo proxy hàng loạt (L164–L208):**
```
1. Parse input: "4562,4563,4564" → [4562, 4563, 4564]
2. Validate: 1-65535, không trùng usedPorts
3. Gợi ý port available: bắt đầu từ 1024, tìm 5 port chưa dùng
4. Gọi API TUẦN TỰ cho từng port:
   for (const port of ports) {
     await apiRequest('/proxy/create', 'GET', { port });
   }
5. Emit 'proxy-created' → parent refresh list
```

### 3.3.6 `components/ProxyConfig.vue` (L1–L592)

**Mục đích:** Bảng quản lý proxy + Terminal log + Config dialog

**Hàm chính:**

| Hàm | Dòng | Mô tả |
|-----|------|-------|
| `toggleProxyStatus()` | L381 | Gọi `GET /api/proxy/manage?action=start|stop&port=X` |
| `selectProxyForLogs()` | L396 | Chọn proxy → mở terminal → `setInterval(fetchLogs, 2000)` |
| `fetchLogs()` | L429 | Gọi `GET /api/logs?port=X` → parse thành mảng hiển thị |
| `clearLogs()` | L444 | Gọi `DELETE /api/logs?port=X` |
| `openConfigDialog()` | L491 | Gọi `GET /api/proxy/manage?action=info&port=X` → điền form |
| `saveProxyConfig()` | L514 | Gọi `POST /api/proxy/config` với payload đầy đủ |
| `confirmDelete()` | L464 | Gọi `GET /api/proxy/manage?action=delete&port=X` |

**Hot-reload config (L514–L537):**
```javascript
const payload = {
  Token: configForm.value.token,
  Port: configForm.value.port,
  Bandwidth: parseInt(configForm.value.bandwidth) || 0,
  StartTime: configForm.value.startTime.trim() || "",
  EndTime: configForm.value.endTime.trim() || "",
  ForwardProxy: configForm.value.forwardProxy.trim() || "",
  AllowedDomains: configForm.value.allowedDomains.split('\n').filter(d => d),
  BlockedDomains: configForm.value.blockedDomains.split('\n').filter(d => d),
  AllowedMethods: configForm.value.allowedMethods.split('\n').filter(m => m),
};
await apiRequest('/proxy/config', 'POST', {}, payload);
```

### 3.3.7 `components/AISecurityHelp.vue` (L1–L398)

**Luồng `fetchAIInsights()` (L259–L328):**
```
1. Gọi API: GET /api/logs?port=X → lấy tất cả log
2. Xây dựng prompt yêu cầu Gemini trả về JSON:
   {
     threatIndicators: [{ title, domain, level: "red|yellow|green", confidence, ... }],
     summary: { highRisk: {...}, mediumRisk: {...}, lowRisk: {...} },
     overallThreatLevel: "red|yellow|green"
   }
3. Gọi TRỰC TIẾP Gemini API (không qua backend):
   POST https://generativelanguage.googleapis.com/v1beta/models/gemini-3.5-flash-lite:generateContent
   Body: { contents: [{ parts: [{ text: prompt }] }], generationConfig: { response_mime_type: "application/json" } }
4. Parse JSON response → hiển thị threat indicators + progress bar + summary cards
5. Nút "Block Domain Immediately" → gọi API cập nhật BlockedDomains
```

**Hàm `blockDomain(domain)` (L330–L362):**
```
1. GET /api/proxy/manage?action=info&port=X → lấy config hiện tại
2. Merge domain mới vào BlockedDomains (loại trùng)
3. POST /api/proxy/config → cập nhật config → hot-reload
```

### 3.3.8 `views/PoolProxyManager.vue` (L1–L292)

**Layout:** Sidebar (nút Back, nút Create) + Main area (`<ProxyConfig />`)

**Luồng chính:**
```
onMounted → fetchProxies():
  GET /api/proxy/manage?action=info → lấy danh sách proxy của user
  Map kết quả: { Port, IpPort, IsRunning, BandwidthLimit, ... }
  
openCreateDialog() → mở CreateProxy component trong Dialog
handleProxyCreated() → đóng dialog → fetchProxies() → toast
```

### 3.3.9 `views/AdminConfig.vue` (L1–L840, ~35KB)

**Chức năng chính:**
- Hiển thị tất cả proxy của MỌI USER (gọi `/api/admin/proxy/manage?action=info`)
- Hiển thị danh sách users (gọi `/api/admin/users`)
- Bulk operations: Start/Stop/Config/Delete nhiều proxy cùng lúc
- Tạo proxy cho user bất kỳ (gọi `/api/admin/proxy/manage?action=create&userId=X`)

---

# PHẦN 4: 4 LUỒNG CHẠY THỰC TẾ TỪ ĐẦU ĐẾN CUỐI

## 4.1 Kịch bản 1: Tạo Proxy và Start

```mermaid
sequenceDiagram
    participant U as 👤 User (Browser)
    participant Vue as 🌐 PoolProxyManager.vue
    participant CP as 📦 CreateProxy.vue
    participant API as 🔌 api.js
    participant C as ⚙️ ProxyController.cs
    participant M as 💎 ProxyManager.cs
    participant DB as 🗄️ SQLite DB

    U->>Vue: Bấm "Create Proxies"
    Vue->>Vue: createDialog = true (mở Dialog)
    
    U->>CP: Nhập port "8080" → bấm "+"
    CP->>CP: validateAndParsePorts("8080") → [8080]
    CP->>CP: ports = [8080]
    
    U->>CP: Bấm "Create Proxies"
    CP->>API: apiRequest('/proxy/create', 'GET', { port: 8080 })
    API->>C: GET /api/proxy/create?token=abc&port=8080
    C->>C: Validate token → tìm User
    C->>M: CreateProxyAsync(8080, userId=5)
    M->>DB: SELECT FROM Proxies WHERE Port = 8080
    DB-->>M: null (chưa tồn tại)
    M->>DB: INSERT INTO Proxies (Port=8080, UserId=5, IsRunning=false, ...)
    DB-->>M: OK
    M-->>C: return true
    C-->>API: { message: "Created", ipPort: "192.168.1.100:8080" }
    API-->>CP: OK
    CP->>Vue: emit('proxy-created')
    Vue->>Vue: fetchProxies() → refresh list

    Note over U,DB: === Bấm nút START ===

    U->>Vue: Bấm nút ⚡ (Power) trên proxy 8080
    Vue->>API: apiRequest('/proxy/manage', 'GET', { action:'start', port:8080 })
    API->>C: GET /api/proxy/manage?token=abc&action=start&port=8080
    C->>M: StartProxyAsync(8080, userId=5)
    M->>DB: SELECT FROM Proxies WHERE Port = 8080
    M->>M: new TcpListener(192.168.1.100, 8080)
    M->>M: listener.Start() ← ★ CỔNG TCP MỞ TẠI ĐÂY
    M->>M: new ProxyConfig(dbProxy)
    M->>M: new CancellationTokenSource()
    M->>M: _activeListeners[8080] = (listener, config, cts)
    M->>DB: UPDATE Proxies SET IsRunning=true WHERE Port=8080
    M->>M: Task.Run(() => HandleProxyAsync(8080, ...)) ← Fire-and-forget
    M-->>C: return true
    C-->>API: { message: "Started", ipPort: "192.168.1.100:8080" }
    API-->>Vue: OK → toast "Proxy started"
```

## 4.2 Kịch bản 2: Chỉnh sửa cấu hình nóng (Hot-Reload)

```mermaid
sequenceDiagram
    participant U as 👤 User
    participant PC as ⚙️ ProxyConfig.vue
    participant API as 🔌 api.js
    participant C as ⚙️ ProxyController
    participant M as 💎 ProxyManager
    participant DB as 🗄️ SQLite
    participant RAM as 📌 ProxyConfig (RAM)

    U->>PC: Bấm ⚙️ (Settings) trên port 8080
    PC->>API: GET /api/proxy/manage?action=info&port=8080
    API->>C: Query thông tin
    C-->>PC: { BandwidthLimit: 0, BlockedDomains: [], ... }
    PC->>PC: Điền form: bandwidth=10, blockedDomains="facebook.com"
    
    U->>PC: Bấm "Save"
    PC->>API: POST /api/proxy/config
    Note over PC,API: Body: { Port:8080, Bandwidth:10, BlockedDomains:["facebook.com"] }
    
    API->>C: ConfigureProxy(request)
    C->>DB: UPDATE Proxies SET BandwidthLimit=10, BlockedDomains='["facebook.com"]'
    C->>M: GetConfig(8080) ← Lấy reference tới ProxyConfig trong RAM
    M-->>C: config (reference)
    
    C->>RAM: config.BandwidthLimit = 10
    C->>RAM: config.BlockedDomains = ["facebook.com"]
    Note over RAM: ★ CẬP NHẬT TRỰC TIẾP object trong RAM<br/>HandleClientAsync đọc config này mỗi request<br/>→ NGAY LẬP TỨC có hiệu lực!
    
    C-->>API: { message: "Configured" }
    API-->>PC: OK → toast "Configuration saved"
    
    Note over RAM: Từ bây giờ, mọi request đến port 8080:<br/>- config.BandwidthLimit = 10 (MB)<br/>- config.IsDomainBlocked("facebook.com") = true
```

## 4.3 Kịch bản 3: Trình duyệt truy cập `https://google.com` qua proxy

```mermaid
sequenceDiagram
    participant B as 🌍 Browser<br/>(Proxy: 192.168.1.100:8080)
    participant L as 🎯 TcpListener<br/>(Port 8080)
    participant H as 🔄 HandleClientAsync
    participant MS as 📊 MeteredStream
    participant G as 🔒 google.com:443
    participant LOG as 📝 ProxyLogger

    B->>L: TCP Connect → 192.168.1.100:8080
    L->>L: AcceptTcpClientAsync() → TcpClient
    L->>H: Task.Run(() => HandleClientAsync(client, config, ct))
    
    Note over H: ═══ BƯỚC 1: Kiểm tra Quota ═══
    H->>H: currentUsage = _portUsage[8080] = 5242880 (5MB)
    H->>H: limitInBytes = 10 * 1024 * 1024 = 10485760 (10MB)
    H->>H: 5242880 < 10485760 → OK, tiếp tục
    
    Note over H: ═══ BƯỚC 2: Bọc MeteredStream ═══
    H->>MS: new MeteredStream(networkStream, callback)
    
    Note over H: ═══ BƯỚC 3: Đọc request ═══
    B->>H: "CONNECT google.com:443 HTTP/1.1\r\nHost: google.com:443\r\n\r\n"
    H->>H: Read 4096 bytes → decode ASCII
    H->>H: ExtractDomain() → "google.com"
    H->>H: ExtractMethod() → "CONNECT"
    
    Note over H: ═══ BƯỚC 4: Rules Engine ═══
    H->>H: Method check: CONNECT luôn được phép ✅
    H->>H: Domain check: IsDomainBlocked("google.com") → false ✅
    H->>H: Time check: 14:30 in [00:00, 00:00] → cho phép (chưa cấu hình) ✅
    H->>H: Forward check: IsForwardEnabled = false → Direct mode
    
    Note over H: ═══ BƯỚC 5: HTTPS Tunnel ═══
    H->>H: HandleConnectRequestAsync(client, clientStream, "google.com", ct)
    H->>B: "HTTP/1.1 200 Connection Established\r\n\r\n"
    
    H->>G: TCP Connect → google.com:443
    G-->>H: Connected
    
    Note over B,G: ═══ BƯỚC 6: Bidirectional Tunnel ═══
    par Client → Google (Task 1)
        B->>MS: TLS ClientHello (encrypted bytes)
        MS->>MS: callback(bytesRead) → _portUsage[8080] += 517
        MS->>G: Forward bytes
        B->>MS: HTTP Request (encrypted)
        MS->>MS: callback(bytesRead) → _portUsage[8080] += 1024
        MS->>G: Forward bytes
    and Google → Client (Task 2)
        G->>H: TLS ServerHello (encrypted bytes)
        H->>MS: WriteAsync(bytes)
        MS->>MS: callback(bytesWritten) → _portUsage[8080] += 4096
        MS->>B: Forward to browser
        G->>H: HTTP Response (encrypted, ~200KB)
        H->>MS: WriteAsync(bytes) × nhiều chunks
        MS->>MS: callback() mỗi chunk → cộng dồn
        MS->>B: Forward to browser
    end
    
    Note over MS: Nếu _portUsage[8080] >= 10485760:<br/>client.Close() → cắt kết nối!
    
    H->>LOG: SaveAsync(8080, clientIP, clientPort, "google.com", "CONNECT", ..., "Allowed")
    LOG->>LOG: Enqueue log → while count > 50 → TryDequeue
```

## 4.4 Kịch bản 4: AI Security Analysis

```mermaid
sequenceDiagram
    participant U as 👤 User
    participant PC as ⚙️ ProxyConfig.vue
    participant AI as 🤖 AISecurityHelp.vue
    participant API as 🔌 api.js
    participant C as ⚙️ ProxyController
    participant LOG as 📝 ProxyLogger
    participant G as 🧠 Google Gemini API

    U->>PC: Chọn proxy port 8080 → bấm "AI ANALYZE"
    PC->>PC: aiDialog = true → mở AISecurityHelp
    
    AI->>AI: watch(dialog) → fetchAIInsights()
    
    Note over AI: ═══ BƯỚC 1: Lấy Log ═══
    AI->>API: GET /api/logs?port=8080
    API->>C: GetLogs(token, 8080)
    C->>LOG: LoadAsync(8080)
    LOG-->>C: List<Log> (tối đa 50 bản ghi)
    C-->>API: [{timestamp, clientIP, domain, method, status}, ...]
    API-->>AI: logs (array)
    
    Note over AI: ═══ BƯỚC 2: Xây prompt ═══
    AI->>AI: prompt = "Analyze these network logs...\n" + JSON.stringify(logs)
    
    Note over AI: ═══ BƯỚC 3: Gọi Gemini (TRỰC TIẾP từ frontend) ═══
    AI->>G: POST /v1beta/models/gemini-3.5-flash-lite:generateContent
    Note over AI,G: Body: { contents: [{ parts: [{ text: prompt }] }],<br/>generationConfig: { response_mime_type: "application/json" } }
    
    G-->>AI: { candidates: [{ content: { parts: [{ text: "{...JSON...}" }] } }] }
    
    Note over AI: ═══ BƯỚC 4: Parse & Hiển thị ═══
    AI->>AI: aiResult = JSON.parse(rawText)
    AI->>AI: Render: Threat Level bar, Accordion chi tiết, Summary cards
    
    Note over AI: ═══ BƯỚC 5 (Optional): Block Domain ═══
    U->>AI: Bấm "Block Domain Immediately" cho "malware.example.com"
    AI->>API: GET /api/proxy/manage?action=info&port=8080
    API-->>AI: currentConfig
    AI->>AI: Merge "malware.example.com" vào BlockedDomains
    AI->>API: POST /api/proxy/config { BlockedDomains: [...existing, "malware.example.com"] }
    API->>C: ConfigureProxy → update DB + hot-reload RAM
    C-->>API: OK
    API-->>AI: Toast "Domain blocked successfully"
```

---

# PHẦN 5: BỘ CÂU HỎI & TRẢ LỜI VẤN ĐÁP BẢO VỆ ĐỒ ÁN

## Câu 1: "Em tự viết Proxy Engine bằng socket thuần hay dùng thư viện có sẵn?"

> **Trả lời:** Em **tự viết hoàn toàn** bằng `TcpListener` và `TcpClient` thuần của .NET, **không dùng bất kỳ thư viện proxy nào** (như YARP, Titanium Web Proxy).
>
> Cụ thể trong file `ProxyManager.cs`:
> - **L1250**: `new TcpListener(_localIp, port)` — mở cổng TCP thủ công
> - **L1465**: `listener.AcceptTcpClientAsync()` — lắng nghe kết nối đến
> - **L1525-L1534**: Đọc raw bytes từ socket, decode thành chuỗi HTTP
> - **L1718-L1758**: `ExtractDomain()` và `ExtractMethod()` — tự parse HTTP request bằng string manipulation
> - **L1811-L1887**: `ForwardHttpRequestAsync()` — tự mở TCP connection đến server đích, gửi request, copy response
> - **L1762-L1790**: `HandleConnectRequestAsync()` — tự implement giao thức CONNECT tunnel cho HTTPS
>
> Toàn bộ quá trình DNS resolve, TCP connect, HTTP header manipulation, bidirectional data transfer đều viết tay.

## Câu 2: "Làm sao hệ thống phân biệt được HTTP và HTTPS?"

> **Trả lời:** Hệ thống phân biệt dựa vào **HTTP method** trong dòng đầu tiên của request.
>
> - **HTTPS**: Trình duyệt gửi `CONNECT google.com:443 HTTP/1.1`. Hàm `ExtractMethod()` (L1746) trả về `"CONNECT"`. Code tại L1601 kiểm tra `if (method == "CONNECT")` → gọi `HandleConnectRequestAsync()` (L1762).
> - **HTTP**: Trình duyệt gửi `GET http://example.com/ HTTP/1.1`. Method không phải CONNECT → gọi `ForwardHttpRequestAsync()` (L1811).
>
> Sự khác biệt xử lý:
> - HTTP: Proxy **đọc được nội dung**, tự kết nối đến server đích port 80, forward request, copy response.
> - HTTPS: Proxy **KHÔNG đọc được nội dung** (đã mã hoá TLS). Proxy chỉ trả `"200 Connection Established"` rồi tạo tunnel copy byte thô 2 chiều bằng `TransferDataAsync()` (L1793). Dữ liệu TLS chạy xuyên qua mà proxy không giải mã.

## Câu 3: "Làm sao đếm và ngắt được băng thông ngay khi người dùng đang tải file lớn?"

> **Trả lời:** Em dùng **Decorator Pattern** với class `MeteredStream` (L1934–L1974) để bọc `NetworkStream` gốc.
>
> **Cơ chế hoạt động:**
> 1. Mỗi khi có data đi qua (ReadAsync hoặc WriteAsync), `MeteredStream` gọi callback `_onBytesTransferred(bytesCount)` (L1948, L1955).
> 2. Callback tại L1498–L1521 cộng dồn atomic vào `_portUsage[port]` bằng `ConcurrentDictionary.AddOrUpdate()`.
> 3. **Ngay trong callback**, so sánh `newTotal >= limitInBytes`. Nếu vượt → gọi `client.Close()` + `client.Dispose()` (L1514–L1515).
> 4. Khi socket bị đóng, tất cả `ReadAsync`/`WriteAsync` đang chạy song song trong `TransferDataAsync()` sẽ ném `IOException` → vòng while thoát → kết nối kết thúc.
>
> Đây là cơ chế **mid-stream cut-off**: cắt ngay giữa chừng transfer, không cần đợi file tải xong. Ví dụ: giới hạn 10MB, user đang tải file 50MB → đến byte thứ 10,485,760 thì socket bị đóng ngay lập tức.

## Câu 4: "Nếu 100 người cùng kết nối vào 1 cổng proxy thì server xử lý đa luồng thế nào?"

> **Trả lời:** Hệ thống dùng mô hình **async/await + ThreadPool** của .NET.
>
> Tại `HandleProxyAsync()` (L1459–L1473):
> ```csharp
> while (!cancellationToken.IsCancellationRequested)
> {
>     var client = await listener.AcceptTcpClientAsync(); // Non-blocking wait
>     _ = Task.Run(() => HandleClientAsync(client, config, ct)); // Fire-and-forget
> }
> ```
>
> - `AcceptTcpClientAsync()` là async → **KHÔNG** block thread. Trong lúc đợi kết nối mới, thread được trả về ThreadPool.
> - Mỗi kết nối được `Task.Run()` đẩy vào ThreadPool → 100 kết nối = 100 Task chạy đồng thời.
> - Bên trong `HandleClientAsync()`, các hàm `ReadAsync()`, `WriteAsync()`, `ConnectAsync()` đều async → thread không bị block khi I/O wait.
> - .NET ThreadPool tự scale số thread theo workload (mặc định min = số CPU core, max = 32767).
>
> Đối với HTTPS tunnel, mỗi kết nối tạo thêm 2 Task song song (`TransferDataAsync` 2 chiều) bằng `Task.WhenAll()` (L1782), nên 100 HTTPS connections = ~300 Tasks.

## Câu 5: "Cơ chế xác thực người dùng của em hoạt động như thế nào? Có bảo mật không?"

> **Trả lời:** Hệ thống dùng **token-based authentication** đơn giản:
>
> 1. **Đăng ký** (`ProxyController.cs` L29–L49): Mật khẩu được hash bằng **BCrypt** (`BCrypt.Net.BCrypt.HashPassword()`), token = `Guid.NewGuid().ToString()` (UUID v4).
> 2. **Đăng nhập** (L51–L64): Verify BCrypt hash, tạo token MỚI mỗi lần login (token cũ bị vô hiệu).
> 3. **Mỗi API request**: Frontend gắn token vào query string (`api.js` L13–L21). Backend tìm user theo token trong DB.
> 4. **Phân quyền**: `User.Role` = 0 (user) hoặc 1 (admin). Admin API kiểm tra `user.Role != 1` (L499).
>
> **Hạn chế có thể nêu:** Token truyền qua query string (không phải Authorization header), nên có thể bị log trong access log. Trong production cần dùng JWT + HTTPS.

## Câu 6: "Khi thay đổi cấu hình proxy (thêm domain bị chặn) mà proxy đang chạy, có cần restart không?"

> **Trả lời:** **KHÔNG cần restart.** Hệ thống hỗ trợ **hot-reload configuration**.
>
> Tại `ProxyController.ConfigureProxy()` (L349–L364):
> ```csharp
> var config = _manager.GetConfig(request.Port); // Lấy reference từ _activeListeners
> if (config != null)
> {
>     config.BlockedDomains = JsonSerializer.Deserialize<List<string>>(...);
>     config.BandwidthLimit = proxy.BandwidthLimit;
>     // ... cập nhật trực tiếp các property
> }
> ```
>
> Vì `ProxyConfig` là **reference type** (class), và `HandleClientAsync()` đọc `config.IsDomainBlocked()` **mỗi request mới**, nên khi Controller thay đổi object config → request tiếp theo sẽ thấy giá trị mới ngay lập tức mà không cần stop/start listener.
>
> Lưu ý: Các kết nối đang xử lý dở (đặc biệt HTTPS tunnel đang chạy `TransferDataAsync`) sẽ không bị ảnh hưởng — chỉ kết nối MỚI mới áp dụng config mới.

## Câu 7: "Proxy Chaining (Forward Proxy) hoạt động như thế nào? Tại sao cần tính năng này?"

> **Trả lời:** Proxy Chaining cho phép nối chuỗi: `Client → CProxy → Proxy Trung gian → Server đích`.
>
> **Cách hoạt động (HTTPS — `HandleConnectForwardAsync()` L1621–L1674):**
> 1. CProxy nhận CONNECT request từ client, trả "200 Connection Established".
> 2. CProxy kết nối TCP đến proxy trung gian (`forwardClient.ConnectAsync(forwardHost, forwardPort)` — L1633).
> 3. CProxy gửi CONNECT request ĐẾN proxy trung gian: `"CONNECT google.com:443 HTTP/1.1\r\nProxy-Authorization: Basic base64(user:pass)\r\n\r\n"` (L1638–L1645).
> 4. Proxy trung gian trả "200" → CProxy bắt đầu copy 2 chiều: client ↔ proxy trung gian (L1663–L1665).
>
> **Cách hoạt động (HTTP — `ForwardHttpRequestForwardAsync()` L1677–L1716):**
> 1. CProxy chèn header `Proxy-Authorization: Basic base64(user:pass)` vào request gốc (L1691–L1692).
> 2. Gửi toàn bộ request qua proxy trung gian → copy response ngược lại.
>
> **Tại sao cần:** Cho phép ẩn IP thật, bypass firewall khi proxy trung gian ở quốc gia khác, hoặc dùng proxy dịch vụ (residential proxy) bên thứ 3. Cấu hình qua chuỗi `"host:port:user:pass"` tại `ProxyConfig.ParseForwardProxy()` (L56–L77).

## Câu 8: "Tại sao dùng SQLite mà không dùng SQL Server? Log lưu trong RAM mà không lưu DB thì mất log khi restart?"

> **Trả lời:**
>
> **SQLite:**
> - Đồ án này là ứng dụng chạy local/đơn server, SQLite phù hợp vì zero-configuration, không cần cài đặt DBMS.
> - File `proxy.db` khoảng 57KB, gọn nhẹ. Cấu hình tại `Program.cs` L28–L29: `options.UseSqlite("Data Source=proxy.db")`.
>
> **Log trong RAM (`ProxyLogger.cs`):**
> - Em chọn lưu log trong `ConcurrentDictionary<int, ConcurrentQueue<Log>>` (L13) vì:
>   1. **Tốc độ**: Mỗi request ghi log ngay trong `HandleClientAsync()`. Nếu ghi DB mỗi request sẽ tạo bottleneck I/O.
>   2. **Mục đích**: Log phục vụ **monitoring thời gian thực** trên UI (cập nhật mỗi 2–3 giây), không cần lưu trữ vĩnh viễn.
>   3. **Chống tràn**: Giới hạn 50 log/port (`MaxLogsPerPort = 50`, L14). Khi vượt → `TryDequeue()` xoá cũ nhất (L47–L50).
> - **Đúng, log sẽ mất khi restart.** Đây là trade-off có chủ đích. Nếu cần lưu vĩnh viễn, có thể mở rộng `SaveAsync()` để ghi song song vào DB (hiện `ProxyService.cs` có code `LogAccessAsync()` ghi DB ở L458–L492 nhưng phần đó thuộc phiên bản cũ).

## Câu 9: "Frontend giao tiếp real-time với backend bằng cách nào? Có dùng WebSocket không?"

> **Trả lời:** **Không dùng WebSocket.** Hệ thống dùng **polling** (HTTP short-polling).
>
> Cụ thể:
> - **Biểu đồ hoạt động** (`ServerInfo.vue` L953): `setInterval(updateChartsFromRealLogs, 3000)` — mỗi 3 giây gọi `GET /api/logs` cho TẤT CẢ proxy đang chạy.
> - **Terminal log** (`ProxyConfig.vue` L424–L426): `setInterval(fetchLogs, 2000)` — mỗi 2 giây gọi `GET /api/logs?port=X` cho port đang xem.
>
> **Trade-off:**
> - Polling đơn giản, không cần SignalR/WebSocket setup.
> - Nhược điểm: tốn bandwidth nếu nhiều port. Mỗi poll = 1 HTTP request.
> - Cải tiến được: Dùng SignalR cho push notification khi có log mới.

## Câu 10: "Tích hợp AI (Gemini) vào hệ thống bảo mật như thế nào? Gọi từ Frontend hay Backend?"

> **Trả lời:** Gọi **trực tiếp từ Frontend** (client-side).
>
> Tại `AISecurityHelp.vue` (L294–L305):
> ```javascript
> const model = "gemini-3.5-flash-lite";
> const geminiUrl = `https://generativelanguage.googleapis.com/v1beta/models/${model}:generateContent?key=${import.meta.env.VITE_API_GEMINI}`;
> const aiResponse = await fetch(geminiUrl, {
>     method: 'POST',
>     body: JSON.stringify({
>         contents: [{ parts: [{ text: prompt }] }],
>         generationConfig: { response_mime_type: "application/json" }
>     })
> });
> ```
>
> **Luồng hoạt động:**
> 1. Frontend gọi `GET /api/logs?port=X` lấy 50 bản ghi log mới nhất từ RAM.
> 2. Ghép tất cả log vào prompt: `"Analyze these network logs... Logs: [{...}, {...}]"`.
> 3. Yêu cầu Gemini trả về JSON structured: threat indicators (red/yellow/green), confidence %, recommendations.
> 4. Parse JSON → render UI: progress bar mức đe doạ, accordion chi tiết từng threat, nút "Block Domain Immediately".
> 5. Nút Block Domain gọi `POST /api/proxy/config` để thêm domain vào `BlockedDomains` → hot-reload config.
>
> **Hạn chế biết trước:** API Key nằm trong `.env` frontend (biến `VITE_API_GEMINI`) → lộ trong browser. Production cần gọi qua backend proxy để bảo vệ key.

---

> **📌 Ghi chú cuối:** Tài liệu này được biên soạn dựa trên phân tích 100% mã nguồn thực tế của dự án CProxy. Mọi tên hàm, số dòng code, và luồng xử lý đều tham chiếu trực tiếp từ source code. Khi trả lời vấn đáp, hãy chỉ rõ: *"Thưa thầy/cô, em xin trình bày: trong file `ProxyManager.cs` dòng XXX, hàm `YYY()` hoạt động như sau..."*
