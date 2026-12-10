# 📱 CProxy Frontend (Web & Mobile App)

Giao diện người dùng cho hệ thống **HCProxy** (*tên ứng dụng client hiển thị trên Web & Android APK: **CProxy***), được phát triển bằng **Vue 3 + Vite + TailwindCSS + Capacitor 6**.

---

## 🛠️ Lệnh khởi chạy Web Dev
```bash
npm install
npm run dev
```
Truy cập: [http://localhost:8080](http://localhost:8080)

---

## 📱 Lệnh Build & Đồng bộ sang Android
```bash
npm run build
npx cap sync android
```

Để đóng gói file APK:
```bash
cd android
.\gradlew.bat assembleDebug
```

---

## 📖 Hướng dẫn chi tiết toàn bộ dự án
Xem tài liệu đầy đủ tại: [README.md](../README.md) hoặc [docs/SETUP_AND_RUN_GUIDE.md](../docs/SETUP_AND_RUN_GUIDE.md).
