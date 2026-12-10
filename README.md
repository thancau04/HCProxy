# 🛡️ HCProxy — Hệ Thống Quản Trị Cụm Máy Chủ Proxy Đa Giao Thức

![.NET 8](https://img.shields.io/badge/.NET-8.0-512BD4?style=flat-square&logo=dotnet)
![Vue 3](https://img.shields.io/badge/Vue-3.x-4FC08D?style=flat-square&logo=vue.js)
![Capacitor 6](https://img.shields.io/badge/Capacitor-6.x-119EFF?style=flat-square&logo=capacitor)
![Database](https://img.shields.io/badge/DB-SQLite%20(MVP)%20%7C%20PostgreSQL%20(Schema)-336791?style=flat-square&logo=postgresql)
![License](https://img.shields.io/badge/License-MIT-green?style=flat-square)

**HCProxy** (*High-Control / High-Concurrency Proxy Management Ecosystem*) là hệ thống tự lưu trữ (self-hosted) giúp khởi tạo, điều phối, giám sát băng thông và kiểm soát truy cập đa giao thức (**HTTP/HTTPS CONNECT**, hỗ trợ proxy chaining) kết hợp ứng dụng di động Hybrid Mobile App (`ProxyApp`) điều khiển thời gian thực qua mạng LAN hoặc ngrok tunnel.

---

## 📱 Giao Diện & Ảnh Chụp Màn Hình (Screenshots)

### 1. Thiết kế UI/UX mục tiêu (5 màn hình Figma — Anti-Slop Technical UI)

<table>
  <tr>
    <td align="center"><img src="docs/ui/screenshots/1.png" width="180" alt="Dashboard & Kill-Switch"/><br/><sub><b>1. Dashboard & Kill-Switch</b><br/>Trạng thái node & log nhanh</sub></td>
    <td align="center"><img src="docs/ui/screenshots/2.png" width="180" alt="Node Detail & Telemetry"/><br/><sub><b>2. Chi tiết Node & Telemetry</b><br/>Biểu đồ băng thông & RTT</sub></td>
    <td align="center"><img src="docs/ui/screenshots/3.png" width="180" alt="Rules Engine"/><br/><sub><b>3. Rules Engine</b><br/>Whitelist / Blacklist & CIDR</sub></td>
    <td align="center"><img src="docs/ui/screenshots/4.png" width="180" alt="Automation Scheduler"/><br/><sub><b>4. Automation Scheduler</b><br/>Lập lịch Cron 24h tự động</sub></td>
    <td align="center"><img src="docs/ui/screenshots/5.png" width="180" alt="Access Logs & Security"/><br/><sub><b>5. Access Logs & Security</b><br/>Audit stream & DNS Leak</sub></td>
  </tr>
</table>

### 2. Ảnh chụp ứng dụng thực tế trên Android (MVP Build)

<table>
  <tr>
    <td align="center"><img src="docs/ui/screenshots/app_01_dashboard.png" width="180" alt="App Dashboard CProxy"/><br/><sub><b>1. App Dashboard (CProxy)</b><br/>Tổng quan & 5 Active nodes</sub></td>
    <td align="center"><img src="docs/ui/screenshots/app_02_server_info.png" width="180" alt="Server Info & Port List"/><br/><sub><b>2. Server Info & Port List</b><br/>Host THANCAU, IP LAN & các cổng</sub></td>
    <td align="center"><img src="docs/ui/screenshots/app_03_admin_manager.png" width="180" alt="Admin Proxy Manager"/><br/><sub><b>3. Admin Proxy Manager</b><br/>Single/Batch Create & quản trị đa user</sub></td>
    <td align="center"><img src="docs/ui/screenshots/app_04_pool_live_logs.png" width="180" alt="Pool Manager & Live Logs"/><br/><sub><b>4. Pool Manager & Live Logs</b><br/>Cổng :4567 LIVE, JSON log & AI ANALYZE</sub></td>
    <td align="center"><img src="docs/ui/screenshots/app_05_hot_reload_config.png" width="180" alt="Hot-Reload Config"/><br/><sub><b>5. Hot-Reload Config (:4567)</b><br/>Bandwidth, Time Window, Forward & Rules</sub></td>
  </tr>
</table>

> **Ghi chú:** Bộ ảnh `1.png`–`5.png` là bản thiết kế mục tiêu v2 (Figma Anti-Slop UI), còn `app_01`–`app_05` là 5 ảnh chụp ứng dụng `CProxy` đang chạy thực tế trên thiết bị Android thật qua Capacitor 6.

---

## 🎬 Video Demo

[![HCProxy End-to-End Video Demo](https://img.youtube.com/vi/GL0cfxOuehc/hqdefault.jpg)](https://youtu.be/GL0cfxOuehc)

* **Link xem trực tiếp trên YouTube:** https://youtu.be/GL0cfxOuehc *(Thời lượng 05:56 — Demo điều khiển Proxy trên thiết bị Android thật qua ngrok tunnel, cấu hình nóng Whitelist/Blacklist không cần restart, xem Live Logs & AI Security Analysis).*

---

## 🏗️ Cấu Trúc Monorepo & Tech Stack

| Thành phần | Công nghệ sử dụng | Vai trò trong hệ thống |
| :--- | :--- | :--- |
| `ProxyApp/` | Vue 3, Vite 5, Tailwind CSS, Pinia, Capacitor 6 | Ứng dụng Web SPA & Android Native (`com.tf.proxy`), lưu phiên an toàn bằng `@capacitor/preferences`, giám sát mạng qua `@capacitor/network`, tích hợp trợ lý `AISecurityHelp`. |
| `ProxyServer/` | ASP.NET Core 8, Kestrel (`:5243`), EF Core, BCrypt | TCP Proxy Engine tự viết (`ProxyManager`, `ProxyService`), hỗ trợ `CONNECT` tunneling, `MeteredStream` giới hạn băng thông, hot-reload rule và RESTful API (`ProxyController`). |
| `database/` | PostgreSQL SQL Migrations (`001`–`004`), `schema.sql`, `seeds/` | Lược đồ cơ sở dữ liệu chuẩn hóa cho giai đoạn mở rộng cụm đa node (`users`, `proxy_nodes`, `routing_rules`, `node_metrics`). |
| `docs/` | Markdown Specs, Architecture, Mockups | Bộ hồ sơ kỹ thuật hoàn chỉnh: phân tích yêu cầu (`CHUONG_3_PHAN_TICH_YEU_CAU.md`), cài đặt (`SETUP_AND_RUN_GUIDE.md`), UI tokens/blueprint, codebase deep dive, báo cáo phân tích, nhật ký AI (`AI_WORKFLOW_AND_VERIFICATION_LOG.md`) & ảnh mockup. |
| `test/` | Batch `curl` test script | Công cụ kiểm thử lưu lượng HTTP/HTTPS qua proxy và kiểm tra quy tắc chặn/mở tên miền (`random_curl_proxy.bat`). |
| `.agent/` & `.antigravity/` & `subagents/` | Agent Constitution, Skills & Subagent Routing | Bộ quy chuẩn vận hành AI Agent (`AGENT.md`), 6 skills nghiệp vụ và điều phối 3 subagents chuyên trách. |

---

## 🧭 Quyết Định Kiến Trúc & Lộ Trình Nâng Cấp (ADR)

1. **Cơ sở dữ liệu Phase 1 (MVP) vs. Phase 2 (Scale):**
   * **Hiện tại (Phase 1 — MVP):** `ProxyServer` sử dụng **SQLite + Entity Framework Core** (`proxy.db`) để tối ưu tốc độ phát triển, triển khai zero-config trên máy đơn/LAN/ngrok và dễ đóng gói kiểm thử.
   * **Mở rộng (Phase 2 — Production Cluster):** Thư mục `database/` đã chuẩn bị sẵn 4 bản migration SQL (`UP`/`DOWN`), snapshot `schema.sql`, dữ liệu seed và hướng dẫn chuyển đổi chi tiết tại [skills/sqlite-to-postgres-migration.md](skills/sqlite-to-postgres-migration.md).
2. **Giao diện MVP vs. Thiết kế mục tiêu v2:**
   * Bản chạy thực tế (`ProxyApp`) tập trung hoàn chỉnh luồng nghiệp vụ cốt lõi (Auth, Dashboard, Pool Manager, Hot-reload Config, Admin RBAC, Capacitor Android). Bộ thiết kế Dark/OLED trong `1.png`–`5.png` và [proxyapp_figma_make_prompt.md](proxyapp_figma_make_prompt.md) đóng vai trò đặc tả chuẩn hóa cho giai đoạn nâng cấp giao diện tiếp theo.

---

## 📌 Tài Liệu Dự Án

* **Hướng dẫn cài đặt & vận hành:** [docs/SETUP_AND_RUN_GUIDE.md](docs/SETUP_AND_RUN_GUIDE.md) — Cài đặt Backend/Frontend, chạy đa tunnel ngrok và build APK Android.
* **Hệ thống Design Tokens Anti-Slop:** [docs/ui/HCPROXY_DESIGN_TOKENS.md](docs/ui/HCPROXY_DESIGN_TOKENS.md) — Bảng màu OLED, typography Monospace, Tailwind config và component tham chiếu.
* **Đặc tả Chi tiết Giao diện (UI Blueprint):** [docs/ui/HCPROXY_FULL_UI_BLUEPRINT.md](docs/ui/HCPROXY_FULL_UI_BLUEPRINT.md) — Đặc tả đầy đủ 5 màn hình, sub-components, Lucide icon map và animations.
* **Giải phẫu Mã nguồn & Q&A Bảo vệ:** [docs/CODEBASE_DEEP_DIVE_GUIDE.md](docs/CODEBASE_DEEP_DIVE_GUIDE.md) — Dependency graph, phân tích Backend/Frontend, 4 kịch bản E2E và 10 câu hỏi bảo vệ.
* **Báo cáo Phân tích Dự án:** [docs/PROJECT_ANALYSIS_REPORT.md](docs/PROJECT_ANALYSIS_REPORT.md) — Định lượng LOC, API map, ER schema, đánh giá nợ kỹ thuật và phân tích bảo mật OWASP.
* **Nhật ký Quy trình & Kiểm chứng AI:** [docs/AI_WORKFLOW_AND_VERIFICATION_LOG.md](docs/AI_WORKFLOW_AND_VERIFICATION_LOG.md) — 5 case lặp prompt/phản biện kết quả AI, kết quả kiểm chứng build/sync/secrets và phối hợp nhóm.
* **Bộ kịch bản QA Mobile & Web:** [docs/QA_MOBILE_TEST_CHECKLIST.md](docs/QA_MOBILE_TEST_CHECKLIST.md) — Ma trận test Auth/RBAC, Hot-reload Rules, Network Resilience & các cổng build/security.
* **Kịch bản Demo & Thuyết trình:** [docs/DEMO_SCRIPT.md](docs/DEMO_SCRIPT.md) & [docs/PRESENTATION_OUTLINE.md](docs/PRESENTATION_OUTLINE.md) — Kịch bản trình diễn 5 phút và dàn ý 10 slides bảo vệ hội đồng.
* **Tài liệu chuyển giao ngữ cảnh:** [PROJECT_CONTEXT.md](PROJECT_CONTEXT.md) — Tóm tắt kiến trúc Monorepo, tech stack và hiện trạng triển khai.
* **Quy chuẩn vận hành AI Agent:** [AGENT.md](AGENT.md) — Nguyên tắc Git an toàn, bảo mật secrets và chuẩn Anti-Slop UI.
* **Phân tích yêu cầu & PRD:** [docs/CHUONG_3_PHAN_TICH_YEU_CAU.md](docs/CHUONG_3_PHAN_TICH_YEU_CAU.md) — Product Discovery, PRD, FR/NFR, BDD Gherkin và State Machine.
* **Figma Master Prompt:** [proxyapp_figma_make_prompt.md](proxyapp_figma_make_prompt.md) — Đặc tả 5 màn hình mobile iPhone 16 Pro.
* **Điều phối Subagents:** [subagents/SUBAGENTS_INDEX.md](subagents/SUBAGENTS_INDEX.md) — Ma trận phân quyền và luồng bàn giao giữa Frontend, Backend và DevOps.
* **Hướng dẫn nâng cấp DB:** [skills/sqlite-to-postgres-migration.md](skills/sqlite-to-postgres-migration.md) — Quy trình chuyển đổi từ SQLite MVP sang PostgreSQL.

---

## 👥 Thành Viên Nhóm & Phân Công

| Thành viên | GitHub | Vai trò & Hạng mục phụ trách chính |
| :--- | :---: | :--- |
| **Đặng Thân Cầu** | [@thancau04](https://github.com/thancau04) | Kiến trúc Monorepo, Core Proxy Engine (`.NET 8`), RESTful API (`ProxyController`), Database & Migrations, tích hợp Android Capacitor 6, tài liệu kỹ thuật & kiểm thử. |
| **Vit-capcap** | [@Vit-capcap](https://github.com/Vit-capcap) | Khởi tạo toàn bộ khung giao diện Frontend (`ProxyApp` Vue 3 + Tailwind CSS trong PR `#1` / `07d35d1`), sửa lỗi đồng bộ biến môi trường AI (`PoolProxyManager.vue`), bộ tài liệu thiết kế UI (`HCPROXY_DESIGN_TOKENS.md`, `HCPROXY_FULL_UI_BLUEPRINT.md`), `AI_WORKFLOW_AND_VERIFICATION_LOG.md`, `QA_MOBILE_TEST_CHECKLIST.md` & kịch bản Demo/Thuyết trình. |
