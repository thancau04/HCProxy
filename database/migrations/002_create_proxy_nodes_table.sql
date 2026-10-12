-- ==============================================================================
-- Migration: 002_create_proxy_nodes_table.sql
-- Description: Khởi tạo bảng proxy_nodes quản lý danh sách node proxy trong pool
-- ==============================================================================

-- UP
CREATE TABLE IF NOT EXISTS proxy_nodes (
    id BIGSERIAL PRIMARY KEY,
    name VARCHAR(100) NOT NULL,
    host VARCHAR(255) NOT NULL,
    port INT NOT NULL,
    protocol VARCHAR(10) NOT NULL CHECK (protocol IN ('HTTP', 'HTTPS', 'SOCKS5')),
    auth_user VARCHAR(100),
    auth_pass VARCHAR(255),
    status VARCHAR(20) DEFAULT 'offline' CHECK (status IN ('active', 'degraded', 'offline')),
    last_ping_ms INT DEFAULT 0,
    fail_count INT DEFAULT 0,
    weight INT DEFAULT 1,
    is_active BOOLEAN DEFAULT TRUE,
    created_at TIMESTAMPTZ DEFAULT NOW(),
    updated_at TIMESTAMPTZ DEFAULT NOW()
);

CREATE INDEX IF NOT EXISTS idx_proxy_nodes_status ON proxy_nodes(status);
CREATE INDEX IF NOT EXISTS idx_proxy_nodes_protocol ON proxy_nodes(protocol);

-- DOWN
-- DROP TABLE IF EXISTS proxy_nodes CASCADE;
