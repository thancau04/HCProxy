-- ==============================================================================
-- Migration: 003_create_routing_rules_table.sql
-- Description: Khởi tạo bảng routing_rules định tuyến lưu lượng proxy
-- ==============================================================================

-- UP
CREATE TABLE IF NOT EXISTS routing_rules (
    id BIGSERIAL PRIMARY KEY,
    name VARCHAR(100) NOT NULL,
    rule_type VARCHAR(30) NOT NULL CHECK (rule_type IN ('domain_regex', 'cidr_whitelist', 'cidr_blacklist')),
    pattern TEXT NOT NULL,
    action VARCHAR(20) NOT NULL CHECK (action IN ('allow', 'block', 'route_to_node')),
    target_node_id BIGINT REFERENCES proxy_nodes(id) ON DELETE SET NULL,
    priority INT DEFAULT 0,
    is_enabled BOOLEAN DEFAULT TRUE,
    created_at TIMESTAMPTZ DEFAULT NOW(),
    updated_at TIMESTAMPTZ DEFAULT NOW()
);

CREATE INDEX IF NOT EXISTS idx_routing_rules_priority ON routing_rules(priority DESC);
CREATE INDEX IF NOT EXISTS idx_routing_rules_enabled ON routing_rules(is_enabled);
CREATE INDEX IF NOT EXISTS idx_routing_rules_target_node ON routing_rules(target_node_id);

-- DOWN
-- DROP TABLE IF EXISTS routing_rules CASCADE;
