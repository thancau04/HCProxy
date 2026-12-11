# 🤖 AI Workflow, Prompt Iteration & Verification Log — HCProxy

> Tài liệu này ghi lại quy trình ứng dụng AI có kiểm soát trong suốt vòng đời phát triển dự án **HCProxy**: từ thiết lập hiến pháp kỹ thuật (`AGENT.md`), cải tiến prompt qua nhiều vòng lặp, phản biện các lỗi kiến trúc/bảo mật do AI sinh ra, đến kết quả kiểm chứng thực tế bằng công cụ build, script kiểm thử và quét rò rỉ thông tin nhạy cảm.

---

## 1. Tổng Quan Hệ Sinh Thái AI Trong Dự Án HCProxy

Thay vì dùng AI theo kiểu hỏi-đáp rời rạc, nhóm chuẩn hóa ngữ cảnh và rào chắn kỹ thuật ngay trong repository tại 4 lớp:

| Thành phần | Đường dẫn | Vai trò kiểm soát đầu ra AI |
| :--- | :--- | :--- |
| **Hiến pháp vận hành** | `AGENT.md` | Quy chuẩn Git (1 `.git` duy nhất ở root, cấm `push --force` / `reset --hard`, Conventional Commits), bảo mật secrets và phân tách ranh giới hệ thống. |
| **Ngữ cảnh chuyển giao** | `PROJECT_CONTEXT.md` | Tóm tắt kiến trúc Monorepo, tech stack, hiện trạng triển khai để chuyển phiên làm việc không bị trôi ngữ cảnh. |
| **Thư viện Skills (6 skills)** | `.agent/skills/` & `skills/` | `anti-slop-ui`, `prd-standard`, `product-discovery`, `proxy-feature-spec`, `user-stories-gherkin`, `integrate-api-endpoint.md`, `sqlite-to-postgres-migration.md`. |
| **Điều phối Subagents (3 agents)** | `.antigravity/subagents/` & `subagents/SUBAGENTS_INDEX.md` | Tách vai trò `frontend-specialist` (`ProxyApp/`), `backend-specialist` (`ProxyServer/` + `database/`) và `devops-specialist` (root/Git/secrets) kèm giao thức bàn giao DTO. |
| **Đặc tả Prompt giao diện** | `proxyapp_figma_make_prompt.md` | Master prompt dựng 5 màn hình mobile iPhone 16 Pro đồng bộ bảng màu kỹ thuật. |

---

## 2. Nhật Ký Lặp Prompt & Phản Biện Kết Quả AI (5 Case Thực Tế)

### Case 1: Chuẩn hóa UI/UX — Loại bỏ "AI Slop" & Microcopy sáo rỗng
* **Prompt v1 (ban đầu):** Yêu cầu AI dựng giao diện app quản trị proxy mobile hiện đại theo phong cách dark mode.
* **Vấn đề phát hiện khi phản biện kết quả AI:**
  1. AI có xu hướng sinh gradient tím/hồng neon, bóng đổ mờ diện rộng (`box-shadow` lớn làm nặng GPU WebView) và bo tròn dạng viên thuốc cho mọi thẻ thông số.
  2. Dùng font sans-serif chung cho địa chỉ IP, Port, Ping (`ms`) khiến số bị nhảy ngang khi cập nhật real-time.
  3. Thông báo lỗi chung chung (*"Có lỗi xảy ra, vui lòng thử lại"*), không giúp quản trị viên chẩn đoán node.
* **Prompt v2 & Cải tiến (`dca6605`, `2450874`, `a8ec56a`):**
  * Nhóm tích hợp bộ quy chuẩn **Anti-Slop Technical UI** tại `.agent/skills/anti-slop-ui/SKILL.md` (kết hợp nguyên tắc `stop-slop` và `shuorenhua`): ép bảng màu OLED độ tương phản cao (`#0A0D14`, `#111622`, `#1A2234`), viền `1px solid`, bắt buộc font **Monospace** (`JetBrains Mono` / `Roboto Mono`) với `tabular-nums` cho mọi IP/Port/Metrics, và công thức thông báo lỗi 3 thành phần (`[LỖI GÌ] + [NGUYÊN NHÂN] + [HƯỚNG KHẮC PHỤC]`).
  * Hệ thống hóa thành `proxyapp_figma_make_prompt.md`, 5 mockup `docs/ui/screenshots/1.png`–`5.png`, bộ `docs/ui/HCPROXY_DESIGN_TOKENS.md` và `docs/ui/HCPROXY_FULL_UI_BLUEPRINT.md`.

### Case 2: Phản biện khả năng chịu lỗi trên Mobile — `localStorage` ➜ `@capacitor/preferences` & Network Resilience
* **Bối cảnh & Kết quả AI sinh ban đầu:** Khi tạo nhanh SPA bằng Vue 3, AI mặc định lưu token xác thực vào `localStorage.getItem('token')`, không đặt timeout cho Axios và không kiểm tra trạng thái mạng di động khi chuyển đổi Wi-Fi/4G.
* **Phản biện kỹ thuật của nhóm:**
  1. Trên Android WebView (Capacitor), `localStorage` dễ bị hệ điều hành dọn dẹp khi bộ nhớ thấp hoặc gây bất đồng bộ trạng thái phiên.
  2. Request API thiếu `timeout` và thiếu header `ngrok-skip-browser-warning` khiến app mobile bị treo hoặc kẹt trang cảnh báo của ngrok khi test qua tunnel.
