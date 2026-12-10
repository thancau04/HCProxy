# 📋 PROJECT_CONTEXT.md — Tài Liệu Chuyển Giao & Ngữ Cảnh Dự Án HCProxy

> **Mục đích:** Tệp này tổng hợp toàn bộ bối cảnh, kiến trúc kỹ thuật, tiến độ hiện tại và các quy chuẩn cốt lõi của dự án **HCProxy**. Tệp được thiết kế để **dán vào đầu cuộc trò chuyện mới** hoặc dùng làm tài liệu bàn giao (handover) cho AI Agent / Lập trình viên mới tiếp quản dự án mà không bị mất ngữ cảnh.

---

## 1. Tổng Quan Dự Án (Executive Summary)

* **Tên dự án:** **HCProxy** (High-Control / High-Concurrency Proxy Management Ecosystem)
* **Loại hình:** Hệ thống quản trị máy chủ cụm proxy phân tán (Self-Hosted Proxy Cluster) đa giao thức (HTTP/HTTPS, SOCKS5) tích hợp ứng dụng di động Hybrid Mobile App (`ProxyApp`) điều khiển thời gian thực.
* **Vấn đề giải quyết:**
  1. **Tính cơ động:** Quản trị viên điều khiển, bật/tắt, giám sát tình trạng node proxy mọi lúc mọi nơi ngay trên điện thoại di động (thay vì phụ thuộc vào terminal SSH/laptop).
  2. **Bảo vệ danh tính & Chống rò rỉ:** Cơ chế **Kill-Switch** và **No-DNS-Leak** tự động ngắt kết nối để ngăn rò rỉ địa chỉ IP thật khi chuyển đổi mạng Wi-Fi/4G hoặc khi cụm proxy gặp sự cố.
  3. **Tối ưu chi phí:** Giải pháp self-hosted thay thế các mạng proxy thương mại đắt đỏ (như BrightData, Oxylabs từ $3–$15/GB).
  4. **Tự động hóa thông minh:** Điều phối tự động (Least-Latency Routing), bộ lọc tên miền Regex / CIDR Whitelist/Blacklist, lập lịch tự động (Cron Scheduler), và chuyển vùng dự phòng (Auto-Failover).

---

## 2. Kiến Trúc Monorepo & Cấu Trúc Thư Mục

Dự án tổ chức theo mô hình **Monorepo** với **một kho Git duy nhất** tại thư mục gốc `HCProxy/`:

