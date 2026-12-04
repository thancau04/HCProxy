# 🚀 HƯỚNG DẪN CÀI ĐẶT & KHỞI CHẠY DỰ ÁN CPROXY

Tài liệu này hướng dẫn chi tiết cách thiết lập môi trường từ con số 0 (Zero to Hero) và các bước khởi chạy hàng ngày cho hệ thống **CProxy** bao gồm: **Backend .NET 8**, **Tunneling ngrok**, **Frontend Web (Vue 3)** và **Ứng dụng Mobile Android (Capacitor)**.

---

## 📑 MỤC LỤC
1. [Tổng quan kiến trúc & Cấu hình mạng](#1-tổng-quan-kiến-trúc--cấu-hình-mạng)
2. [Yêu cầu hệ thống (Prerequisites)](#2-yêu-cầu-hệ-thống-prerequisites)
3. [Cài đặt ban đầu từ đầu (Fresh Setup)](#3-cài-đặt-ban-đầu-từ-đầu-fresh-setup)
4. [Hướng dẫn khởi chạy hàng ngày (Daily Workflow)](#4-hướng-dẫn-khởi-chạy-hàng-ngày-daily-workflow)
5. [Quy trình đóng gói & Cập nhật APK Android](#5-quy-trình-đóng-gói--cập-nhật-apk-android)
6. [Danh sách URL & Tài nguyên quan trọng](#6-danh-sách-url--tài-nguyên-quan-trọng)
7. [Xử lý sự cố thường gặp (Troubleshooting)](#7-xử-lý-sự-cố-thường-gặp-troubleshooting)

---

## 1. TỔNG QUAN KIẾN TRÚC & CẤU HÌNH MẠNG

```mermaid
graph LR
    subgraph "Clients"
        A["📱 Android App<br/>(Capacitor)"]
        B["💻 Web Browser<br/>(localhost:8080)"]
    end

    subgraph "Gateway / Internet"
        C["🌐 ngrok Static Tunnel<br/>(heroism-kilogram-matchbook.ngrok-free.dev)"]
    end

    subgraph "Local Host"
        D["⚙️ ASP.NET Core 8 Kestrel<br/>(http://0.0.0.0:5243)"]
        E["🗄️ SQLite Database<br/>(proxy.db)"]
        F["🔄 Proxy Engine<br/>(TcpListener Per-Port)"]
    end

    A -->|HTTPS API Requests| C
    B -->|HTTPS API Requests| C
    C -->|Reverse Proxy| D
    D --> E
    D --> F
```

- **Domain tĩnh ngrok**: `heroism-kilogram-matchbook.ngrok-free.dev`
- **Backend Port**: `5243`
- **Frontend Port**: `8080`
- Nhờ ngrok HTTPS, thiết bị Android hoặc máy tính bên ngoài không cần chung mạng WiFi/LAN, không bị chặn bởi tường lửa Windows hay tường lửa nhà mạng.

---

## 2. YÊU CẦU HỆ THỐNG (PREREQUISITES)

Trước khi bắt đầu, hãy đảm bảo máy tính đã cài đặt các công cụ sau:

| Công cụ | Phiên bản khuyến nghị | Mục đích | Kiểm tra bằng lệnh |
| :--- | :--- | :--- | :--- |
| **.NET SDK** | `8.0.x` | Chạy Backend API & Proxy Engine | `dotnet --version` |
| **Node.js & npm** | Node `18.x` hoặc `20.x` | Quản lý gói & chạy Frontend Vite | `node -v` & `npm -v` |
| **ngrok** | v3.x *(Đã có sẵn `ngrok.exe` tại thư mục gốc)* | Mở tunnel HTTPS kết nối ra ngoài | `.\ngrok.exe version` |
| **Java JDK** | JDK 17 hoặc JDK 21 | Build ứng dụng Android (Gradle) | `java -version` |
| **Android SDK & ADB** | SDK Platform-Tools 34+ | Đồng bộ và cài đặt APK lên điện thoại | `adb version` |

---

## 3. CÀI ĐẶT BAN ĐẦU TỪ ĐẦU (FRESH SETUP)

Thực hiện các bước này khi bạn clone dự án về máy mới hoặc thiết lập lại môi trường:

### Bước 3.1: Thiết lập Authtoken cho ngrok
Mở PowerShell tại thư mục gốc dự án (`CProxy`):
```powershell
cd ./CProxy
.\ngrok.exe config add-authtoken <YOUR_NGROK_AUTHTOKEN>
```

### Bước 3.2: Khôi phục và build Backend
```powershell
cd ./CProxy/ProxyServer/ProxyServer
dotnet restore
dotnet build
```
*(Cơ sở dữ liệu SQLite `proxy.db` sẽ tự động khởi tạo khi chạy Backend lần đầu).*

### Bước 3.3: Cài đặt thư viện Frontend
```powershell
cd ./CProxy/proxy-app
npm install
```

### Bước 3.4: Kiểm tra biến môi trường Frontend (`proxy-app/.env`)
Mở file `proxy-app/.env` và đảm bảo có cấu hình chính xác:
```properties
VITE_API_BASE_URL=https://heroism-kilogram-matchbook.ngrok-free.dev/api
VITE_API_GEMINI=<YOUR_GEMINI_API_KEY>
```

---

## 4. HƯỚNG DẪN KHỞI CHẠY HÀNG NGÀY (DAILY WORKFLOW)

Để hệ thống hoạt động thông suốt, bạn cần chạy đồng thời **Backend**, **ngrok Tunnel** và **Frontend** (hoặc mở App trên điện thoại).

### Cách 1: Khởi động nhanh bằng 1 câu lệnh PowerShell (Khuyên dùng)
Mở cửa sổ PowerShell và chạy lệnh sau (hệ thống sẽ tự động bật 2 cửa sổ nền riêng biệt cho Backend và ngrok):

```powershell
Start-Process powershell -ArgumentList "-NoExit", "-Command", "cd './CProxy/ProxyServer/ProxyServer'; Write-Host '>>> DANG CHAY BACKEND KESTREL :5243 <<<' -ForegroundColor Green; dotnet run --launch-profile 'http'"
Start-Process powershell -ArgumentList "-NoExit", "-Command", "cd './CProxy'; Write-Host '>>> DANG CHAY NGROK TUNNEL <<<' -ForegroundColor Cyan; .\ngrok.exe http --domain=heroism-kilogram-matchbook.ngrok-free.dev 5243 --host-header=rewrite"
```

Sau đó, nếu bạn muốn mở giao diện Web trên máy tính:
```powershell
cd ./CProxy/proxy-app
npm run dev
```

---

### Cách 2: Khởi động từng thành phần trên từng Terminal

#### Terminal 1: Khởi động Backend ASP.NET Core
```powershell
cd ./CProxy/ProxyServer/ProxyServer
dotnet run --launch-profile "http"
```
> **Dấu hiệu thành công:** Terminal hiển thị `Now listening on: http://0.0.0.0:5243`.

#### Terminal 2: Khởi động ngrok Tunnel
```powershell
cd ./CProxy
.\ngrok.exe http --domain=heroism-kilogram-matchbook.ngrok-free.dev 5243 --host-header=rewrite
```
> **Dấu hiệu thành công:** Trạng thái ngrok là `online` và hiển thị `Forwarding https://heroism-kilogram-matchbook.ngrok-free.dev -> http://localhost:5243`.

#### Terminal 3: Khởi động Frontend Web (Dev Server)
```powershell
cd ./CProxy/proxy-app
npm run dev
```
> **Dấu hiệu thành công:** Trình duyệt truy cập được tại `http://localhost:8080`.

---

## 5. QUY TRÌNH ĐÓNG GÓI & CẬP NHẬT APK ANDROID

Khi bạn sửa đổi code giao diện (Vue, CSS, HTML, logic JS) và muốn cập nhật phiên bản mới nhất vào điện thoại Android:

### Điều kiện:
- Cắm điện thoại vào máy tính bằng cáp USB.
- Bật tính năng **Gỡ lỗi USB (USB Debugging)** trong Tuỳ chọn nhà phát triển trên điện thoại.
- Kiểm tra kết nối thiết bị:
  ```powershell
  & "$env:LOCALAPPDATA\Android\Sdk\platform-tools\adb.exe" devices
  ```
  *(Thiết bị phải hiển thị dạng `xxxxxx device`)*.

### Thực hiện Build & Cài đặt tự động:
Mở PowerShell tại thư mục `proxy-app` và chạy chuỗi lệnh sau:

```powershell
cd ./CProxy/proxy-app

# 1. Build bundle web production
npm run build

# 2. Đồng bộ assets sang project Android
npx cap sync android

# 3. Đóng gói file APK Debug bằng Gradle
cd android
.\gradlew.bat assembleDebug

# 4. Cài đè trực tiếp lên điện thoại đang kết nối
$env:Path += ";$env:LOCALAPPDATA\Android\Sdk\platform-tools"
adb install -r -t "app\build\outputs\apk\debug\app-debug.apk"
```

> **Vị trí file APK xuất xưởng:**  
> `./CProxy/proxy-app/android/app/build/outputs/apk/debug/app-debug.apk`

---

## 6. DANH SÁCH URL & TÀI NGUYÊN QUAN TRỌNG

### 🖥️ Frontend Web App:
- **Trang Đăng nhập (Mặc định)**: [http://localhost:8080/login](http://localhost:8080/login)
- **Trang Đăng ký**: [http://localhost:8080/register](http://localhost:8080/register)
- **Dashboard Quản lý**: [http://localhost:8080/dashboard](http://localhost:8080/dashboard)
- **Quản lý Proxy Pool**: [http://localhost:8080/proxy-pool-manager](http://localhost:8080/proxy-pool-manager)
- **Cấu hình Quản trị Admin**: [http://localhost:8080/admin](http://localhost:8080/admin)

### 🔌 Backend API & Swagger:
- **Swagger UI (Local)**: [http://localhost:5243/swagger](http://localhost:5243/swagger)
- **Swagger UI (Public qua ngrok)**: [https://heroism-kilogram-matchbook.ngrok-free.dev/swagger](https://heroism-kilogram-matchbook.ngrok-free.dev/swagger)
- **API Endpoint Base**: `https://heroism-kilogram-matchbook.ngrok-free.dev/api`

---

## 7. XỬ LÝ SỰ CỐ THƯỜNG GẶP (TROUBLESHOOTING)

### 1. Lỗi cổng `5243` hoặc `8080` bị chiếm dụng (Address already in use)
- **Nguyên nhân:** Lần chạy trước chưa tắt hẳn process.
- **Khắc phục:**
  ```powershell
  # Tìm PID của cổng đang bị chiếm (ví dụ 5243):
  Get-Process -Id (Get-NetTCPConnection -LocalPort 5243).OwningProcess | Stop-Process -Force
  Get-Process -Id (Get-NetTCPConnection -LocalPort 8080).OwningProcess | Stop-Process -Force
  ```

### 2. Trang web ngrok hiển thị cảnh báo `ngrok free warning interstitial`
- **Nguyên nhân:** Gói ngrok miễn phí tự động chèn trang HTML trung gian yêu cầu click "Visit Site".
- **Khắc phục:** File `proxy-app/src/utils/api.js` đã được tích hợp sẵn header:
  ```javascript
  headers: {
    'ngrok-skip-browser-warning': 'true',
    'Content-Type': 'application/json'
  }
  ```
  Header này được tự động đính kèm ở cả cấu hình mặc định và request interceptor để bypass 100% trang cảnh báo.

### 3. ADB không nhận thiết bị hoặc báo `unauthorized`
- **Nguyên nhân:** Điện thoại chưa chấp nhận cấp quyền Debug cho máy tính.
- **Khắc phục:**
  1. Mở màn hình điện thoại, kiểm tra xem có popup hỏi "Cho phép gỡ lỗi USB từ máy tính này?" không.
  2. Tích chọn "Luôn cho phép" và nhấn **Đồng ý / Allow**.
  3. Khởi động lại adb daemon:
     ```powershell
     & "$env:LOCALAPPDATA\Android\Sdk\platform-tools\adb.exe" kill-server
     & "$env:LOCALAPPDATA\Android\Sdk\platform-tools\adb.exe" devices
     ```

### 4. Ứng dụng Android không gọi được API
- **Kiểm tra 3 điều kiện:**
  1. Terminal `dotnet run` có đang chạy bình thường không?
  2. Terminal `ngrok` có báo `Session Status: online` không?
  3. Thử mở trình duyệt trên điện thoại truy cập:
     `https://heroism-kilogram-matchbook.ngrok-free.dev/swagger`
     Nếu mở được Swagger trên điện thoại tức là đường truyền mạng thông suốt 100%.
