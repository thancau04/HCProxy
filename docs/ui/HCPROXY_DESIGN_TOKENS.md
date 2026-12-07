# CProxy Design System Tokens & UI Specifications
> **Source Repository:** `./CProxy/proxy-app`  
> **Target Project:** `CProxy`  
> **Author:** Principal Design Systems Architect & Senior Frontend Engineer  
> **Version:** 1.0.0 (Production Transfer Ready)  
> **Architecture Stack:** Vue 3 + TailwindCSS + Radix Vue (Primitives) + Lucide Icons  

---

## 1. BẢNG DESIGN TOKENS HOÀN CHỈNH (COMPREHENSIVE DESIGN TOKENS)

Toàn bộ hệ thống token dưới đây được trích xuất 100% từ mã nguồn thực tế của `proxy-app` (`theme.css`, `tailwind.config.js`, `ServerInfo.vue`, `ProxyConfig.vue`, `CreateProxy.vue`, `PoolProxyManager.vue`, `AppDashboard.vue`).

### 1.1. Bảng Màu Nền & Bề Mặt (Surfaces & Backgrounds)

| Token Name | Hex / RGBA Code | Tailwind Equivalent | Role & Component Application |
| :--- | :--- | :--- | :--- |
| `color-bg-app` | `#F9FAFB` | `bg-[#F9FAFB]` / `bg-gray-50/50` | Nền canvas toàn ứng dụng (Dashboard, Auth, Pool Manager). |
| `color-bg-app-alt` | `#f8fafc` | `bg-slate-50` (`--bg`) | Nền ứng dụng phụ trợ từ `theme.css`. |
| `color-surface-card` | `#FFFFFF` | `bg-white` | Thẻ chính (Cards), Table containers, Dialogs, Modals. |
| `color-surface-subtle` | `#F3F4F6` | `bg-gray-100` | Badge nền cho IP, pill đếm, input disabled background. |
| `color-surface-hover` | `#F9FAFB` | `hover:bg-gray-50` | Hover trạng thái hàng bảng, hover nút thứ cấp. |
| `color-surface-active` | `#EFF6FF` | `bg-blue-50/50` / `bg-blue-50` | Hàng bảng đang được chọn (Selected Port row), Network active card. |
| `color-terminal-bg` | `#0D1117` | `bg-[#0d1117]` | Khung nền cửa sổ Terminal Console (GitHub Dark canvas). |
| `color-terminal-header`| `#161B22` | `bg-[#161b22]` | Thanh tiêu đề điều khiển Terminal (GitHub Dark surface). |
| `color-terminal-hover` | `#1F242E` | `hover:bg-[#1f242e]` | Trạng thái hover khi thu gọn / mở rộng Terminal header. |
| `color-overlay-backdrop`| `rgba(0, 0, 0, 0.4)` | `bg-black/40` | Lớp phủ mờ (Backdrop overlay) của Radix Dialog Modal. |
| `color-overlay-dark` | `rgba(0, 0, 0, 0.6)` | `bg-black/60` | Lớp phủ tối sâu có `backdrop-blur-sm` cho Terminal AI modal. |

---

### 1.2. Màu Viền & Phân Cách (Borders & Dividers)

| Token Name | Hex / RGBA Code | Tailwind Equivalent | Role & Component Application |
| :--- | :--- | :--- | :--- |
| `color-border-card` | `#E5E7EB` | `border-gray-200` | Đường viền thẻ (Card border), Table outer border, Input border. |
| `color-border-subtle` | `#F1F5F9` | `border-gray-100` / `border-slate-100` | Đường kẻ ngang phân cách tiêu đề, divider giữa các hàng dữ liệu. |
| `color-border-selected`| `#BFDBFE` | `border-blue-200` | Viền highlight khi một proxy hoặc adapter được kích hoạt. |
| `color-border-terminal`| `#1F2937` | `border-gray-800` | Viền bao quanh cửa sổ Terminal Dark. |
| `color-border-terminal-inner` | `rgba(55, 65, 81, 0.5)` | `border-gray-700/50` | Thanh chia nút TXT/JSON và divider bên trong Terminal. |
| `color-border-glass` | `rgba(255, 255, 255, 0.1)` | `border-white/10` | Đường viền siêu mỏng trên nền tối (Terminal tooltip, AI button). |

---

