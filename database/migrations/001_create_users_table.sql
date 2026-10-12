-- ==============================================================================
-- Migration: 001_create_users_table.sql
-- Description: Khởi tạo bảng users quản lý tài khoản và phân quyền HCProxy
-- ==============================================================================

-- UP
CREATE TABLE IF NOT EXISTS users (
    id BIGSERIAL PRIMARY KEY,
    username VARCHAR(50) UNIQUE NOT NULL,
    email VARCHAR(255) UNIQUE NOT NULL,
    password_hash VARCHAR(255) NOT NULL,
    role VARCHAR(20) NOT NULL CHECK (role IN ('admin', 'operator', 'viewer')),
    bandwidth_quota_bytes BIGINT DEFAULT 0,
    bytes_used BIGINT DEFAULT 0,
    is_active BOOLEAN DEFAULT TRUE,
    created_at TIMESTAMPTZ DEFAULT NOW(),
    updated_at TIMESTAMPTZ DEFAULT NOW()
);

CREATE INDEX IF NOT EXISTS idx_users_username ON users(username);
CREATE INDEX IF NOT EXISTS idx_users_role ON users(role);

-- DOWN
-- DROP TABLE IF EXISTS users CASCADE;
