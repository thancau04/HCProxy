-- ==============================================================================
-- Seed: 001_initial_seed.sql
-- Description: Dữ liệu khởi tạo ban đầu cho hệ thống HCProxy
-- ==============================================================================

-- 1. Initial Admin User
-- Password plaintext: Admin@123456
INSERT INTO users (
    username, 
    email, 
    password_hash, 
    role, 
    bandwidth_quota_bytes, 
    bytes_used, 
    is_active
) VALUES (
    'admin',
    'admin@hcproxy.local',
    '$2a$11$qR1mK5eN.U/rU1rGzRkZquX8sH9rV5T8n/O6iM2jZ8Xk2xY1zW4vS',
    'admin',
    107374182400, -- 100 GB quota
    0,
    TRUE
) ON CONFLICT (username) DO NOTHING;

-- 2. Initial Sample Proxy Nodes (2 HTTP, 1 SOCKS5)
INSERT INTO proxy_nodes (
    name,
    host,
    port,
    protocol,
    auth_user,
    auth_pass,
    status,
    last_ping_ms,
    fail_count,
    weight,
    is_active
) VALUES 
(
    'US-East Gateway (HTTP)',
    '198.51.100.10',
    8080,
    'HTTP',
    'proxy_user1',
    'pass_sec_99',
    'active',
    42,
    0,
    5,
    TRUE
),
(
    'SG-Central Edge (HTTP)',
    '203.0.113.25',
    3128,
    'HTTP',
    NULL,
    NULL,
    'active',
    28,
    0,
    5,
    TRUE
),
(
    'JP-Tokyo Tunnel (SOCKS5)',
    '198.51.100.88',
    1080,
    'SOCKS5',
    'socks_usr',
    'socks_pass_2026',
    'active',
    65,
    0,
    3,
    TRUE
) ON CONFLICT DO NOTHING;

-- 3. Initial Sample Routing Rules
INSERT INTO routing_rules (
    name,
    rule_type,
    pattern,
    action,
    target_node_id,
    priority,
    is_enabled
) VALUES 
(
    'Block Known Ad Networks & Trackers',
    'domain_regex',
    '^.*(doubleclick\.net|adservice\.google\.com|adnxs\.com|analytics\.local).*$',
    'block',
    NULL,
    100,
    TRUE
),
(
    'Route Regional Traffic via US Gateway',
    'cidr_whitelist',
    '10.0.0.0/8,192.168.1.0/24',
    'route_to_node',
    1,
    50,
    TRUE
) ON CONFLICT DO NOTHING;