### 1.3. Màu Thương Hiệu & Điểm Nhấn (Brand Accents & Primaries)

| Token Name | Hex Code | Tailwind Equivalent | Role & Component Application |
| :--- | :--- | :--- | :--- |
| `color-primary-blue` | `#2563EB` | `bg-blue-600` / `text-blue-600` | Màu chủ đạo chính: Nút "Create Proxies", Switch, Link, Checkbox. |
| `color-primary-hover`| `#1D4ED8` | `hover:bg-blue-700` | Hover nút bấm Primary. |
| `color-brand-sky` | `#0EA5E9` | `--primary` (`theme.css`) | Màu xanh da trời điểm nhấn trong CSS variables gốc. |
| `color-brand-fb-blue`| `#0866FF` | `text-[#0866FF]` | Icon tròn trong thẻ chỉ số Overview (`#ebf5ff` container). |
| `color-brand-cell-hover`| `#1877F2` | `.ip-port-cell:hover` | Màu xanh tương tác khi di chuột qua ô IP:Port. |
| `color-gradient-start`| `#1E88E5` | `from-blue-600` / `#1E88E5` | Điểm đầu của dải chuyển màu nút & tiêu đề Gradient. |
| `color-gradient-end` | `#42A5F5` | `to-blue-500` / `#42A5F5` | Điểm cuối của dải chuyển màu nút "Create Proxies". |
| `color-ai-purple` | `#9333EA` | `from-purple-600` | Dải màu nút AI Analyze & chẩn đoán Gemini (`#9333ea` -> `#2563eb`). |
| `color-admin-amber` | `#D97706` | `text-amber-600` / `bg-amber-50`| Nút và huy hiệu quản trị viên (Admin Crown badge). |

---

### 1.4. Màu Trạng Thái Hướng Sự Kiện (FSM States: Active, Stopped, Error)

| Token Name | Hex Code | Tailwind Equivalent | Role & Component Application |
| :--- | :--- | :--- | :--- |
| **Active / Running State** | | | |
| `state-active-dot` | `#10B981` | `bg-emerald-500` | Chấm tròn trạng thái đang chạy kèm animation `animate-pulse`. |
| `state-active-text` | `#047857` | `text-emerald-700` | Chữ trạng thái `LIVE` hoặc `Running`. |
| `state-active-bg` | `#ECFDF5` | `bg-emerald-50` | Nền huy hiệu badge trạng thái hoạt động. |
| `state-active-border`| `#A7F3D0` | `border-emerald-200` / `border-emerald-100` | Viền badge trạng thái hoạt động. |
| `state-sparkline-active` | `#10B981` | Stroke `#10b981` | Màu đường nét vẽ Sparkline khi proxy đang hoạt động. |
| **Stopped / Inactive State** | | | |
| `state-stopped-dot` | `#F43F5E` | `bg-rose-500` | Chấm tròn trạng thái proxy đã dừng. |
| `state-stopped-text` | `#BE123C` | `text-rose-700` | Chữ trạng thái `OFF` hoặc `Stopped`. |
| `state-stopped-bg` | `#FFF1F2` | `bg-rose-50` | Nền huy hiệu badge trạng thái tắt. |
| `state-stopped-border` | `#FECDD3` | `border-rose-100` / `border-rose-200` | Viền badge trạng thái tắt. |
| `state-sparkline-idle` | `#9CA3AF` | Stroke `#9ca3af` | Màu đường nét vẽ Sparkline khi proxy tắt hoặc không có tải. |
| **Warning / Degraded State** | | | |
| `state-warn-text` | `#D97706` | `text-amber-600` | Cảnh báo lưu lượng hoặc tài nguyên. |
| `state-warn-bg` | `#FEF3C7` | `bg-amber-100` | Nền cảnh báo. |
| **Console Stream State** | | | |
| `state-console-prompt` | `#4ADE80` | `text-green-400` | Nhãn `root@proxy-PORT:~` trên terminal. |
| `state-console-arrow` | `#22C55E` | `text-green-500` | Ký hiệu prompt mũi tên `➜` trong luồng log. |
| `state-console-stream` | `#3B82F6` | `text-blue-500 animate-pulse` | Nhãn trạng thái `[receiving stream]` đang ghi nhận gói tin. |

---

### 1.5. Màu Chữ & Định Dạng Typography (Typography Tokens)