```text
HCProxy/                                ← Thư mục gốc Monorepo (.git duy nhất)
│
├── ProxyApp/                           ← Frontend SPA & Hybrid Mobile App (Capacitor 6 + Vue 3)
│   ├── src/
│   │   ├── assets/                     ← Stylesheets, theme.css, logo.png
│   │   ├── components/                 ← AISecurityHelp, CreateProxy, ProxyConfig, ServerInfo, ActivitySparkline
│   │   ├── composables/                ← useConnectivity.js (giám sát mạng Capacitor/Browser)
│   │   ├── router/index.js             ← Vue Router & Navigation Guards (Auth & Admin role)
│   │   ├── store/index.js              ← Pinia auth store (dùng @capacitor/preferences)
│   │   ├── utils/                      ← api.js (Axios + Bearer + retry), errors.js, safeApiCall.js
│   │   ├── views/                      ← UserLogin, UserRegister, AppDashboard, PoolProxyManager, AdminConfig
│   │   └── App.vue, main.js            ← Khởi tạo ứng dụng
│   ├── android/                        ← Native Android project (Gradle + 7 Capacitor plugins)
│   ├── capacitor.config.json           ← Cấu hình Capacitor 6 (appId: com.tf.proxy, appName: CProxy)
│   ├── tailwind.config.js              ← Cấu hình Tailwind CSS
│   ├── vite.config.js                  ← Vite bundler (port 8080)
│   ├── .env.example                    ← Mẫu biến môi trường (VITE_API_BASE_URL, VITE_API_GEMINI)
│   └── package.json                    ← Capacitor 6 & dependencies
│
├── ProxyServer/                        ← Core Engine & RESTful API Backend (.NET 8)
│   ├── ProxyServer.sln                 ← Solution backend
│   └── ProxyServer/
│       ├── Controllers/                ← ProxyController.cs (Auth, Proxy CRUD, Config, Logs, Network, Admin)
│       ├── Data/                       ← ProxyDbContext.cs (User, ProxyInfoEntity, ServerNetwork)
│       ├── Migrations/                 ← EF Core SQLite migrations
│       ├── Services/                   ← ProxyManager.cs (TcpListener + MeteredStream), ProxyService.cs, ProxyConfig.cs, ProxyLogger.cs
│       ├── Properties/                 ← launchSettings.json (Kestrel 5243)
│       └── Program.cs, ProxyServer.csproj
│
├── database/                           ← Cơ sở dữ liệu PostgreSQL (Phase 2 Cluster Scale)
│   ├── migrations/                     ← 001–004 SQL migrations (UP / DOWN)
│   ├── schema.sql                      ← Snapshot lược đồ cơ sở dữ liệu chuẩn hóa
│   └── seeds/001_initial_seed.sql      ← Dữ liệu mẫu ban đầu
│
├── deploy/                             ← Docker Compose PostgreSQL cho Phase 2 (`docker-compose.yml`)
├── docs/                               ← Hồ sơ tài liệu kỹ thuật, QA, Demo & thiết kế UI
│   ├── CHUONG_3_PHAN_TICH_YEU_CAU.md   ← Product Discovery, PRD, FR/NFR, BDD, State Machine (>1000 dòng)
│   ├── SETUP_AND_RUN_GUIDE.md          ← Hướng dẫn cài đặt, ngrok tunnel & build APK
│   ├── CODEBASE_DEEP_DIVE_GUIDE.md     ← Giải phẫu mã nguồn Backend/Frontend & Q&A bảo vệ
│   ├── PROJECT_ANALYSIS_REPORT.md      ← Báo cáo phân tích định lượng, nợ kỹ thuật & OWASP
│   ├── AI_WORKFLOW_AND_VERIFICATION_LOG.md ← Nhật ký lặp prompt, phản biện AI & ma trận kiểm chứng
│   ├── QA_MOBILE_TEST_CHECKLIST.md     ← Ma trận test Auth/RBAC, Hot-reload, Resilience
│   ├── DEMO_SCRIPT.md & PRESENTATION_OUTLINE.md ← Kịch bản demo 5 phút & dàn ý 10 slides
│   └── ui/                             ← Design tokens, UI blueprint & screenshots (Figma + Android MVP)
│
├── test/                               ← Kịch bản kiểm thử lưu lượng proxy (`random_curl_proxy.bat`)
├── subagents/                          ← Điều phối Subagents (`SUBAGENTS_INDEX.md`)
├── .antigravity/subagents/             ← Hồ sơ đặc tả 3 Subagents chuyên trách
├── .agent/skills/ & skills/            ← Thư viện chuẩn mực SOP & quy chuẩn nghiệp vụ
├── proxyapp_figma_make_prompt.md       ← Master Prompt dựng giao diện Figma trên iPhone 16 Pro
├── AGENT.md                            ← ⭐ HIẾN PHÁP BẤT KHẢ XÂM PHẠM cho AI Agent trong dự án
└── PROJECT_CONTEXT.md                  ← Tệp tóm tắt chuyển giao này
```

---

## 3. Tech Stack Chi Tiết

| Tầng | Công nghệ / Thư viện | Ghi chú & Vai trò |
| :--- | :--- | :--- |
| **Mobile & Frontend** | **Vue 3** (`<script setup>`, Composition API)<br>**Vite 5**<br>**Tailwind CSS 3.4**<br>**Pinia 2.1**<br>**Vue Router 4.3**<br>**Capacitor 6** | • Chạy đa nền tảng (Web SPA + Hybrid App Android `CProxy`).<br>• Bộ icon: `lucide-vue-next`, headless primitives: `radix-vue`.<br>• Lưu token phiên an toàn qua `@capacitor/preferences`, giám sát mạng bằng `@capacitor/network`, phân tích log bằng Google Gemini API (`gemini-3.5-flash-lite`). |
| **Backend Engine** | **ASP.NET Core 8.0** / Kestrel (Port `5243`)<br>Custom `TcpListener` Engine | • Điều phối lưu lượng HTTP & HTTPS `CONNECT` tunneling, upstream forward proxy chaining.<br>• Tích hợp ngrok tunnel & LAN testing.<br>• Giới hạn băng thông qua `MeteredStream`, khung giờ hoạt động, lọc Blacklist/Whitelist hot-reload không cần restart. |
| **Cơ sở dữ liệu** | **SQLite + EF Core** *(Phase 1 MVP)*<br>**PostgreSQL** *(Phase 2 Schema)* | • **Phase 1 MVP:** Dùng `proxy.db` + EF Core để khởi chạy zero-config.<br>• **Phase 2 Scale:** Đã chuẩn bị đủ 4 migration SQL (`001`–`004`), `schema.sql`, `deploy/docker-compose.yml` và tài liệu chuyển đổi. |
| **Bảo mật & Auth** | **Bearer Token + BCrypt (`BCrypt.Net-Next`)** | • Phân quyền vai trò (RBAC: Admin `Role=1` / User `Role=0`).<br>• Không bao giờ lưu mật khẩu bản rõ; Phase 2 nâng cấp JWT có TTL. |

