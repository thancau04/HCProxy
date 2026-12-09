# 🎬 Kịch Bản Demo Sản Phẩm (5 Phút Live / Video Demo) — HCProxy

> Kịch bản chuẩn bị cho buổi bảo vệ đồ án trước hội đồng và quay Video Demo gắn vào `README.md`.

---

## 1. Chuẩn Bị Trước Khi Demo (Pre-Demo Checklist)

1. Mở máy chủ Backend `.NET 8` (`ProxyServer/`):
   ```powershell
   dotnet run --project ProxyServer/ProxyServer/ProxyServer.csproj
   ```
   Xác nhận Kestrel lắng nghe tại `http://0.0.0.0:5243` và Swagger UI hoạt động.
2. (Nếu demo qua mạng di động/từ xa) Khởi chạy `ngrok` tunnel tới `:5243` và cập nhật `VITE_API_BASE_URL` trong `ProxyApp/.env`.
3. Mở sẵn ứng dụng `ProxyApp` trên điện thoại Android (APK Capacitor 6) hoặc trình duyệt Web SPA, chuẩn bị 1 tài khoản **User** và 1 tài khoản **Admin**.
4. Mở sẵn cửa sổ terminal chạy script `test/random_curl_proxy.bat` để đối chiếu lưu lượng thật theo thời gian thực.

---

## 2. Kịch Bản Trình Diễn Chi Tiết (5 Phút)

| Mốc thời gian | Phân đoạn | Thao tác trình diễn & Điểm nhấn kỹ thuật |
| :---: | :--- | :--- |
| **00:00 – 00:45** | **1. Tổng quan & Đăng nhập (`UserLogin.vue`)** | • Giới thiệu bài toán tự quản trị proxy trên di động.<br>• Đăng nhập trên Android App ➜ minh họa token được lưu bất đồng bộ vào `@capacitor/preferences` thay cho `localStorage`. |
| **00:45 – 01:45** | **2. Dashboard & Server Info (`AppDashboard.vue`, `ServerInfo.vue`)** | • Xem trạng thái node hoạt động, địa chỉ IP LAN/NIC (`ProxyManager.GetServerInfo()`).<br>• Chuyển sang `PoolProxyManager.vue`, bấm **Create Proxy** tạo mới 1 cổng proxy (ví dụ `:1032`) và bật **Start**. |
| **01:45 – 03:00** | **3. Hot-Reload Rules & Kiểm thử `curl`** | • Chạy `test/random_curl_proxy.bat` trỏ vào `IP:1032`: truy cập website thông thường trả về `200 OK`.<br>• Mở `ProxyConfig.vue` trên điện thoại, thêm tên miền vào **Blacklist** và giới hạn **Bandwidth**, bấm Lưu (`POST /api/proxy/config`).<br>• Gọi lại `curl` tới tên miền vừa chặn ➜ ngay lập tức nhận **`403 Forbidden`** **mà không cần restart proxy listener**. |
| **03:00 – 04:00** | **4. Live Logs & Trợ lý AI (`AISecurityHelp.vue`)** | • Xem danh sách access log theo port (`200 OK`, `Blocked (Blacklist)`, dung lượng đo từ `MeteredStream`).<br>• Mở trợ lý AI phân tích log để phát hiện bất thường và gợi ý rule bảo mật. |
| **04:00 – 05:00** | **5. Phân quyền Admin RBAC (`AdminConfig.vue`)** | • Chuyển sang tài khoản Admin (`Role = 1`), truy cập `/admin` (qua `router/index.js` + `/api/user/validate`).<br>• Minh họa quản lý toàn bộ người dùng, chọn card mạng outbound (`/api/network/select`) và kết thúc. |

---

## 3. Phương Án Dự Phòng (Fallback Plan)
* Nếu mạng Wi-Fi hội trường chặn cổng hoặc mất kết nối ngrok: chuyển nhanh sang hotspot 4G nội bộ giữa laptop & điện thoại (`http://<LAN_IP>:5243/api` qua `network_security_config.xml` cleartext) hoặc phát lại bản **Video Demo** đã ghi sẵn gắn trong `README.md`.