| Token Name | Hex Code | Tailwind Equivalent | Role & Component Application |
| :--- | :--- | :--- | :--- |
| `text-primary` | `#111827` | `text-gray-900` | Tiêu đề chính H1, H2, giá trị số liệu quan trọng. |
| `text-body` | `#334155` | `text-slate-700` (`--text`) | Nội dung nhãn thông thường, văn bản bảng biểu. |
| `text-secondary` | `#4B5563` | `text-gray-600` | Nhãn phụ, tiêu đề bảng, văn bản bổ trợ. |
| `text-muted` | `#9CA3AF` | `text-gray-400` | Văn bản placeholder, icon phụ, separator `|`. |
| `text-disabled` | `#D1D5DB` | `text-gray-300` | Trạng thái nhàn rỗi "Idle", icon mờ. |
| `text-terminal-out` | `#D1D5DB` | `text-gray-300` | Nội dung văn bản các dòng log trong Terminal Console. |

---

## 2. TYPOGRAPHY, SPACING & HÌNH HỌC (DESIGN SPECIFICATIONS)

### 2.1. Phông Chữ & Quy Chuẩn Số Liệu Mạng
1. **Phông Giao Diện Chung:**
   - Font Family: `'Inter', -apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, sans-serif`
   - Nhập khẩu trực tiếp: `@import url('https://fonts.googleapis.com/css2?family=Inter:wght@300;400;500;600;700&display=swap');`
2. **Phông Số Liệu Kỹ Thuật (Network Metrics):**
   - Áp dụng bắt buộc cho: **IP Address**, **Port**, **IpPort (`127.0.0.1:25000`)**, **Request Count (`reqs`)**, **Access Token**, **Log Output**.
   - Font Family: `'Consolas', 'Fira Code', 'Roboto Mono', monospace`
   - Font Sizing & Weights:
     - Port display: `text-xs font-mono font-bold text-gray-700`
     - IP:Port badge: `text-xs font-mono text-gray-700 bg-gray-100 px-2 py-1 rounded`
     - Sparkline counter: `text-[9px] font-mono font-bold text-green-600 animate-pulse`
     - Status badges: `text-[10px]` hoặc `text-[11px] font-bold uppercase tracking-wider`

### 2.2. Khoảng Cách (Spacing) & Hình Học Bo Góc (Border Radius)
- **Bo Góc Thẻ (Card Radius):**
  - Khung bao ngoài & Card lớn: `rounded-xl` (`12px`)
  - Thẻ thống kê Overview (ServerInfo): `rounded-[26px]`
  - Khung Dialog Modal: `rounded-xl` (`12px`) hoặc `rounded-2xl` (`16px`)
  - Input field & Action Buttons: `rounded-lg` (`8px`) hoặc `rounded-md` (`6px`)
  - Badges trạng thái & Avatar: `rounded-full` (`9999px`)
- **Độ Dày Viền (Borders):**
  - Viền chuẩn: `border` (`1px solid #E5E7EB`)
  - Viền Tab Active: `border-b-2 border-blue-600`
- **Bóng Đổ (Elevation & Shadows):**
  - Thẻ card mặc định: `shadow-sm` (`box-shadow: 0 1px 2px 0 rgb(0 0 0 / 0.05)`)
  - Hover trên card: `hover:shadow-md`
  - Khung Modal & Terminal: `shadow-2xl`
  - Glow điểm nhấn xanh: `shadow-lg shadow-blue-600/20`
  - Phản hồi bấm nút: `active:scale-[0.98]` hoặc `active:scale-95`

### 2.3. Đặc Tả Thuật Toán Biểu Đồ Sparkline (`ActivitySparkline.vue`)
- **ViewBox:** `0 0 300 100` (`preserveAspectRatio="none"`)
- **Chiều cao hiển thị trong bảng:** `w-32 h-8` (128px x 32px)
- **Đường nét (Stroke):** `stroke-width="2"`, `stroke-linecap="round"`, `stroke-linejoin="round"`
- **Làm mượt đường cong (Smoothing Mechanism):** Đường cong **Cubic Bézier** tính điểm kiểm soát trung vị:
  $$\text{midX} = \frac{p_0.x + p_1.x}{2}$$
  $$d += \text{ " C } \text{midX},p_0.y \quad \text{midX},p_1.y \quad p_1.x,p_1.y\text{"}$$