---

## 4. Hiện Trạng Triển Khai (Current Implementation Status — Phase 1 MVP Hoàn Thiện)

### 4.1 Frontend (`ProxyApp`) — Đã hoàn thành Web SPA & Capacitor 6 Android
* **5 View cốt lõi đang chạy thực tế:** `UserLogin.vue`, `UserRegister.vue`, `AppDashboard.vue`, `PoolProxyManager.vue`, `AdminConfig.vue` cùng các component `ProxyConfig.vue`, `CreateProxy.vue`, `ServerInfo.vue`, `ActivitySparkline.vue`, `AISecurityHelp.vue`.
* **Router & Guard:** Đã cấu hình tại `src/router/index.js`, kiểm tra token trong `@capacitor/preferences` (`requiresAuth`) và gọi endpoint `/api/user/validate` kiểm tra quyền quản trị (`requiresAdmin`).
* **Axios Client & Resilience:** Đã hoàn thiện `src/utils/api.js` (123 dòng: `@capacitor/preferences`, `Authorization: Bearer` + param tương thích ngược, `ngrok-skip-browser-warning: true`, `timeout: 10000`, retry backoff cho `GET`), kèm `useConnectivity.js`, `errors.js`, `safeApiCall.js`.
* **Android Native:** Đã đồng bộ đủ 7 plugins Capacitor (`app`, `clipboard`, `haptics`, `keyboard`, `network`, `preferences`, `status-bar`) tại `ProxyApp/android/`.

### 4.2 Backend (`ProxyServer`) — Đã hoàn thành Core Engine & REST API
* **API Gateway (`ProxyController.cs`):** Cung cấp đầy đủ endpoint đăng ký/đăng nhập (BCrypt), tạo/sửa/xóa/bật/tắt node proxy, cấu hình hot-reload rules & băng thông, truy vấn logs theo cổng và chọn card mạng outbound (Admin).
* **Core Forwarding Engine (`ProxyManager.cs`):** Quản lý vòng đời `TcpListener` theo port, tự khôi phục node đang chạy khi khởi động (`RestoreRunningProxiesAsync`), xử lý HTTP/HTTPS `CONNECT`, proxy chaining, lọc Blacklist/Whitelist, giới hạn khung giờ và `MeteredStream`.

### 4.3 Database (`database`) — Đã hoàn tất Migration SQLite (MVP) & Bộ SQL PostgreSQL (Phase 2)
* **Phase 1 Runtime:** `ProxyServer/ProxyServer/Migrations/` vận hành SQLite (`proxy.db`) qua `ProxyDbContext`.
* **Phase 2 Cluster:** `database/migrations/` (`001`–`004` có `UP`/`DOWN`), `database/schema.sql` và `database/seeds/001_initial_seed.sql` đã sẵn sàng cùng `deploy/docker-compose.yml`.

### 4.4 Tài liệu, QA & Kiểm chứng — Đồng bộ đầy đủ
* Đã hoàn chỉnh từ đặc tả yêu cầu (`CHUONG_3_PHAN_TICH_YEU_CAU.md`), hướng dẫn vận hành (`SETUP_AND_RUN_GUIDE.md`), phân tích mã nguồn (`CODEBASE_DEEP_DIVE_GUIDE.md`, `PROJECT_ANALYSIS_REPORT.md`), nhật ký phản biện AI (`AI_WORKFLOW_AND_VERIFICATION_LOG.md`), bộ QA (`QA_MOBILE_TEST_CHECKLIST.md`) đến kịch bản demo & slide bảo vệ.

---

## 5. Quy Chuẩn Vận Hành Cốt Lõi (Trích xuất từ `AGENT.md`)

Khi làm việc trong dự án này, AI Agent **bắt buộc** ghi nhớ các quy tắc "bất khả xâm phạm":

1. **Kiểm soát Git an toàn:**
   * Thư mục `.git` **duy nhất** nằm ở thư mục gốc `HCProxy/`. Nghiêm cấm tạo `.git` lồng nhau.
   * Tuyệt đối **không force push** (`git push --force`) hoặc `git reset --hard` nếu không được người dùng yêu cầu rõ ràng.
   * Thông điệp commit bắt buộc chuẩn Conventional Commits: `feat(scope): ...`, `fix(scope): ...`, `refactor(scope): ...`, `docs(scope): ...`.
2. **Bảo mật dữ liệu:**
   * Tuyệt đối không commit `.env`, `ConnectionStrings` thật, JWT Secret, ngrok authtoken vào Git.
   * Luôn sử dụng `.env.example` và `appsettings.Example.json`.
