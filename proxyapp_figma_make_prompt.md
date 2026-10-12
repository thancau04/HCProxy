# ProxyApp — Master Figma Make Prompt
## (Dán trực tiếp vào Figma Make · Engine: Claude Sonnet 4.6)

```
You are an expert senior UI/UX designer generating a complete, production-ready mobile app screen system for "ProxyApp" — a self-hosted proxy cluster management application for iOS. Your output must be a full Figma file containing all frames, components, and design tokens described below. Do NOT produce generic, decorative, or "AI slop" visuals. Every pixel must serve a functional or informational purpose. Follow every specification exactly.

═══════════════════════════════════════════════════════════════
PART 1 — DESIGN SYSTEM FOUNDATION & GLOBAL TOKENS
═══════════════════════════════════════════════════════════════

▌ CANVAS & FRAME SPECIFICATION
  • Device:        iOS iPhone 16 Pro
  • Frame size:    393 × 852 px (Fixed dimensions)
  • Base grid:     4px / 8px strict multi-step spacing system
  • Layout grid:   12-column, 16px gutters, 16px screen-edge margin
  • All spacing, padding, gap, sizing MUST be multiples of 4px

▌ COLOR PALETTE — Pure Dark / OLED Theme (NO exceptions)

  BACKGROUNDS
  --bg-canvas:     #0A0D14   ← Screen background (true OLED black)
  --bg-surface:    #111622   ← Card / container fill
  --bg-elevated:   #182032   ← Modal, bottom sheet, dropdown fill
  --bg-subtle:     #1E293B   ← Hover state, secondary surface

  BORDERS (replace ALL diffuse shadows with crisp 1px lines)
  --border-subtle:   #1E2638   ← Section dividers, list separators
  --border-default:  #334155   ← Card stroke, input unfocused
  --border-focus:    #3B82F6   ← Active input, focused element

  TEXT
  --text-primary:    #F8FAFC   ← Headings, critical data (contrast > 12:1)
  --text-secondary:  #94A3B8   ← Labels, units (ms, KB/s), subtitles
  --text-muted:      #64748B   ← Timestamps, log context, placeholders

  PRIMARY ACCENT
  --accent-blue:     #2563EB   ← CTA buttons, active tab indicator, links

  SEMANTIC FSM STATUS COLORS (Finite State Machine states)
  State ACTIVE / HEALTHY:   dot #10B981, bg #064E3B, text #34D399
  State DEGRADED / WARNING: dot #F59E0B, bg #78350F, text #FBBF24
  State PAUSED / OFFLINE:   dot #64748B, bg #1E293B, text #94A3B8
  State ERROR / KILL-SWITCH: dot #EF4444, bg #7F1D1D, text #F87171

  ⛔ STRICTLY FORBIDDEN colors: purple neon gradients, pink gradients,
     pastel gradients, any gradient used decoratively, any color not
     defined in this token set.

▌ TYPOGRAPHY SYSTEM

  SANS-SERIF (Inter or SF Pro Display/Text) — Navigation & Labels:
  • Screen title:     Inter SemiBold 17px, #F8FAFC, tracking 0
  • Section heading:  Inter Medium 13px, #94A3B8, UPPERCASE, tracking +0.8px
  • Body label:       Inter Regular 14px, #F8FAFC
  • Caption / unit:   Inter Regular 12px, #94A3B8
  • Button text:      Inter SemiBold 13px, UPPERCASE

  MONOSPACE (JetBrains Mono, fallback: Roboto Mono / SF Mono)
  — MANDATORY for ALL of the following data fields:
  • IP addresses:         e.g. 198.51.100.42
  • Port numbers:         e.g. :1080  :8080  :443
  • CIDR notation:        e.g. 10.0.0.0/8   192.168.1.0/24
  • Latency / RTT:        e.g. 24ms   142ms
  • Throughput values:    e.g. ↓ 2.4 MB/s  ↑ 418 KB/s
  • Cron expressions:     e.g. 0 8 * * 1-5
  • UTC timestamps:       e.g. 2026-09-15T06:14:22Z
  • Log entries / tokens: e.g. CONN_ESTABLISHED, JTI hash fragments
  • Regex patterns:       e.g. ^.*\.ads\..*$
  • Protocol tags:        e.g. [SOCKS5]  [HTTP/CONNECT]
  • Apply: font-variant-numeric: tabular-nums (prevents layout jitter
    during live data updates)

▌ GLOBAL ANTI-SLOP ENFORCEMENT RULES (non-negotiable)
  1. ZERO gradient decorations. All surfaces: flat solid fills only.
  2. ZERO diffuse drop-shadows (no box-shadow blur > 0). Use
     border: 1px solid to separate layers.
  3. ZERO pill-shape (border-radius: 9999px) on data containers or cards.
  4. Corner radius: 4px for tags/badges/inputs, 6px or 8px for cards/modals.
  5. HIGH information density: pack maximum useful data per screen.
     No padding > 24px inside network status cards.
  6. Status indicators must display QUANTIFIED values: "24ms", "Loss 12%",
     "↓ 2.4 MB/s" — never vague labels like "Good" or "Fast".
  7. Every action button: max 2–3 words, starts with an imperative verb.
     Examples: "Kill Traffic", "Switch Node", "Add Rule", "Run Probe",
     "Copy URI", "Resume Schedule".
  8. Error messages MUST follow the 3-part formula:
     [WHAT FAILED] + [TECHNICAL CAUSE] + [EXACT REMEDIATION]

═══════════════════════════════════════════════════════════════
PART 2 — GLOBAL PERSISTENT SHELL (appears on ALL 5 screens)
═══════════════════════════════════════════════════════════════

▌ TOP EMERGENCY HEADER — Height: 52px, Fixed position, top of frame
  Layout: Auto-layout horizontal, Align items center,
          Padding: 0 16px, Gap: 8px between zones

  LEFT ZONE — Protection Status Badge:
  • When CONNECTED: pill badge (corner-radius 4px), fill #064E3B,
    border 1px #10B981, label "● PROTECTED" in Inter SemiBold 11px
    UPPERCASE, color #34D399
  • When DISCONNECTED: same badge, fill #7F1D1D, border #EF4444,
    label "● UNPROTECTED", color #F87171

  CENTER ZONE — Live Traffic Counter:
  • Label: "↓ 2.4 MB/s  ↑ 418 KB/s"
  • Font: JetBrains Mono Regular 12px, color #94A3B8
  • Update tick indicator: 1px dot pulse animation implied

  RIGHT ZONE — KILL-SWITCH Button:
  • Dimensions: Fixed 48 × 32px (touch target 48 × 48px with
    invisible padding extension)
  • Fill: #EF4444 (solid red, NO gradient)
  • Corner-radius: 4px
  • Label: "KILL" Inter SemiBold 11px UPPERCASE #FFFFFF
  • Stroke: none (solid fill speaks for itself)
  • On press visual: fill darkens to #B91C1C
  • This button MUST always be visible and accessible on every screen

  DIVIDER: 1px solid #1E2638 below header

▌ BOTTOM NAVIGATION BAR — Height: 64px + safe area, Fixed bottom
  Layout: Auto-layout horizontal, 5 equal-width tabs,
          Fill container width, Align items center

  TABS (in order, with 1.5px stroke outline icons + labels):
  Tab 1: icon-nodes      label "Nodes"    (Home / Dashboard)
  Tab 2: icon-filter     label "Rules"    (Traffic Rules Engine)
  Tab 3: icon-clock      label "Schedule" (Cron Scheduler)
  Tab 4: icon-terminal   label "Logs"     (Access Logs)
  Tab 5: icon-settings   label "Settings" (Configuration)

  ACTIVE TAB STATE:
  • Icon + label color: #2563EB
  • 2px top-border accent line: #2563EB (Stroke inside, top edge only)
  • Background: transparent (do NOT add filled indicator pill)

  INACTIVE TAB STATE:
  • Icon + label color: #64748B
  • No background fill

  Label: Inter Medium 10px, tracking 0.2px
  Icon size: 20 × 20px inside 44 × 44px tap zone
  Top divider: 1px solid #1E2638

═══════════════════════════════════════════════════════════════
PART 3 — SCREEN 1: DASHBOARD & NODE MANAGEMENT (Tab: Nodes)
═══════════════════════════════════════════════════════════════

Frame name: "S1_Dashboard_NodeManagement"
Background: #0A0D14

▌ SECTION A — HERO STATUS CARD
  Position: Below top header, margin-top 12px, horizontal margin 16px
  Card: Auto-layout vertical, Fill container width,
        Padding 16px all sides, Gap 8px between rows,
        Background #111622, Corner-radius 8px,
        Border 1px solid #1E2638 (Stroke inside)

  ROW 1 — Active Node Identity:
  • Left: 8px status dot (FSM color: ACTIVE = #10B981) + node name
    "SG-Node-01" Inter SemiBold 15px #F8FAFC
  • Right: country flag emoji 🇸🇬 + "Singapore" Inter Regular 12px #94A3B8

  ROW 2 — Egress IP (Masked):
  • Label: "EGRESS IP" Inter Medium 11px #64748B UPPERCASE tracking +0.8px
  • Value: "203.0.113.●●●.●●●" JetBrains Mono Regular 14px #F8FAFC
    (last two octets masked with ● dots)
  • Right side: "COPY" button, border 1px #334155, corner-radius 4px,
    padding 4px 8px, label Inter SemiBold 10px #94A3B8

  ROW 3 — Throughput & Latency Live:
  • "↓ 2.4 MB/s" JetBrains Mono 13px #34D399 (green = flowing)
  • "  ↑ 418 KB/s" JetBrains Mono 13px #94A3B8
  • "RTT: 24ms" JetBrains Mono 13px #FBBF24 (amber if > 80ms)

  ROW 4 — Sparkline Latency Chart (30-minute rolling window):
  • Chart area: Fixed height 48px, Fill container width
  • Style: single polyline, stroke #2563EB 1.5px, NO fill under line
  • X-axis: 30 min ago → Now (no labels, implied by width)
  • Y-axis range: 0–300ms implied, no grid lines drawn
  • Last value annotation: small vertical 1px dashed line #334155 at
    rightmost point with label "24ms" JetBrains Mono 10px #F8FAFC
  • Background: #0A0D14 (recessed look within card)
  • Border top: 1px solid #1E2638 separating chart from rows above

  BOTTOM ACTION ROW:
  • Left: "Switch Node" button — border 1px #334155, corner-radius 6px,
    padding 10px 16px, Inter SemiBold 12px #F8FAFC, bg #111622
  • Right: "Disconnect" button — border 1px #EF4444, corner-radius 6px,
    padding 10px 16px, Inter SemiBold 12px #F87171, bg #160B0B

▌ SECTION B — NODE POOL LIST
  Section label: "NODE POOL" Inter Medium 11px #64748B UPPERCASE,
                  tracking +0.8px, margin-top 20px, margin-left 16px

  Toolbar row (right-aligned):
  • "+ Add Node" link: Inter Medium 12px #2563EB

  NODE CARD (repeat for each node, max card height 76px):
  Layout: Auto-layout horizontal, Align items center,
          Padding: 12px 16px, Gap 12px,
          Background #111622, Corner-radius 6px,
          Border 1px solid #1E2638 (Stroke inside),
          Margin-bottom 8px

  Left cluster (Auto-layout horizontal, gap 8px, align center):
  • STATUS DOT: 8px circle, fill = FSM semantic color,
    border 1px solid (darker shade of same hue for contrast)
  • FLAG: country flag emoji 16px
  • NODE INFO (Auto-layout vertical, gap 2px):
    - Node name: Inter SemiBold 13px #F8FAFC (e.g. "US-East-Node")
    - IP:Port: JetBrains Mono Regular 12px #94A3B8
      (e.g. "198.51.100.10:1080")

  Right cluster (Auto-layout horizontal, gap 12px, align center):
  • PING: JetBrains Mono Regular 12px color based on value:
    < 80ms → #34D399, 80–200ms → #FBBF24, > 200ms → #F87171
    value e.g. "42ms"
  • PROTOCOL badge: corner-radius 4px, border 1px #334155, padding 2px 6px
    Inter Medium 10px #94A3B8, value e.g. "SOCKS5" or "HTTP"
  • TOGGLE SWITCH: iOS-style toggle, ON state fill #10B981,
    OFF state fill #334155, width 44px height 24px

  Show 4 node cards with varied states:
  Card 1: SG-Node-01  | 🇸🇬 | 203.0.113.102:1080 | SOCKS5 | 24ms | ACTIVE ON
  Card 2: US-East-Node | 🇺🇸 | 198.51.100.10:1080 | SOCKS5 | 42ms | ACTIVE ON
  Card 3: EU-Central  | 🇩🇪 | 203.0.113.55:8080  | HTTP   | 89ms | DEGRADED ON
  Card 4: AP-Backup   | 🇯🇵 | 203.0.113.77:1080  | SOCKS5 | 155ms | PAUSED OFF

═══════════════════════════════════════════════════════════════
PART 4 — SCREEN 2: NODE DEEP-TELEMETRY & DIAGNOSTICS (Drill-down)
═══════════════════════════════════════════════════════════════

Frame name: "S2_NodeTelemetry_Diagnostics"
Background: #0A0D14
(Accessed by tapping ">" arrow on any node card in Screen 1)

▌ BACK NAVIGATION BAR (below top emergency header):
  • "‹ Nodes" Inter Regular 15px #2563EB, left-aligned
  • Screen title: "SG-Node-01" Inter SemiBold 17px #F8FAFC, centered
  • Right: "···" overflow menu icon, 24px, #94A3B8

▌ HARDWARE STATS BANNER — Height: auto, Auto-layout horizontal wrap
  Layout: 4-column grid, padding 16px, gap 8px
  Background #111622, border-bottom 1px #1E2638

  Each stat cell (auto-layout vertical, gap 4px, align center):
  • Label: Inter Medium 10px #64748B UPPERCASE tracking +0.8px
  • Value: JetBrains Mono SemiBold 18px #F8FAFC
  • Unit or sub-label: Inter Regular 10px #94A3B8

  Display these 6 cells in 2 rows × 3 cols:
  Row 1:
  • "CPU"       | "34%" | "4 cores"
  • "RAM"       | "2.1 GB" | "/ 8 GB"
  • "SOCKETS"   | "4,821" | "active"
  Row 2:
  • "PKT LOSS"  | "0.8%" | color #34D399 (< 2%)
  • "UPTIME"    | "99.95%" | "SLA"
  • "FAILOVER"  | "#2" | "priority rank"

  Critical threshold coloring on values:
  CPU > 80% → #F87171 | RAM > 75% → #FBBF24 | PKT LOSS > 15% → #F87171

▌ REALTIME CHART AREA — Dual-line Graph
  Card: margin 12px 16px, corner-radius 8px, border 1px #1E2638,
        background #111622, padding 12px 16px

  Chart header row:
  • Title: "BANDWIDTH & RTT LATENCY" Inter Medium 11px #64748B UPPERCASE
  • Time range selector: "1H | 6H | 24H" toggle pills, active pill
    fill #1E2638 border #2563EB, text #2563EB;
    inactive text #64748B

  Dual-line chart area (height 120px):
  • Line 1 "BANDWIDTH IN":  stroke #10B981 1.5px, label in legend
  • Line 2 "BANDWIDTH OUT": stroke #2563EB 1.5px, label in legend
  • X-axis: time labels every 10 min, Inter Regular 9px #64748B
  • Y-axis: MB/s values, JetBrains Mono 9px #64748B, right-aligned
  • NO fill under curves (area fill = AI slop)
  • Horizontal guide lines: 1px #1E2638 dashed, spaced every 25%

  Below chart: secondary mini-chart (height 56px) for RTT only:
  • Line: stroke #F59E0B 1.5px
  • Y-axis label: "RTT (ms)" JetBrains Mono 9px #64748B
  • Current value annotation: "24ms" JetBrains Mono 11px #FBBF24

  Legend row (auto-layout horizontal, gap 16px, padding-top 8px):
  • ● IN:  8px dot #10B981 + "Bandwidth In" Inter Regular 11px #94A3B8
  • ● OUT: 8px dot #2563EB + "Bandwidth Out" Inter Regular 11px #94A3B8
  • ● RTT: 8px dot #F59E0B + "RTT Latency" Inter Regular 11px #94A3B8

▌ NODE CONFIG SPECS CARD
  Card: margin 0 16px, corner-radius 8px, border 1px #1E2638,
        background #111622, padding 12px 16px

  Title: "CONFIGURATION" Inter Medium 11px #64748B UPPERCASE

  Each config row (auto-layout horizontal, space-between, height 36px,
  border-bottom 1px #1E2638):
  • Left: param name Inter Regular 13px #94A3B8
  • Right: value

  Rows:
  1. "Protocol"         → badge corner-radius 4px border 1px #334155
                          padding 2px 8px "[SOCKS5]" JetBrains Mono
                          Medium 12px #F8FAFC
  2. "mTLS Status"      → badge fill #064E3B border 1px #10B981
                          "● ACTIVE" Inter SemiBold 11px #34D399
  3. "Max Concurrency"  → "10,000" JetBrains Mono Regular 14px #F8FAFC
                          + " conn" Inter Regular 12px #94A3B8
  4. "Auto-Failover"    → "ENABLED" badge fill #064E3B + rank "#1"
                          JetBrains Mono SemiBold 14px #34D399
  5. "Host Endpoint"    → "203.0.113.102:1080"
                          JetBrains Mono Regular 13px #F8FAFC
  6. "Region"           → "AP-Southeast  🇸🇬" Inter Regular 13px #F8FAFC

  Bottom action bar (auto-layout horizontal, gap 8px, padding 16px):
  • "Run Probe"   — border 1px #334155, corner-radius 6px,
                    padding 12px 16px, Inter SemiBold 12px #F8FAFC
  • "Pause Node"  — border 1px #F59E0B, corner-radius 6px,
                    padding 12px 16px, Inter SemiBold 12px #FBBF24, bg #1A1000
  • "Force Kill"  — border 1px #EF4444, corner-radius 6px,
                    padding 12px 16px, Inter SemiBold 12px #F87171, bg #160B0B

═══════════════════════════════════════════════════════════════
PART 5 — SCREEN 3: TRAFFIC & DOMAIN RULES ENGINE (Tab: Rules)
═══════════════════════════════════════════════════════════════

Frame name: "S3_TrafficRulesEngine"
Background: #0A0D14

▌ SCREEN HEADER:
  Title: "Rules Engine" Inter SemiBold 17px #F8FAFC, centered
  Right: "+ Add Rule" Inter Medium 13px #2563EB

▌ MODE SWITCHER — 2-state segmented control:
  Container: auto-layout horizontal, border 1px #1E2638,
             corner-radius 6px, padding 2px, margin 12px 16px,
             background #0A0D14

  Segment A (ACTIVE state):
  • Fill #1E2638, corner-radius 4px, padding 10px 0,
    width: Fill 50% container
  • Label: "WHITELIST" Inter SemiBold 12px #F8FAFC
  • Sublabel: "Bypass Mode" Inter Regular 10px #94A3B8

  Segment B (INACTIVE state):
  • Fill transparent, corner-radius 4px, padding 10px 0,
    width: Fill 50% container
  • Label: "BLACKLIST" Inter SemiBold 12px #64748B
  • Sublabel: "Block Mode" Inter Regular 10px #64748B

  Mode description line below: "Default policy: ALLOW all unmatched traffic"
  Inter Regular 12px #64748B, margin 4px 16px

▌ FILTER TAB BAR (Quick filter, horizontal scroll):
  Auto-layout horizontal, gap 8px, padding 0 16px, height 36px

  Tabs: "All", "FQDN", "Subdomain/Trie", "Regex", "CIDR"
  Active tab: border-bottom 2px #2563EB, text #2563EB
              Inter Medium 13px
  Inactive tab: text #64748B Inter Regular 13px
  DO NOT add pill background fill to tabs

▌ RULE CARD LIST (vertical scroll):
  Each rule card: auto-layout horizontal, align items center,
  padding 12px 16px, gap 12px, background #111622,
  corner-radius 6px, border 1px #1E2638, margin-bottom 6px,
  height Hug contents (approx 72–76px for 2-line patterns)

  LEFT: auto-layout vertical, gap 4px, flex-grow:
  • Rule type tag: corner-radius 4px, border 1px #334155, padding 2px 6px
    Inter Medium 9px #64748B UPPERCASE (e.g. "REGEX" / "CIDR" / "FQDN")
  • Pattern: JetBrains Mono Regular 13px #F8FAFC (monospace REQUIRED)
    e.g. ^.*\.ads\..*$   or   10.0.0.0/8   or   tracker.example.com

  MIDDLE: auto-layout vertical, gap 4px, align center:
  • Action badge:
    DROP → fill #7F1D1D, border 1px #EF4444, corner-radius 4px,
           padding 3px 8px, "DROP" Inter SemiBold 10px #F87171
    PASS → fill #064E3B, border 1px #10B981, corner-radius 4px,
           padding 3px 8px, "PASS" Inter SemiBold 10px #34D399
  • Hit count: "↯ 1,482" JetBrains Mono Regular 11px #64748B
    (↯ = lightning bolt icon prefix, indicates rule fires)

  RIGHT: TOGGLE SWITCH (same spec as Screen 1 node card)

  Show 5 rule cards:
  Card 1: REGEX  | ^.*\.ads\..*$          | DROP | ↯ 14,823 | ON
  Card 2: REGEX  | ^.*\.tracker\..*$      | DROP | ↯ 7,204  | ON
  Card 3: CIDR   | 10.0.0.0/8             | PASS | ↯ 342    | ON
  Card 4: FQDN   | analytics.example.com  | DROP | ↯ 98     | OFF
  Card 5: CIDR   | 192.168.0.0/16         | PASS | ↯ 21     | ON

  Show "Showing 5 of 23 rules" footer: Inter Regular 12px #64748B,
  center-aligned, padding 8px

═══════════════════════════════════════════════════════════════
PART 6 — SCREEN 4: CRON TIME SCHEDULER (Tab: Schedule)
═══════════════════════════════════════════════════════════════

Frame name: "S4_CronScheduler"
Background: #0A0D14

▌ SCREEN HEADER:
  Title: "Schedule" Inter SemiBold 17px #F8FAFC, centered
  Right: "+ New Task" Inter Medium 13px #2563EB

▌ MANUAL OVERRIDE BANNER (shown when user has manually intervened):
  Full-width, margin 12px 16px, corner-radius 6px,
  background #1A1000, border 1px #F59E0B, padding 10px 16px
  Auto-layout horizontal, space-between, align center

  Left: "⚠ Manual override active" Inter SemiBold 13px #FBBF24
  Sub: "Schedule paused since 08:32 UTC" Inter Regular 11px #94A3B8
  Right: "Resume Schedule" button, border 1px #F59E0B, corner-radius 4px,
         padding 8px 12px, Inter SemiBold 11px #FBBF24

▌ ACTIVE SCHEDULE TIMELINE — Weekly Hour View:
  Card: margin 0 16px, corner-radius 8px, border 1px #1E2638,
        background #111622, padding 12px 16px

  Title row: "THIS WEEK" Inter Medium 11px #64748B UPPERCASE

  7-column × 24-row compact heatmap-style grid:
  • Column headers: "Mo Tu We Th Fr Sa Su"
    Inter Medium 10px #64748B, evenly spaced
  • Row labels: "00h 06h 12h 18h" (only major ticks)
    JetBrains Mono Regular 9px #64748B
  • Active schedule blocks: filled with #1E3A8A (deep blue), corner-radius 2px
    representing work hours Mon–Fri 08:00–18:00 (from cron "0 8 * * 1-5")
  • Non-scheduled cells: fill #1E293B
  • Grid cell size: approximately 32px wide × 8px tall

▌ SCHEDULE CARD LIST:
  Each schedule card: auto-layout vertical, padding 12px 16px, gap 8px,
  background #111622, corner-radius 8px, border 1px #1E2638,
  margin-bottom 8px, margin-horizontal 16px

  ROW 1 — Task name + status badge (auto-layout horizontal, space-between):
  • Task name: Inter SemiBold 14px #F8FAFC (e.g. "Work Hours — Activate")
  • Status badge: "SCHEDULED" fill #064E3B border #10B981 corner-radius 4px
    padding 2px 8px Inter SemiBold 10px #34D399

  ROW 2 — Cron expression:
  • Label: "CRON" Inter Medium 10px #64748B UPPERCASE tracking +0.8px
  • Value: "0 8 * * 1-5" JetBrains Mono Regular 13px #F8FAFC
    (monospace REQUIRED for cron expressions)

  ROW 3 — Timezone + UTC offset:
  • "Asia/Ho_Chi_Minh  |  UTC+7"
    JetBrains Mono Regular 12px #94A3B8

  ROW 4 — Next run + target action:
  • "Next run: 2026-09-16T08:00:00Z" JetBrains Mono Regular 11px #64748B
  • Action badge right-aligned:
    ACTIVATE → fill #064E3B border #10B981, "ACTIVATE" Inter SemiBold 10px #34D399
    PAUSE    → fill #78350F border #F59E0B, "PAUSE" Inter SemiBold 10px #FBBF24

  Show 2 schedule cards:
  Card 1: "Work Hours — Activate" | 0 8 * * 1-5    | Asia/Ho_Chi_Minh UTC+7
          Next: 2026-09-16T08:00:00Z | Action: ACTIVATE
  Card 2: "Off Hours — Pause"     | 0 18 * * 1-5   | Asia/Ho_Chi_Minh UTC+7
          Next: 2026-09-15T18:00:00Z | Action: PAUSE

═══════════════════════════════════════════════════════════════
PART 7 — SCREEN 5: SECURITY & ACCESS TELEMETRY LOGS (Tab: Logs)
═══════════════════════════════════════════════════════════════

Frame name: "S5_SecurityLogs_ZeroPayload"
Background: #0A0D14

▌ SCREEN HEADER:
  Title: "Access Logs" Inter SemiBold 17px #F8FAFC, centered
  Right: "Export" Inter Medium 13px #2563EB

▌ DNS LEAK TEST TOOL BAR:
  Card: margin 12px 16px, corner-radius 6px, border 1px #1E2638,
        background #111622, padding 12px 16px
  Auto-layout horizontal, space-between, align center

  Left zone:
  • "DNS LEAK PROBE" Inter Medium 11px #64748B UPPERCASE
  • Result: "0.0% Leakage  ✓" JetBrains Mono SemiBold 13px #34D399
    (shown after test run)

  Right: "Test DNS Leak" button, border 1px #334155, corner-radius 6px,
         padding 10px 16px, Inter SemiBold 12px #F8FAFC, bg #111622

▌ FILTER BAR:
  Auto-layout horizontal, gap 8px, padding 8px 16px, height 44px,
  overflow scroll horizontal, background #0A0D14

  Filter pills (each: corner-radius 4px, padding 6px 12px,
  border 1px #334155, Inter Medium 11px):
  • "All Requests"   — active: border #2563EB text #2563EB bg #0D1829
  • "200 OK"         — inactive: text #64748B
  • "403 Forbidden"  — inactive: text #64748B
  • "429 Rate Limit" — inactive: text #64748B
  • "SOCKS5 Only"    — inactive: text #64748B
  • "HTTP/CONNECT"   — inactive: text #64748B

▌ LOG STREAM TABLE — Terminal-style dark window:
  Container: margin 0 16px, corner-radius 8px,
             border 1px #1E2638, background #060A10
             (deeper black for terminal feel — closest we go to
             a "terminal window" without using blur or glow)
  Padding: 8px 0 (no horizontal padding, rows self-pad)

  Table column header row:
  Background #0A0D14, border-bottom 1px #1E2638, padding 6px 12px
  Columns (auto-layout horizontal, Inter Medium 9px #64748B UPPERCASE):
  "TIMESTAMP UTC" | "CLIENT IP" | "SNI / TARGET DOMAIN" | "PORT" |
  "↓ BYTES" | "↑ BYTES" | "RTT" | "STATUS"

  Each log row (height 32px, border-bottom 1px #0D1116):
  All text: JetBrains Mono Regular 12px, padding 0 12px
  • TIMESTAMP: #64748B  e.g. 2026-09-15T06:14:22Z
  • CLIENT IP (masked): #94A3B8  e.g. 10.0.●.●
  • SNI DOMAIN: #F8FAFC  e.g. api.github.com
  • PORT: #94A3B8  e.g. 443
  • BYTES ↓: #34D399  e.g. 84.2 KB
  • BYTES ↑: #94A3B8  e.g. 1.2 KB
  • RTT: #FBBF24 if > 80ms else #34D399  e.g. 24ms
  • STATUS badge: "200" → text #34D399 | "403" → text #F87171
                  "429" → text #FBBF24

  Show 8 log rows with realistic varied data:
  Row 1: 2026-09-15T06:14:22Z | 10.0.●.● | api.github.com        | 443 | 84.2 KB | 1.2 KB | 24ms  | 200
  Row 2: 2026-09-15T06:14:20Z | 10.0.●.● | tracker.example.com   | 80  | 0 B     | 0 B    | 2ms   | 403
  Row 3: 2026-09-15T06:14:18Z | 10.0.●.● | cdn.cloudflare.com    | 443 | 1.4 MB  | 12 KB  | 36ms  | 200
  Row 4: 2026-09-15T06:14:15Z | 10.0.●.● | ads.doubleclick.net   | 443 | 0 B     | 0 B    | 1ms   | 403
  Row 5: 2026-09-15T06:14:12Z | 10.0.●.● | update.googleapis.com | 443 | 220 KB  | 4.1 KB | 42ms  | 200
  Row 6: 2026-09-15T06:14:09Z | 10.0.●.● | smtp.sendgrid.net     | 25  | 0 B     | 0 B    | 1ms   | 403
  Row 7: 2026-09-15T06:14:06Z | 10.0.●.● | api.stripe.com        | 443 | 18 KB   | 880 B  | 89ms  | 200
  Row 8: 2026-09-15T06:14:03Z | 10.0.●.● | api.internal.corp     | 443 | 0 B     | 0 B    | 1ms   | 429

  Footer: "Streaming 1,284 requests/session · Zero-Payload Mode Active"
  Inter Regular 11px #64748B, center-aligned, padding 8px

═══════════════════════════════════════════════════════════════
PART 8 — MICROCOPY ENFORCEMENT (SHUORENHUA RULES)
═══════════════════════════════════════════════════════════════

Apply these rules to EVERY text element in EVERY frame:

▌ BUTTON COPY STANDARD (max 2–3 words, imperative verb first):
  Kill Traffic    Switch Node     Add Rule        Run Probe
  Copy URI        Resume Schedule Test DNS Leak   Pause Node
  Force Kill      Export Logs     Disconnect      Connect

▌ ABSOLUTELY FORBIDDEN text patterns (do not generate these):
  ✗ "Have a great day!"
  ✗ "We're sorry for the inconvenience"
  ✗ "It seems like..."
  ✗ "Please note that..."
  ✗ "Connecting you to the world..."
  ✗ "Your privacy matters to us"
  ✗ "Blazing fast" / "Secure and reliable" / "Seamless experience"

▌ STATUS LABELS must be QUANTIFIED, never emotional:
  ✓ "CONNECTED (24ms)"         ✗ "Connected — great signal!"
  ✓ "DEGRADED (Loss 18%)"      ✗ "Connection is a bit slow..."
  ✓ "RECONNECTING (Attempt 2/3)" ✗ "Trying to reconnect..."

▌ ERROR MESSAGES — mandatory 3-part formula:
  Pattern: [WHAT FAILED] · [TECHNICAL CAUSE] · [EXACT REMEDIATION]
  Example:
    "SOCKS5 handshake timeout (3000ms).
     Port 1080 on SG-Node-01 not responding.
     Tap 'Switch Node' or check local network."
  Buttons accompanying errors: max 2 buttons, ≤ 2 words each.

▌ TOAST NOTIFICATIONS: factual only, max 1 line, no emoji clutter:
  ✓ "SG-Node-01 activated · 24ms"
  ✓ "Rule ^.*\.ads\..*$ added · DROP policy applied"
  ✓ "Kill-Switch engaged · All traffic blocked"

═══════════════════════════════════════════════════════════════
PART 9 — COMPONENT SPECIFICATIONS (Reusable Figma Components)
═══════════════════════════════════════════════════════════════

Create these as named Figma components with variants:

1. NodeCard / variants: Active, Degraded, Paused, Error
   (use all specs from Screen 1, Section B)

2. StatusDot / variants: Active (#10B981), Degraded (#F59E0B),
   Paused (#64748B), Error (#EF4444)
   Size: 8px diameter, border 1px darker shade

3. ActionBadge / variants: DROP (red), PASS (green), ACTIVATE (green),
   PAUSE (amber), SCHEDULED (green), OVERRIDE (amber)

4. DataCell / variants: IP-Port, Latency, Throughput, CronExpr, Timestamp
   (all use JetBrains Mono, tabular-nums)

5. KillSwitchButton / variants: Idle (red solid), Pressed (dark red)
   Fixed 48 × 32px, touch target extended to 48 × 48px

6. ToggleSwitch / variants: ON (#10B981 fill), OFF (#334155 fill)

7. ProtectionBadge / variants: Protected (green), Unprotected (red)

8. FilterPill / variants: Active (blue border), Inactive (gray border)

9. LogRow / variants: Status200, Status403, Status429
   (applies JetBrains Mono 12px to all columns)

10. ErrorBanner / structure: red left-border 3px solid #EF4444,
    bg #160B0B, 3-line layout: error title / cause / remediation
    + action buttons row

═══════════════════════════════════════════════════════════════
PART 10 — FIGMA AUTO-LAYOUT & LAYOUT KEYWORDS
═══════════════════════════════════════════════════════════════

Apply these Figma-specific layout properties throughout:

▌ FRAME-LEVEL:
  • All 5 screen frames: Fixed 393 × 852px
  • Auto-layout vertical, Hug contents for inner sections
  • Clip content: ON (prevents overflow)

▌ CARDS & CONTAINERS:
  • Auto-layout: Vertical (stacked rows) or Horizontal (row of items)
  • Sizing: Fill container (width), Hug contents (height)
  • Gap: 8px between sibling elements within card (unless specified)
  • Padding: 12px–16px (see per-section specs)
  • Corner radius: 6px cards, 8px hero/large cards, 4px badges/tags
  • Stroke: 1px inside (not outside, not center)

▌ TEXT NODES:
  • Fixed-width text: use Fixed sizing with text-overflow ellipsis
  • JetBrains Mono text: ALWAYS set Tabular-nums numeric feature ON
  • Truncate long IP strings with ellipsis at 120px max-width

▌ SPACING TOKENS (use consistently):
  space-1: 4px   space-2: 8px   space-3: 12px
  space-4: 16px  space-6: 24px  space-8: 32px

▌ TOUCH TARGETS:
  • Every interactive element: minimum 44 × 44px tap zone
  • Kill-Switch button: 48 × 48px tap zone (padding invisible extension)

═══════════════════════════════════════════════════════════════
FINAL OUTPUT REQUIREMENTS
═══════════════════════════════════════════════════════════════

Generate exactly 5 screen frames + 1 component page:
  Page 1 "Screens": all 5 frames side-by-side, 40px gap between frames
  Page 2 "Components": all 10 reusable components in an 8-column grid

Each frame MUST include:
  ✓ Top Emergency Header (persistent shell)
  ✓ Bottom Navigation Bar (persistent shell, correct active tab highlighted)
  ✓ Realistic sample data (use values from specifications above)
  ✓ No placeholder "Lorem ipsum" text anywhere
  ✓ No stock imagery or decorative illustrations
  ✓ Monospace font for ALL data fields (verify before finishing)
  ✓ All colors from the defined token set only

Quality checks before delivering:
  □ Zero gradient fills used decoratively
  □ Zero diffuse box-shadows (blur > 0)
  □ Zero border-radius > 8px on data cards
  □ Zero button labels longer than 3 words
  □ 100% of IP:Port, latency, throughput, cron, timestamp fields
    use JetBrains Mono with tabular-nums
  □ Status badges show quantified values, not emotional adjectives
  □ Kill-Switch button visible and red (#EF4444) on all 5 screens
  □ All touch targets ≥ 44px minimum in the targeted dimension
```
