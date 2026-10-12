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

Dự án tổ chức theo mô hình **Monorepo** với **một kho Git duy nhất** tại thư mục gốc `C:\Users\Administrator\Desktop\HCProxy\`:

```text
HCProxy/                                ← Thư mục gốc Monorepo (.git duy nhất)
│
├── ProxyApp/                           ← Frontend SPA & Hybrid Mobile App (Capacitor + Vue 3)
│   ├── src/
│   │   ├── assets/                     ← Stylesheets, theme.css, assets tĩnh
│   │   ├── components/                 ← Component UI tái sử dụng
│   │   ├── router/index.js             ← Vue Router & Navigation Guards (Auth & Admin role)
│   │   ├── store/                      ← Pinia state management
│   │   ├── utils/api.js                ← Axios client (Bearer token + ngrok headers)
│   │   ├── views/                      ← Màn hình giao diện chính (Login, Register, Dashboard, Pool, Admin)
│   │   └── App.vue, main.js            ← Khởi tạo ứng dụng
│   ├── tailwind.config.js              ← Cấu hình Tailwind CSS (Dark theme / OLED)
│   ├── vite.config.js                  ← Vite bundler
│   └── package.json                    ← Capacitor 6 & dependencies
│
├── ProxyServer/                        ← Core Engine & RESTful API Backend
│   ├── src/
│   │   ├── controllers/                ← API Controllers (Routing, Node, Auth, Rules)
│   │   ├── middlewares/                ← Middleware (JWT Auth, Error Handling, Logging)
│   │   ├── models/                     ← Data models & DTOs
│   │   └── services/                   ← Business logic (Proxy forwarder, Health check, Scheduler)
│   ├── config/                         ← Runtime configuration
│   └── (ASP.NET Core / Kestrel 5243)   ← Core engine theo đặc tả AGENT.md
│
├── database/                           ← Cơ sở dữ liệu PostgreSQL
│   ├── migrations/                     ← Các migration SQL đánh số có lệnh UP / DOWN
│   ├── schema.sql                      ← Snapshot lược đồ cơ sở dữ liệu
│   └── seeds/                          ← Dữ liệu mẫu ban đầu
│
├── docs/                               ← Hồ sơ tài liệu kỹ thuật & nghiệp vụ
│   ├── CHUONG_3_PHAN_TICH_YEU_CAU.md   ← Tài liệu phân tích yêu cầu cực kỳ chi tiết (>1000 dòng)
│   ├── ui/screenshots/                 ← 8 ảnh mockup giao diện di động
│   ├── PRD/ & architecture/            ← Thư mục tài liệu bổ trợ
│   └── README.md
│
├── subagents/                          ← Điều phối Subagents
│   └── SUBAGENTS_INDEX.md              ← Ma trận phân quyền và Handoff protocol giữa các agents
│
├── .antigravity/subagents/             ← Hồ sơ đặc tả 3 Subagents chuyên trách
│   ├── frontend-specialist.md
│   ├── backend-specialist.md
│   └── devops-specialist.md
│
├── .agent/skills/ & skills/            ← Thư viện chuẩn mực SOP & quy chuẩn nghiệp vụ
│   ├── anti-slop-ui/                   ← Quy chuẩn UI/UX kỹ thuật, bảng màu OLED, Monospace
│   ├── prd-standard/                   ← Khung PRD 8 phần chuẩn
│   ├── product-discovery/              ← Khung OST, Opportunity Score, 5D Risk Matrix
│   ├── proxy-feature-spec/             ← Đặc tả kỹ thuật giao thức Proxy, FSM, State Machine
│   ├── user-stories-gherkin/           ← BDD User Stories theo INVEST & Gherkin
│   ├── integrate-api-endpoint.md       ← Hướng dẫn tích hợp API Frontend - Backend
│   └── sqlite-to-postgres-migration.md ← Quy trình chuyển đổi dữ liệu
│
├── proxyapp_figma_make_prompt.md       ← Master Prompt dựng giao diện Figma trên iPhone 16 Pro
├── AGENT.md                            ← ⭐ HIẾN PHÁP BẤT KHẢ XÂM PHẠM cho AI Agent trong dự án
└── PROJECT_CONTEXT.md                  ← Tệp tóm tắt chuyển giao này
```

---

## 3. Tech Stack Chi Tiết

| Tầng | Công nghệ / Thư viện | Ghi chú & Vai trò |
| :--- | :--- | :--- |
| **Mobile & Frontend** | **Vue 3** (`<script setup>`, Composition API)<br>**Vite 5**<br>**Tailwind CSS 3.4**<br>**Pinia 2.1**<br>**Vue Router 4.3**<br>**Capacitor 6** | • Chạy đa nền tảng (Web SPA + Hybrid App iOS/Android).<br>• Giao diện tuân thủ quy chuẩn **Anti-Slop Technical UI** (Dark OLED #0A0D14, font Monospace cho IP/Port/Metrics).<br>• Bộ icon: `lucide-vue-next`, headless primitives: `radix-vue`. |
| **Backend Engine** | **ASP.NET Core** / Kestrel (Port `5243`)<br>RESTful API + WebSocket | • Điều phối lưu lượng proxy (HTTP/HTTPS, SOCKS5).<br>• Tích hợp ngrok tunnel để test từ xa trên điện thoại thật.<br>• Phân tích gói tin / kiểm tra sức khỏe node (Health-check probing). |
| **Cơ sở dữ liệu** | **PostgreSQL** | • Quản lý người dùng, proxy nodes, quy tắc lọc, nhật ký kết nối.<br>• Quản lý qua file migration SQL đánh số rõ ràng (`-- UP` và `-- DOWN`). |
| **Bảo mật & Auth** | **JWT Bearer (Stateless)**<br>**BCrypt / Argon2** | • Phân quyền vai trò (RBAC: Admin / Operator / Viewer).<br>• Không bao giờ lưu mật khẩu bản rõ; token timeout được kiểm soát nghiêm ngặt. |

---

## 4. Hiện Trạng Triển Khai (Current Implementation Status)

### 4.1 Frontend (`ProxyApp`) — Đã hoàn thành bộ khung giao diện
* **Các View cốt lõi đã dựng:**
  1. `UserLogin.vue`: Màn hình đăng nhập tài khoản người dùng / quản trị viên.
  2. `UserRegister.vue`: Màn hình đăng ký tài khoản mới.
  3. `AppDashboard.vue`: Dashboard trung tâm với công tắc kết nối, chỉ số ping, tốc độ tải lên/xuống, danh sách node nhanh.
  4. `PoolProxyManager.vue`: Quản lý danh sách toàn bộ cụm node proxy, kiểm tra latency, thêm/sửa/xóa node, lọc trạng thái.
  5. `AdminConfig.vue`: Bảng điều khiển cấu hình nâng cao dành cho Admin (lập lịch Cron, cấu hình bộ lọc Domain Regex / CIDR Whitelist, quản trị người dùng RBAC).
* **Router & Guard:** Đã cấu hình tại `src/router/index.js`, kiểm tra token đăng nhập (`requiresAuth`) và gọi endpoint validate quyền quản trị (`requiresAdmin`).
* **Axios Helper:** Đã tích hợp `src/utils/api.js` với tự động đính kèm JWT Bearer và header `ngrok-skip-browser-warning: true`.

### 4.2 Backend (`ProxyServer`) — Đã phân chia kiến trúc module
* Đã cấu trúc các thư mục chuẩn: `controllers/`, `middlewares/`, `models/`, `services/`, `config/`.
* Chuẩn bị triển khai chi tiết các endpoint RESTful và Core Proxy Forwarding Engine theo hợp đồng API.

### 4.3 Database (`database`) — Chuẩn bị Migration
* Đã sẵn sàng thư mục `database/migrations/` và `schema.sql`.

### 4.4 Tài liệu & Đặc tả Kỹ thuật — Cực kỳ hoàn thiện
* `docs/CHUONG_3_PHAN_TICH_YEU_CAU.md`: Chứa 5 phần lớn:
  * **3.1 Product Discovery:** Bối cảnh, Cây cơ hội OST, Opportunity Scoring, Ma trận rủi ro 5 chiều, Lean pretotyping, Benchmarking.
  * **3.2 PRD:** RACI, SMART OKRs, Personas, Phân kỳ phát hành (Phases 1-4).
  * **3.3 Yêu cầu hệ thống:** FR-01 đến FR-10 và NFR-01 đến NFR-06 (Throughput >10Gbps, Latency overhead <5ms, Concurrency 50k sessions, v.v.).
  * **3.4 BDD User Stories:** Kịch bản Gherkin chuẩn INVEST cho US-CORE-01 (Quản trị node), US-AUTH-02 (Xác thực RBAC), US-NET-03 (Kill-Switch), US-RATE-04 (Hạn mức lưu lượng), US-FAIL-05 (Auto-Failover).
  * **3.5 Đặc tả kỹ thuật:** State Machine của Proxy Node, thuật toán khớp mẫu Domain Regex & CIDR, Cron Scheduler, REST API và WebSocket contract.
* `proxyapp_figma_make_prompt.md`: Toàn bộ quy chuẩn Figma 5 màn hình iPhone 16 Pro theo phong cách Dark Mode kỹ thuật cao cấp.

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
| **AGENT.md** | [AGENT.md](file:///c:/Users/Administrator/Desktop/HCProxy/AGENT.md) | Hiến pháp vận hành của AI Agent trong dự án |
| **Tài liệu Yêu cầu & PRD** | [docs/CHUONG_3_PHAN_TICH_YEU_CAU.md](file:///c:/Users/Administrator/Desktop/HCProxy/docs/CHUONG_3_PHAN_TICH_YEU_CAU.md) | Chi tiết kỹ thuật, kịch bản BDD, đặc tả API, State Machine |
| **Quy chuẩn UI Anti-Slop** | [.agent/skills/anti-slop-ui/SKILL.md](file:///c:/Users/Administrator/Desktop/HCProxy/.agent/skills/anti-slop-ui/SKILL.md) | Quy chuẩn thiết kế giao diện & viết microcopy chống slop |
| **Master Figma Prompt** | [proxyapp_figma_make_prompt.md](file:///c:/Users/Administrator/Desktop/HCProxy/proxyapp_figma_make_prompt.md) | Đặc tả 5 màn hình Figma chuẩn iOS iPhone 16 Pro |
| **Điều phối Subagents** | [subagents/SUBAGENTS_INDEX.md](file:///c:/Users/Administrator/Desktop/HCProxy/subagents/SUBAGENTS_INDEX.md) | Ma trận phân quyền và luồng bàn giao DTO giữa các agent |
| **Router Frontend** | [ProxyApp/src/router/index.js](file:///c:/Users/Administrator/Desktop/HCProxy/ProxyApp/src/router/index.js) | Luồng điều hướng và Navigation Guards của ProxyApp |

---

## 7. Các Hạng Mục Tiếp Theo Cần Triển Khai (Next Steps)

Khi bắt đầu phiên trò chuyện mới, bạn có thể chọn tiếp tục một trong các hạng mục trọng tâm sau:

1. **Triển khai Backend `ProxyServer`:**
   * Viết các Controller và Service cho cụm proxy: `ProxyNodesController`, `AuthController`, `RulesController`.
   * Cài đặt cơ chế kiểm tra sức khỏe ngầm (Health check ping định kỳ tới các proxy node).
   * Xây dựng lõi proxy forwarding (HTTP / HTTPS / SOCKS5).
2. **Khởi tạo Database Migrations:**
   * Viết các file migration SQL trong `database/migrations/` cho bảng `users`, `proxy_nodes`, `routing_rules`, `node_metrics`.
   * Viết script seed dữ liệu ban đầu cho các node mẫu.
3. **Kết nối API thật giữa `ProxyApp` và `ProxyServer`:**
   * Thay thế mock data trong các Vue components (`AppDashboard.vue`, `PoolProxyManager.vue`, `AdminConfig.vue`) bằng các hàm gọi qua `src/utils/api.js`.
4. **Đóng gói & Thử nghiệm Mobile Native qua Capacitor:**
   * Đồng bộ cấu hình Capacitor (`npx cap sync android`).
   * Kiểm tra giao diện hiển thị trên thiết bị thật qua màn hình Safe Area, Status Bar và phản hồi rung haptics.

---

## 8. Mẫu Lời Nhắc Bắt Đầu Cuộc Trò Chuyện Mới (Quick-start Prompt)

*Copy đoạn văn bản dưới đây để dán vào cuộc trò chuyện mới:*

```text
Xin chào! Tôi đang tiếp tục phát triển dự án HCProxy (Hệ thống điều phối, quản trị cụm proxy tự lưu trữ kết hợp ứng dụng di động ProxyApp). 
Hãy đọc tệp PROJECT_CONTEXT.md và AGENT.md ở thư mục gốc dự án để nắm toàn bộ bối cảnh, kiến trúc Monorepo, tech stack và quy chuẩn kỹ thuật.
Nhiệm vụ hiện tại tôi muốn tiếp tục là: [Điền nhiệm vụ bạn muốn làm, ví dụ: Viết code Backend Controller cho ProxyServer / Viết Database Migrations / Kết nối API vào ProxyApp].
```
