-- ==============================================================================
-- Migration: 004_create_node_metrics_table.sql
-- Description: Khởi tạo bảng node_metrics lưu vết telemetry và health check định kỳ
-- ==============================================================================

-- UP
CREATE TABLE IF NOT EXISTS node_metrics (
    id BIGSERIAL PRIMARY KEY,
    node_id BIGINT NOT NULL REFERENCES proxy_nodes(id) ON DELETE CASCADE,
    latency_ms INT NOT NULL,
    packet_loss_rate NUMERIC(5,2) DEFAULT 0.00,
    is_healthy BOOLEAN NOT NULL,
    checked_at TIMESTAMPTZ DEFAULT NOW()
);

-- Index phục vụ truy vấn telemetry chuỗi thời gian của từng node
CREATE INDEX IF NOT EXISTS idx_node_metrics_node_checked ON node_metrics(node_id, checked_at DESC);

-- DOWN
-- DROP TABLE IF EXISTS node_metrics CASCADE;