- **Vùng tô gradient (Fill Area):** Nối đường cong xuống trục đáy: `L 300,100 L 0,100 Z` với `linearGradient` độ trong suốt giảm dần từ `0.3` về `0`.
- **Điểm neo Hover (Hover Anchor):** Vòng tròn `r="4" fill="white" :stroke="color" stroke-width="2" class="drop-shadow-md"`.
- **Tooltip Bay (Floating Tooltip):** Nền `bg-gray-900/90 text-white text-[10px] p-1.5 rounded shadow-lg border border-white/10`.

---

## 3. FILE CẤU HÌNH TAILWIND GỢI Ý CHO DỰ ÁN MỚI (`CProxy`)

Sao chép toàn bộ khối cấu hình này vào `tailwind.config.js` của dự án `CProxy` để sử dụng trực tiếp:

```javascript
/** @type {import('tailwindcss').Config} */
export default {
  content: [
    "./index.html",
    "./src/**/*.{vue,js,ts,jsx,tsx}",
  ],
  theme: {
    extend: {
      colors: {
        hc: {
          bg: "#F9FAFB",
          surface: "#FFFFFF",
          border: "#E5E7EB",
          "border-subtle": "#F1F5F9",
          primary: {
            DEFAULT: "#2563EB",
            hover: "#1D4ED8",
            light: "#EFF6FF",
            sky: "#0EA5E9",
          },
          text: {
            primary: "#111827",
            body: "#334155",
            secondary: "#4B5563",
            muted: "#9CA3AF",
          },
          state: {
            live: "#10B981",
            "live-bg": "#ECFDF5",
            "live-border": "#A7F3D0",
            off: "#F43F5E",
            "off-bg": "#FFF1F2",
            "off-border": "#FECDD3",
            warn: "#D97706",
            "warn-bg": "#FEF3C7",
          },
          terminal: {
            bg: "#0D1117",
            header: "#161B22",
            border: "#1F2937",
            hover: "#1F242E",
          }
        }
      },
      fontFamily: {
        sans: ['Inter', '-apple-system', 'BlinkMacSystemFont', 'sans-serif'],
        mono: ['Consolas', 'Fira Code', 'Roboto Mono', 'monospace'],
      },
      borderRadius: {
        card: "12px",
        btn: "8px",
        pill: "9999px",
      }
    },
  },
  plugins: [],
}
```

---

## 4. MẪU COMPONENT THAM CHIẾU ANTI-SLOP (`ProxyNodeCard.vue`)

Thành phần này được thiết kế theo triết lý **High-Density Data Display** (chiều cao cố định $\le 76\text{px}$), giữ nguyên vẹn 100% màu sắc và trải nghiệm gốc, loại bỏ hoàn toàn khoảng trắng thừa:

```html
<template>
  <div 
    :class="[
      'group relative flex items-center justify-between px-4 py-2.5 h-[72px] bg-white rounded-xl border transition-all duration-200 shadow-sm',
      isSelected 
        ? 'border-blue-300 bg-blue-50/30 ring-1 ring-blue-500/20 shadow-md' 
        : 'border-gray-200 hover:border-gray-300 hover:bg-gray-50/50'
    ]"
  >
    <!-- 1. LEFT: Trạng thái & Địa chỉ IP:Port Monospace -->
    <div class="flex items-center gap-3 min-w-[210px]">
      <!-- Live / Off Indicator Badge -->
      <span 
        :class="[
          'inline-flex items-center gap-1.5 px-2 py-0.5 rounded-full text-[10px] font-bold tracking-wider uppercase border shrink-0 select-none',
          proxy.isRunning 
            ? 'bg-emerald-50 text-emerald-700 border-emerald-200' 
            : 'bg-rose-50 text-rose-700 border-rose-200'
        ]"
      >
        <span 
          :class="[
            'w-1.5 h-1.5 rounded-full',
            proxy.isRunning ? 'bg-emerald-500 animate-pulse' : 'bg-rose-500'
          ]"
        ></span>
        {{ proxy.isRunning ? 'LIVE' : 'OFF' }}
      </span>

      <!-- IP:Port with Quick Copy Trigger -->
      <div class="flex flex-col">
        <div 
          @click.stop="copyEndpoint" 
          class="flex items-center gap-1.5 cursor-pointer font-mono font-bold text-sm text-gray-800 hover:text-blue-600 transition-colors w-fit"
          title="Click to copy endpoint"
        >
          <span>{{ proxy.ipPort || `127.0.0.1:${proxy.port}` }}</span>
          <Copy class="h-3 w-3 opacity-0 group-hover:opacity-100 text-gray-400 transition-opacity" />
        </div>
        <div class="flex items-center gap-2 text-[11px] text-gray-400 font-mono">
          <span>Port: {{ proxy.port }}</span>
          <span>•</span>
          <span class="text-gray-500 uppercase">HTTP</span>
        </div>
      </div>
    </div>

    <!-- 2. CENTER: Embedded Sparkline Waveform (Micro-chart) -->
    <div class="hidden sm:flex flex-col items-center justify-center w-36 h-full px-2">
      <div class="w-full h-8 flex items-center justify-center">
        <svg viewBox="0 0 120 32" class="w-full h-full overflow-visible" preserveAspectRatio="none">
          <defs>
            <linearGradient :id="`grad-${proxy.port}`" x1="0" y1="0" x2="0" y2="1">
              <stop offset="0%" :stop-color="proxy.isRunning ? '#10B981' : '#9CA3AF'" stop-opacity="0.35" />
              <stop offset="100%" :stop-color="proxy.isRunning ? '#10B981' : '#9CA3AF'" stop-opacity="0.0" />
            </linearGradient>
          </defs>
          <path :d="sparklineArea" :fill="`url(#grad-${proxy.port})`" />
          <path 
            :d="sparklinePath" 
            fill="none" 
            :stroke="proxy.isRunning ? '#10B981' : '#9CA3AF'" 
            stroke-width="1.75" 
            stroke-linecap="round" 
            stroke-linejoin="round" 
          />
        </svg>
      </div>
      <div class="text-[9px] font-mono mt-0.5">
        <span v-if="proxy.isRunning && (proxy.reqCount || 0) > 0" class="text-emerald-600 font-bold animate-pulse">
          {{ proxy.reqCount }} req/s
        </span>
        <span v-else class="text-gray-300">Idle</span>
      </div>
    </div>

    <!-- 3. RIGHT: Compact Quick Action Toolbar -->
    <div class="flex items-center gap-1 shrink-0">
      <!-- Power Toggle -->
      <button 
        @click.stop="$emit('toggle-power', proxy)" 
        :class="[
          'p-1.5 rounded-lg border transition-all active:scale-90',
          proxy.isRunning 
            ? 'text-rose-600 bg-rose-50/50 border-rose-100 hover:bg-rose-100' 
            : 'text-emerald-600 bg-emerald-50/50 border-emerald-100 hover:bg-emerald-100'
        ]"
        :title="proxy.isRunning ? 'Stop Proxy' : 'Start Proxy'"
      >
        <Power class="h-4 w-4" />
      </button>

      <!-- Terminal Trigger -->
      <button 
        @click.stop="$emit('open-terminal', proxy)" 
        :class="[
          'p-1.5 rounded-lg border transition-all active:scale-90',
          isSelected 
            ? 'text-blue-600 bg-blue-100 border-blue-200' 
            : 'text-gray-500 bg-white border-gray-200 hover:text-blue-600 hover:border-blue-200 hover:bg-blue-50'
        ]"
        title="Open Live Console"
      >
        <TerminalSquare class="h-4 w-4" />
      </button>

      <!-- Configure Trigger -->
      <button 
        @click.stop="$emit('open-config', proxy)" 
        class="p-1.5 rounded-lg border border-gray-200 text-gray-500 hover:text-indigo-600 hover:border-indigo-200 hover:bg-indigo-50 transition-all active:scale-90"
        title="Configure Rules"
      >
        <Settings2 class="h-4 w-4" />
      </button>

      <!-- Delete Trigger -->
      <button 
        @click.stop="$emit('delete-proxy', proxy)" 
        class="p-1.5 rounded-lg border border-transparent text-gray-400 hover:text-rose-600 hover:border-rose-100 hover:bg-rose-50 transition-all active:scale-90"
        title="Delete Instance"
      >
        <Trash2 class="h-4 w-4" />
      </button>
    </div>
  </div>
</template>