* **Cải tiến & Kiểm soát hợp nhất mã nguồn (`e179c18`, `9fe9535`, `41de96a`, `45ec152`):**
  * Tái cấu trúc `ProxyApp/src/utils/api.js` (đặt `timeout: 10000`, interceptor bất đồng bộ đọc `auth_token` từ `@capacitor/preferences`, đính kèm Bearer token + header ngrok), `ProxyApp/src/store/index.js` và `ProxyApp/src/router/index.js`.
  * Bổ sung `ProxyApp/src/composables/useConnectivity.js` (lắng nghe `@capacitor/network`, fallback `navigator.onLine`, giải phóng listener trong `onUnmounted` chống memory leak), `ProxyApp/src/utils/errors.js` và `ProxyApp/src/utils/safeApiCall.js`.
  * **Kiểm chứng chống hồi quy (Regression Check):** Khi hợp nhất mã nguồn từ bản thử nghiệm, nhóm đối chiếu từng file theo SHA-256 và **chủ động chặn ghi đè 10 file frontend** đã nâng cấp trên `HCProxy`; chỉ lấy phần đổi tên `AIHAnsHelp.vue` ➜ `AISecurityHelp.vue` (cập nhật model `gemini-3.5-flash-lite`) và đổi đúng 1 dòng brand `48Proxy` ➜ `CProxy` trên header `AppDashboard.vue` (`45ec152`).

### Case 3: Kiểm soát rò rỉ Secrets & Chính sách mạng Android (`cleartext` / CA)
* **Vấn đề phát hiện khi rà soát repo & tài liệu:**
  1. Trong quá trình cấu hình thử nghiệm nhanh, file `.env`, `ngrok.yml`, cơ sở dữ liệu `proxy.db`, chứng chỉ `certificate.pfx` và hướng dẫn `SETUP_AND_RUN_GUIDE.md` có chứa khóa/token thực tế (ngrok authtoken, Gemini key).
  2. Khi đóng gói APK Android qua Capacitor 6, Android mặc định chặn HTTP thuần (cleartext) tới server LAN/Kestrel (`:5243`).
* **Khắc phục & Rào chắn tự động (`396c90f`, `76a750d`, `c47ef20`, `0f1f1eb`, `ed61b03`):**
  * Cập nhật `.gitignore` gốc để chặn `*.db`, `*.db-shm`, `*.db-wal`, `*.pfx`, `access_log.txt`, `ngrok.yml`, `test/test_meta.json`, `.env`.
  * Tạo file mẫu `ngrok.example.yml` và `ProxyServer/ProxyServer/appsettings.Example.json` thay cho file chứa bí mật thật.
  * Viết bộ lọc tự động che toàn bộ token (`<YOUR_NGROK_AUTHTOKEN>`, `<YOUR_GEMINI_API_KEY>`) khi xuất bản `docs/SETUP_AND_RUN_GUIDE.md` và chạy `git grep` kiểm tra 0 kết quả khớp secret.
  * Cấu hình rõ `ProxyApp/android/app/src/main/res/xml/network_security_config.xml` (`cleartextTrafficPermitted="true"`, tin cậy system & user CAs) phục vụ kiểm thử nội bộ.

### Case 4: Tinh giản Dead Code trong Core Proxy Engine (`ProxyManager.cs`)
* **Vấn đề phát hiện:** File `ProxyManager.cs` ở nhánh thử nghiệm dài 1.977 dòng, trong đó **965 dòng đầu (`1–965`) là phiên bản cũ đã bị comment toàn bộ** do AI/lập trình viên giữ lại làm tham chiếu tạm khi viết lại kiến trúc `TcpListener` mới.
* **Phản biện & Xử lý (`6cb1efb`..`27d3dff`):** Nhóm rà soát và cắt bỏ hoàn toàn phần comment cũ trước khi đưa vào `HCProxy`, chỉ giữ lõi sạch gồm: dò card mạng (`NetworkInterface`), khôi phục listener khi khởi động, vòng đời `Create/Start/Stop/Remove/Delete`, HTTPS `CONNECT` tunneling, forward proxy chaining và lớp `MeteredStream` giới hạn/đo dung lượng theo cổng.

