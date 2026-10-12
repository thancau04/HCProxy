# 🛡️ HCProxy — Hệ Thống Quản Trị Cụm Máy Chủ Proxy Đa Giao Thức

Hệ thống điều phối, quản trị và kiểm soát proxy đa giao thức (HTTP/HTTPS, SOCKS5) tích hợp ứng dụng di động Hybrid Mobile App (`ProxyApp`) điều khiển thời gian thực.

---

## 📌 Tài Liệu Dự Án

* **Tài liệu chuyển giao ngữ cảnh:** [PROJECT_CONTEXT.md](file:///c:/Users/Administrator/Desktop/HCProxy/PROJECT_CONTEXT.md) — Tóm tắt kiến trúc, hiện trạng và hướng dẫn chuyển sang cuộc trò chuyện mới.
* **Quy chuẩn vận hành AI Agent:** [AGENT.md](file:///c:/Users/Administrator/Desktop/HCProxy/AGENT.md) — Hiến pháp kỹ thuật, phân quyền Subagents và nguyên tắc an toàn.
* **Phân tích yêu cầu & PRD:** [docs/CHUONG_3_PHAN_TICH_YEU_CAU.md](file:///c:/Users/Administrator/Desktop/HCProxy/docs/CHUONG_3_PHAN_TICH_YEU_CAU.md) — Tài liệu đặc tả sản phẩm, kịch bản BDD Gherkin, State Machine.
* **Figma Master Prompt:** [proxyapp_figma_make_prompt.md](file:///c:/Users/Administrator/Desktop/HCProxy/proxyapp_figma_make_prompt.md) — Thiết kế 5 màn hình mobile iPhone 16 Pro chuẩn Anti-Slop UI.

---

## 🏗️ Cấu Trúc Tổng Quan

* `ProxyApp/`: Ứng dụng di động (Vue 3, Vite, Tailwind CSS, Pinia, Capacitor 6).
* `ProxyServer/`: Máy chủ Backend & Proxy Core Engine (ASP.NET Core, Kestrel).
* `database/`: Quản lý lược đồ cơ sở dữ liệu PostgreSQL và Migrations.
* `docs/`: Tài liệu kiến trúc, nghiên cứu sản phẩm và hình ảnh mockup.