3. **Triết lý Thiết kế Anti-Slop UI:**
   * Giao diện phong cách kỹ thuật (Cyberpunk / Terminal / Modern Dark #0A0D14).
   * Tuyệt đối không dùng gradient màu mè vô nghĩa (tím neon, hồng rực rỡ).
   * Mọi dữ liệu kỹ thuật (địa chỉ IP, Port, Latency ms, Tốc độ KB/s, Timestamp, CIDR) **bắt buộc** dùng font **Monospace** (JetBrains Mono / Roboto Mono).
   * Microcopy trực diện, súc tích, thông báo lỗi phải giải thích rõ: *Nguyên nhân + Ảnh hưởng + Cách khắc phục*.
4. **Phân quyền 3 Subagents:**
   * 🎨 **Frontend Specialist:** Chỉ thao tác trong `ProxyApp/`.
   * ⚙️ **Backend Specialist:** Chỉ thao tác trong `ProxyServer/` và `database/`.
   * 🔧 **DevOps & Security Specialist:** Thao tác tại root, Git, `.gitignore`, scripts kiểm tra.

---

## 6. Các Tệp Tin Quan Trọng Cần Tham Chiếu

| Tệp tin | Đường dẫn | Ý nghĩa |
| :--- | :--- | :--- |
| **AGENT.md** | [AGENT.md](AGENT.md) | Hiến pháp vận hành của AI Agent trong dự án |
| **Tài liệu Yêu cầu & PRD** | [docs/CHUONG_3_PHAN_TICH_YEU_CAU.md](docs/CHUONG_3_PHAN_TICH_YEU_CAU.md) | Chi tiết kỹ thuật, kịch bản BDD, đặc tả API, State Machine |
| **Quy chuẩn UI Anti-Slop** | [.agent/skills/anti-slop-ui/SKILL.md](.agent/skills/anti-slop-ui/SKILL.md) | Quy chuẩn thiết kế giao diện & viết microcopy chống slop |
| **Master Figma Prompt** | [proxyapp_figma_make_prompt.md](proxyapp_figma_make_prompt.md) | Đặc tả 5 màn hình Figma chuẩn iOS iPhone 16 Pro |
| **Điều phối Subagents** | [subagents/SUBAGENTS_INDEX.md](subagents/SUBAGENTS_INDEX.md) | Ma trận phân quyền và luồng bàn giao DTO giữa các agent |
| **Router Frontend** | [ProxyApp/src/router/index.js](ProxyApp/src/router/index.js) | Luồng điều hướng và Navigation Guards của ProxyApp |

---

## 7. Lộ Trình Nâng Cấp Tiếp Theo (Phase 2 Roadmap)

Hệ thống **Phase 1 MVP** đã hoàn thiện, build và kiểm thử ổn định trên cả Web SPA và Android Capacitor 6. Khi mở rộng sang **Phase 2 (Production Cluster)**, các hạng mục ưu tiên gồm:

1. **Chuyển đổi Database sang PostgreSQL:**
   * Khởi chạy cụm PostgreSQL 16 qua `deploy/docker-compose.yml` kết hợp `database/migrations/001–004` và quy trình trong `skills/sqlite-to-postgres-migration.md`.
2. **Nâng cấp Bảo mật & API Auth:**
   * Chuyển `Login`/`Register` sang `POST` JSON payload, thay GUID session token bằng **JWT Bearer có TTL + Refresh Token**, và siết chặt CORS theo whitelist domain.
3. **Mở rộng Core Proxy Engine:**
   * Bổ sung giao thức **SOCKS5**, đặt timeout cho `TcpClient.ConnectAsync`, DNS caching cục bộ và Push Telemetry qua SignalR/WebSocket thay cho polling.
4. **Nâng cấp Giao diện v2 (Dark / OLED Anti-Slop):**
   * Triển khai hệ thống tokens tại `docs/ui/HCPROXY_DESIGN_TOKENS.md` theo bộ mockup `docs/ui/screenshots/1.png–5.png`.

---

## 8. Mẫu Lời Nhắc Bắt Đầu Cuộc Trò Chuyện Mới (Quick-start Prompt)

*Copy đoạn văn bản dưới đây để dán vào cuộc trò chuyện mới:*

```text
Xin chào! Tôi đang tiếp tục phát triển dự án HCProxy (Hệ thống điều phối, quản trị cụm proxy tự lưu trữ kết hợp ứng dụng di động ProxyApp). 
Hãy đọc tệp PROJECT_CONTEXT.md và AGENT.md ở thư mục gốc dự án để nắm toàn bộ bối cảnh, kiến trúc Monorepo, tech stack và quy chuẩn kỹ thuật.
Nhiệm vụ hiện tại tôi muốn tiếp tục là: [Điền nhiệm vụ bạn muốn làm, ví dụ: Viết code Backend Controller cho ProxyServer / Viết Database Migrations / Kết nối API vào ProxyApp].
```
