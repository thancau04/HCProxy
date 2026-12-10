# 🗄️ HCProxy Database Schema & PostgreSQL Migrations (Phase 2)

Thư mục này chứa toàn bộ lược đồ cơ sở dữ liệu **PostgreSQL** chuẩn hóa cho giai đoạn mở rộng cụm đa node (**Phase 2 Scale**).

> **Lưu ý ADR:** Trong **Phase 1 MVP**, `ProxyServer` chạy zero-config bằng **SQLite + EF Core** (`proxy.db`). Khi chuyển sang PostgreSQL, thực hiện theo hướng dẫn tại [../skills/sqlite-to-postgres-migration.md](../skills/sqlite-to-postgres-migration.md).

---

## 📁 Cấu trúc thư mục

| Tệp / Thư mục | Mô tả |
| :--- | :--- |
| `migrations/001_create_users_table.sql` | Bảng `users` (tài khoản & phân quyền RBAC `role`) |
| `migrations/002_create_proxy_nodes_table.sql` | Bảng `proxy_nodes` (cấu hình node, IP/Port, trạng thái, hạn mức) |
| `migrations/003_create_routing_rules_table.sql` | Bảng `routing_rules` (luật Whitelist/Blacklist, CIDR, độ ưu tiên) |
| `migrations/004_create_node_metrics_table.sql` | Bảng `node_metrics` (thống kê latency, bandwidth theo node) |
| `schema.sql` | Snapshot toàn bộ lược đồ CSDL hợp nhất |
| `seeds/001_initial_seed.sql` | Dữ liệu mẫu khởi tạo cho môi trường kiểm thử |

---

## 🐳 Khởi chạy nhanh với Docker Compose

Từ thư mục gốc `HCProxy/`, khởi tạo PostgreSQL 16 container đã mount sẵn `schema.sql` và `seeds/001_initial_seed.sql`:

```powershell
docker compose -f deploy/docker-compose.yml up -d
```
