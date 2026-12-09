# 🧪 Web & Android Mobile QA Test Checklist — HCProxy

> Tài liệu kiểm thử chức năng, khả năng chịu lỗi mạng di động, build gate và an toàn thông tin cho hệ thống **HCProxy** (`ProxyServer` `.NET 8` + `ProxyApp` Vue 3 / Capacitor 6).

---

## 1. Xác Thực & Phân Quyền (Auth & RBAC)

| ID | Kịch bản kiểm thử | Kết quả mong đợi | Trạng thái / Ghi chú |
| :---: | :--- | :--- | :---: |
| **QA-01** | Đăng ký tài khoản mới trên `UserRegister.vue` (`GET /api/user/register`) | Tạo user mới trong `ProxyDbContext` với mật khẩu băm BCrypt, trả về token hợp lệ | ✅ Pass (API & UI) |
| **QA-02** | Đăng nhập sai mật khẩu trên `UserLogin.vue` | Trả về HTTP `401`, hiển thị thông báo lỗi rõ ràng, không lưu token rác | ✅ Pass |
| **QA-03** | Đăng nhập thành công trên Android WebView | Token được lưu bất đồng bộ vào `@capacitor/preferences` (`auth_token`) và tự động đính kèm qua `Authorization: Bearer` + param `token` | ✅ Đã kiểm tra mã nguồn (`api.js`, `store/index.js`) |
| **QA-04** | Truy cập route `/admin` bằng tài khoản User thường (`Role = 0`) | Navigation Guard gọi `/api/user/validate`, trả về `isAdmin: false` và chặn chuyển hướng vào `AdminConfig.vue` | ✅ Đã kiểm tra (`router/index.js`) |

---

## 2. Lõi Proxy & Bộ Quy Tắc Lọc (Proxy Core & Hot-Reload Rules)

| ID | Kịch bản kiểm thử | Kết quả mong đợi | Trạng thái / Ghi chú |
| :---: | :--- | :--- | :---: |
| **QA-05** | Tạo mới & Start proxy port từ `PoolProxyManager.vue` | `ProxyManager` mở `TcpListener` trên NIC đã chọn, trạng thái đổi sang `Running` | ✅ Đã verify engine |
| **QA-06** | Truy cập HTTP & HTTPS (`CONNECT`) qua proxy bằng `test/random_curl_proxy.bat` | Lưu lượng đi qua bình thường (`200 OK`), `MeteredStream` cộng dồn dung lượng theo port | ✅ Script tích hợp (`866e457`) |
| **QA-07** | Cập nhật cấu hình nóng qua `ProxyConfig.vue` (`POST /api/proxy/config`) | Thêm domain vào Blacklist/Whitelist hoặc chỉnh băng thông áp dụng ngay lập tức mà **không cần restart port** | ✅ Hot-reload `ProxyConfig` |
| **QA-08** | Truy cập domain nằm trong Blacklist / ngoài khung giờ `AllowedTime` | Proxy trả về HTTP `403`, ghi log trạng thái `Blocked (Blacklist)` hoặc `Blocked (Time)` vào `ProxyLogger` | ✅ Đã kiểm tra (`ProxyService.cs`) |
| **QA-09** | Bật Forward Proxy Chaining (`host:port:user:pass`) | Lưu lượng được chuyển tiếp qua upstream proxy kèm `Proxy-Authorization: Basic` | ✅ Đã kiểm tra (`ProxyManager.cs`) |

---

## 3. Khả Năng Chịu Lỗi Di Động & Android Native (Capacitor 6)

| ID | Kịch bản kiểm thử | Kết quả mong đợi | Trạng thái / Ghi chú |
| :---: | :--- | :--- | :---: |
| **QA-10** | Mất kết nối Wi-Fi / 4G đột ngột trên thiết bị | `useConnectivity.js` bắt sự kiện `@capacitor/network` (fallback `navigator.onLine`), cập nhật `isConnected = false` và dọn listener khi `onUnmounted` | ✅ Verified (`useConnectivity.js`) |
| **QA-11** | Gọi API tới server LAN `:5243` hoặc ngrok tunnel trên Android 9+ | `network_security_config.xml` cho phép `cleartextTrafficPermitted="true"`, header `ngrok-skip-browser-warning: true` tránh kẹt trang cảnh báo ngrok | ✅ Verified (`ed61b03`, `api.js`) |
| **QA-12** | Phân tích log bảo mật bằng AI trên `AISecurityHelp.vue` & `PoolProxyManager.vue` | Cả 2 màn hình đọc thống nhất biến `VITE_API_GEMINI` và gọi model `gemini-3.5-flash-lite` | ✅ Đã đồng bộ (`PoolProxyManager.vue`) |

---

## 4. Cổng Kiểm Chứng Tự Động (Build & Security Gates)

| Cổng kiểm tra | Lệnh thực thi | Kết quả ghi nhận gần nhất | Trạng thái |
| :--- | :--- | :--- | :---: |
| **Backend Build** | `dotnet build ProxyServer/ProxyServer.sln` | **0 Error(s)**, 38 Warning(s) (`8.31s`) | ✅ Pass |
| **Frontend Production Build** | `Push-Location ProxyApp; npm run build; Pop-Location` | `vite build` chuyển đổi **1.576 modules**, đóng gói hoàn chỉnh (`5.76s`) | ✅ Pass |
| **Android Plugin Sync** | `Push-Location ProxyApp; npx cap sync android; Pop-Location` | Đồng bộ **7 Capacitor plugins** (`@capacitor/network@6.0.4`, `@capacitor/preferences@6.0.4`, v.v.); **78 files** trong `ProxyApp/android/` | ✅ Pass |
| **Quét rò rỉ Secret** | `git grep -nE "add-authtoken [A-Za-z0-9_]{20,}\|authtoken: [A-Za-z0-9_]{20,}\|AIza[0-9A-Za-z_-]{30,}"` | **0 kết quả** | ✅ Sạch |
| **Kiểm tra file cấm** | `git ls-files \| Select-String -Pattern "\.env$\|\.db$\|\.pfx$\|ngrok\.yml$\|test_meta\.json$\|/bin/\|/obj/"` | **0 kết quả** | ✅ Sạch |