### Case 5: Minh bạch hóa chênh lệch Kiến trúc (ADR: SQLite MVP vs. PostgreSQL Scale)
* **Vấn đề phát hiện:** Tài liệu kiến trúc ban đầu (`AGENT.md`, `database/migrations/001–004`) thiết kế cho PostgreSQL, trong khi backend `ProxyServer` (`.NET 8`) chạy thực tế bằng SQLite + EF Core (`proxy.db`) để tối ưu cài đặt nhanh trong phạm vi đồ án.
* **Phản biện & Giải pháp (`a28cf6c`, `20664a7`):** Thay vì để tài liệu và mã nguồn mâu thuẫn ngầm, nhóm bổ sung mục **Quyết Định Kiến Trúc & Lộ Trình Nâng Cấp (ADR)** ngay trong `README.md`, giải thích rõ SQLite là lựa chọn cho **Phase 1 (MVP)** còn `database/` + `skills/sqlite-to-postgres-migration.md` là hạ tầng chuẩn bị sẵn cho **Phase 2 (Production Cluster)**, đồng thời phân biệt rõ 5 ảnh thiết kế Figma (`1.png`–`5.png`) với 5 ảnh chụp MVP `CProxy` chạy thật trên Android (`app_01_dashboard.png`–`app_05_hot_reload_config.png`).

---

## 3. Bảng Minh Chứng Kiểm Chứng Thực Tế (Verification Matrix)

Mọi thành phần sau khi AI hỗ trợ sinh mã hoặc hợp nhất đều được chạy kiểm chứng trực tiếp trước khi đưa lên nhánh `main`:

| Hạng mục kiểm chứng | Lệnh / Công cụ thực thi | Kết quả ghi nhận thực tế | Trạng thái |
| :--- | :--- | :--- | :---: |
| **Build Backend (.NET 8)** | `dotnet build ProxyServer/ProxyServer.sln` | **0 Error(s)**, 38 Warning(s) (CS86xx nullable / CS1998 từ code gốc), thời gian `8.31s` | ✅ Đạt |
| **Build Production Frontend** | `Push-Location ProxyApp; npm run build; Pop-Location` | `vite build` chuyển đổi **1.576 modules**, đóng gói hoàn chỉnh ra `dist/` trong `6.26s` (sau khi đồng bộ Android) | ✅ Đạt |
| **Đồng bộ Capacitor Android** | `npx cap sync android` (trong `ProxyApp/`) | Nhận diện và đồng bộ đủ **7 Capacitor plugins** (`app`, `clipboard`, `haptics`, `keyboard`, `network@6.0.4`, `preferences@6.0.4`, `status-bar`) trong `0.287s`; repo track đủ **78 files** trong `ProxyApp/android/` | ✅ Đạt |
| **Quét rò rỉ Secret** | `git grep -nE "add-authtoken [A-Za-z0-9_]{20,}\|authtoken: [A-Za-z0-9_]{20,}\|AIza[0-9A-Za-z_-]{30,}"` | **0 kết quả** khớp secret trong toàn bộ lịch sử đang track | ✅ Sạch |
| **Kiểm soát file cấm** | `git ls-files \| Select-String -Pattern "\.env$\|\.db$\|\.pfx$\|ngrok\.yml$\|test_meta\.json$\|/bin/\|/obj/"` | **0 kết quả** (không có file nhạy cảm hay build output bị track nhầm) | ✅ Sạch |
| **Kiểm thử Proxy & Rules** | `test/random_curl_proxy.bat` | Kịch bản `curl` tương tác qua `IP:PORT` xác thực HTTP/HTTPS traffic và kiểm tra rule chặn/mở domain | ✅ Đã tích hợp |

---

## 4. Quy Trình Phối Hợp Nhóm (2 Thành Viên)

| Thành viên | GitHub | Phạm vi đóng góp & Kiểm tra chéo |
| :--- | :---: | :--- |
| **Đặng Thân Cầu** | `@thancau04` | Kiến trúc Monorepo, Core Proxy Engine (`.NET 8`), RESTful API (`ProxyController`), Database & Migrations, tích hợp Android Capacitor 6, kiểm chứng build & bảo mật, đồng bộ tài liệu kiến trúc (`AGENT.md`, `PROJECT_CONTEXT.md`, `deploy/docker-compose.yml`), review & merge Pull Requests. |
| **Vit-capcap** | `@Vit-capcap` | Thiết kế & triển khai giao diện Frontend (`ProxyApp` Vue 3 + Tailwind CSS, PR `#1`), chuẩn hóa `PoolProxyManager.vue` (`gemini-3.5-flash-lite`, PR `#13`), bộ tài liệu thiết kế UI (`HCPROXY_DESIGN_TOKENS.md`, `HCPROXY_FULL_UI_BLUEPRINT.md`), `AI_WORKFLOW_AND_VERIFICATION_LOG.md` (PR `#10`), `QA_MOBILE_TEST_CHECKLIST.md`, kịch bản Demo/Thuyết trình (PR `#14`) & dọn dẹp tài nguyên UI/docs cuối kỳ (PR `#15`). |

* **Quản lý công việc trên GitHub Issues (`#2`–`#9`, `#11`, `#12`) & Pull Requests (`#1`, `#10`, `#13`, `#14`, `#15`):** Toàn bộ 10 đầu việc chính của đồ án được phân rã thành Issues có checklist nghiệm thu rõ ràng, gắn assignee theo từng thành viên, đóng kèm comment xác nhận kết quả kiểm chứng và hợp nhất chéo qua Pull Requests trước khi đẩy lên `main`.
