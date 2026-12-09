# 🎤 Dàn Ý Slide Thuyết Trình Bảo Vệ Đồ Án (10 Slides) — HCProxy

> Khung thuyết trình tổng kết môn học **Chuyên đề 4: AI Product**, kết hợp trình bày sản phẩm kỹ thuật và minh chứng ứng dụng AI có kiểm soát.

---

| Slide | Tiêu đề | Nội dung trọng tâm | Người trình bày |
| :---: | :--- | :--- | :---: |
| **1** | **Trang bìa & Giới thiệu nhóm** | Tên dự án **HCProxy** (*Self-Hosted Proxy Cluster & Mobile Controller*), thông tin 2 thành viên (`@thancau04`, `@Vit-capcap`). | `@thancau04` |
| **2** | **Bài toán & Product Discovery** | Chi phí proxy thương mại ($3–$15/GB), nhu cầu điều khiển cơ động không phụ thuộc SSH; cây cơ hội OST, Opportunity Score và Ma trận rủi ro 5 chiều (`CHUONG_3_PHAN_TICH_YEU_CAU.md`). | `@Vit-capcap` |
| **3** | **Kiến trúc Monorepo & Tech Stack** | Sơ đồ giao tiếp giữa **ProxyApp** (Vue 3 + Tailwind + Capacitor 6 Android) ⇄ **ngrok / LAN** ⇄ **ProxyServer** (ASP.NET Core 8 `:5243`, SQLite MVP / PostgreSQL Schema). | `@thancau04` |
| **4** | **Lõi Proxy Engine (.NET 8)** | Cơ chế đa luồng `TcpListener` trong `ProxyManager` & `ProxyService`: HTTP forwarding, HTTPS `CONNECT` tunneling, forward proxy chaining, `MeteredStream` và hot-reload `ProxyConfig`. | `@thancau04` |
| **5** | **Ứng dụng Di động & Anti-Slop UI** | Hệ thống 5 màn hình chính, quy chuẩn **Anti-Slop UI** (OLED dark palette, Monospace `tabular-nums`, microcopy 3 thành phần), `useConnectivity.js` & `@capacitor/preferences`. | `@Vit-capcap` |
| **6** | **Live Demo / Video Demo** | Chạy thực tế theo `docs/DEMO_SCRIPT.md`: tạo node trên điện thoại, chặn domain hot-reload, kiểm chứng bằng `random_curl_proxy.bat` và xem `AISecurityHelp`. | `@thancau04` & `@Vit-capcap` |
| **7** | **Quy trình AI-Assisted Engineering** | Hệ sinh thái `AGENT.md` + 6 skills + 3 subagents; **5 case lặp prompt & phản biện kết quả AI** (`docs/AI_WORKFLOW_AND_VERIFICATION_LOG.md`). | `@Vit-capcap` |
| **8** | **Kiểm chứng & An toàn thông tin** | Ma trận kết quả thực tế (`dotnet build` 0 errors, `vite build` 1576 modules, `npx cap sync android` 7 plugins, quét secret 0 lỗi), bảng QA (`QA_MOBILE_TEST_CHECKLIST.md`) và đánh giá OWASP. | `@thancau04` |
| **9** | **Quyết định Kiến trúc (ADR) & Hướng phát triển** | Minh bạch hóa lộ trình Phase 1 (SQLite MVP) ➜ Phase 2 (PostgreSQL Cluster qua `database/migrations/001–004` + `sqlite-to-postgres-migration.md`) và nâng cấp giao diện v2 theo Figma. | `@thancau04` |
| **10** | **Tổng kết & Q&A Hội đồng** | Tóm tắt kết quả đạt được, bài học phối hợp nhóm qua Issues/PRs và sẵn sàng trả lời 10 câu hỏi kỹ thuật (`CODEBASE_DEEP_DIVE_GUIDE.md`). | Cả nhóm |
