-- ==============================================================================
-- HCProxy Database Snapshot Schema (PostgreSQL)
-- Single Source of Truth for Database Structure
-- Generated from migrations 001 to 004
-- ==============================================================================

-- 1. Users Table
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

-- 2. Proxy Nodes Table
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

-- 3. Routing Rules Table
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

-- 4. Node Metrics Table
CREATE TABLE IF NOT EXISTS node_metrics (
    id BIGSERIAL PRIMARY KEY,
    node_id BIGINT NOT NULL REFERENCES proxy_nodes(id) ON DELETE CASCADE,
    latency_ms INT NOT NULL,
    packet_loss_rate NUMERIC(5,2) DEFAULT 0.00,
    is_healthy BOOLEAN NOT NULL,
    checked_at TIMESTAMPTZ DEFAULT NOW()
);

CREATE INDEX IF NOT EXISTS idx_node_metrics_node_checked ON node_metrics(node_id, checked_at DESC);