<script setup>
import { computed } from 'vue';
import { Power, TerminalSquare, Settings2, Trash2, Copy } from 'lucide-vue-next';

const props = defineProps({
  proxy: {
    type: Object,
    required: true,
    default: () => ({
      port: 25000,
      ipPort: '127.0.0.1:25000',
      isRunning: true,
      reqCount: 14,
      history: [4, 7, 2, 8, 12, 9, 14, 11]
    })
  },
  isSelected: {
    type: Boolean,
    default: false
  }
});

const emit = defineEmits(['toggle-power', 'open-terminal', 'open-config', 'delete-proxy', 'copy']);

const copyEndpoint = () => {
  navigator.clipboard.writeText(props.proxy.ipPort || `127.0.0.1:${props.proxy.port}`);
  emit('copy', props.proxy.ipPort);
};

// --- Sparkline Bézier Path Generator ---
const sparklinePath = computed(() => {
  const data = props.proxy.history?.length ? props.proxy.history : [0, 0, 0, 0, 0];
  const max = Math.max(...data, 5);
  const w = 120;
  const h = 32;
  const pad = 3;

  const pts = data.map((val, i) => ({
    x: (i / (data.length - 1)) * w,
    y: (h - pad) - (val / max) * (h - pad * 2)
  }));

  let d = `M ${pts[0].x},${pts[0].y}`;
  for (let i = 0; i < pts.length - 1; i++) {
    const midX = (pts[i].x + pts[i + 1].x) / 2;
    d += ` C ${midX},${pts[i].y} ${midX},${pts[i + 1].y} ${pts[i + 1].x},${pts[i + 1].y}`;
  }
  return d;
});

const sparklineArea = computed(() => `${sparklinePath.value} L 120,32 L 0,32 Z`);
</script>
```

---

## 4. MASTER PROMPT CHO FIGMA MAKE (1:1 UI FIDELITY)

Sao chép đoạn văn bản tiếng Anh sau đây và dán trực tiếp vào **Figma Make** hoặc công cụ tạo UI tự động để sinh ra giao diện đồng nhất 100% với dự án cũ:

```text
Design an ultra-clean, high-density enterprise Proxy Infrastructure Management Dashboard named "CProxy" in Figma using a light modern technical theme. 

Color Palette Specification:
- App Background: #F9FAFB (Cool Gray 50)
- Surface / Card Background: #FFFFFF (Pure White)
- Card Borders: #E5E7EB (Gray 200, 1px solid)
- Subtle Dividers: #F1F5F9 (Slate 100)
- Primary Brand Blue: #2563EB (Blue 600) with hover #1D4ED8 (Blue 700)
- Brand Accent Sky: #0EA5E9
- Metric Icon Container: #EBF5FF with icon #0866FF (Facebook Blue)
- Terminal Console: #0D1117 with top control bar #161B22 and border #1F2937
- FSM Active State: Badge background #ECFDF5, text #047857, border #A7F3D0, pulse dot #10B981, sparkline stroke #10B981
- FSM Stopped State: Badge background #FFF1F2, text #BE123C, border #FECDD3, dot #F43F5E, sparkline stroke #9CA3AF

Typography:
- System sans-serif: 'Inter' (Weights: 400, 500, 600, 700)
- Technical metrics: 'Consolas' or 'Fira Code' Monospace for all IP addresses, Ports (e.g. 127.0.0.1:25000), Tokens, Bytes, and Terminal log streams.

Layout & Geometry:
- Compact High-Density Proxy Node Cards: Max height 72px, border-radius 12px, border 1px solid #E5E7EB, shadow-sm. Left side displays active/stopped pill badge and monospace IP:Port with copy icon; center contains a smooth 32px height Bézier sparkline with emerald gradient fill; right side has compact icon action buttons (Power toggle, Terminal icon, Settings icon, Trash icon) with 8px radius.
- Top Header: Height 56px, background #FFFFFF, border-bottom 1px solid #E5E7EB, logo "CProxy" with bold "HC" in #111827 and "Proxy" in #2563EB.
- Stat Overview Grid: 4 columns of cards with 26px radius, #EBF5FF circular icon badges, bold 16px metric numbers, and uppercase 11px gray labels.
- Terminal Window: Sleek dark window with root@proxy-PORT:~ prompt in #4ADE80, stream indicator in pulsing #3B82F6, log timestamps in muted #9CA3AF.
```
