# 📐 CPROXY — FULL UI/UX BLUEPRINT & COMPONENT MAP
### Bản Đặc Tả Sao Chép Giao Diện 1:1 (v1.0)

> **Nguồn gốc**: Reverse-engineered từ `proxy-app/src/` (dự án CProxy)
> **Mục tiêu**: Tái hiện nguyên bản toàn bộ giao diện sang dự án CProxy
> **Ngày lập**: 2026-09-26

---

## 📚 MỤC LỤC

1. [Công Nghệ & Phụ Thuộc](#1-công-nghệ--phụ-thuộc)
2. [Hệ Thống Thiết Kế & Design Tokens](#2-hệ-thống-thiết-kế--design-tokens)
3. [Bản Đồ Routing & Luồng Điều Hướng](#3-bản-đồ-routing--luồng-điều-hướng)
4. [Màn Hình 1: UserLogin.vue](#4-màn-hình-1-userloginvue)
5. [Màn Hình 2: UserRegister.vue](#5-màn-hình-2-userregistervue)
6. [Màn Hình 3: AppDashboard.vue](#6-màn-hình-3-appdashboardvue)
7. [Component: ServerInfo.vue (1052 dòng)](#7-component-serverinfovue)
8. [Component: ActivitySparkline.vue](#8-component-activitysparklinevue)
9. [Màn Hình 4: PoolProxyManager.vue](#9-màn-hình-4-poolproxymanagervue)
10. [Component: ProxyConfig.vue (592 dòng)](#10-component-proxyconfigvue)
11. [Component: CreateProxy.vue](#11-component-createproxyvue)
12. [Màn Hình 5: AdminConfig.vue](#12-màn-hình-5-adminconfigvue)
13. [Component: AISecurityHelp.vue](#13-component-aisecurityhelpvue)
14. [Bảng Tổng Hợp Icon Lucide](#14-bảng-tổng-hợp-icon-lucide)
15. [Hệ Thống Animation & Keyframes](#15-hệ-thống-animation--keyframes)

---

## 1. Công Nghệ & Phụ Thuộc

| Layer | Package | Version |
|---|---|---|
| **Framework** | Vue 3 (Composition API, `<script setup>`) | ^3.4.0 |
| **Router** | vue-router | ^4.3.0 |
| **State** | Pinia | ^2.1.0 |
| **CSS Framework** | TailwindCSS | ^3.4.3 |
| **UI Primitives** | Radix Vue (Dialog, Toast, Accordion, Tabs, Tooltip, Label) | ^1.9.0 |
| **Icons** | lucide-vue-next | ^0.344.0 |
| **HTTP** | axios | ^1.6.0 |
| **Utility** | clsx, tailwind-merge | ^2.x |
| **Build** | Vite | ^5.2.0 |
| **Font** | Inter (Google Fonts) — 300/400/500/600/700 | — |

---

## 2. Hệ Thống Thiết Kế & Design Tokens

### 2.1 Tailwind Config (`tailwind.config.js`)

```js
theme: {
  extend: {
    colors: {
      border: "hsl(var(--border))",       // CSS variable
      input: "hsl(var(--input))",         // CSS variable
      background: "hsl(var(--background))",
      foreground: "hsl(var(--foreground))",
      primary: {
        DEFAULT: "#2563EB",              // Blue-600
        foreground: "#FFFFFF",
      },
    },
  },
}
```

### 2.2 CSS Variables (`main.css`)

```css
:root {
  --background: 0 0% 100%;           /* White */
  --foreground: 222.2 84% 4.9%;      /* Near-black */
  --border: 214.3 31.8% 91.4%;       /* Gray-200 */
  --input: 214.3 31.8% 91.4%;        /* Same as border */
}
```

### 2.3 Theme CSS Variables (`theme.css`)

| Variable | Hex | Dùng Cho |
|---|---|---|
| `--primary` | `#0ea5e9` | Sky Blue — primary brand |
| `--primary-dark` | `#0284c7` | Hover state |
| `--bg` | `#f8fafc` | Page background |
| `--surface` | `#ffffff` | Card/Surface |
| `--border` | `#e2e8f0` | Border chung |
| `--text` | `#334155` | Body text |
| `--text-light` | `#64748b` | Secondary text |
| `--danger` | `#ef4444` | Errors |
| `--success` | `#22c55e` | Success states |
| `--radius` | `10px` | Default border-radius |
| `--shadow-sm` | `0 1px 3px rgba(0,0,0,0.03)` | Subtle card shadow |
| `--transition` | `all 0.2s ease-in-out` | Global transition |

### 2.4 Bảng Màu Tailwind Thường Dùng

| Ngữ Cảnh | Class | Hex Tham Chiếu |
|---|---|---|
| Page BG | `bg-[#F9FAFB]` / `bg-gray-50/50` | #F9FAFB |
| Card BG | `bg-white` | #FFFFFF |
| Primary Button | `bg-blue-600` | #2563EB |
| Primary Hover | `hover:bg-blue-700` | #1D4ED8 |
| Danger BG | `bg-red-600` | #DC2626 |
| Success Badge BG | `bg-emerald-50` / `bg-green-50` | #ECFDF5 / #F0FDF4 |
| Success Badge Text | `text-emerald-700` / `text-green-700` | #047857 / #15803D |
| Success Badge Border | `border-emerald-100` / `border-green-200` | #D1FAE5 / #BBF7D0 |
| Error Badge BG | `bg-rose-50` / `bg-red-50` | #FFF1F2 / #FEF2F2 |
| Error Badge Text | `text-rose-700` / `text-red-700` | #BE123C / #B91C1C |
| Terminal BG | `bg-[#0d1117]` | #0D1117 |
| Terminal Header | `bg-[#161b22]` | #161B22 |
| Admin Amber | `text-amber-600`, `hover:bg-amber-50` | #D97706 |

### 2.5 Typography

```
Font: 'Inter', sans-serif
Base Font Size: 13.5px (set via theme.css)
Monospace: 'Consolas', monospace (IP/port cells)
Font Mono (TW): font-mono (logs, port numbers, tokens)
```

---

## 3. Bản Đồ Routing & Luồng Điều Hướng

```
┌─────────────────────────────────────────────────────────┐
│                      ROUTE MAP                          │
├──────────────┬──────────────────┬────────────────────────┤
│ Path         │ View             │ Meta                   │
├──────────────┼──────────────────┼────────────────────────┤
│ /            │ → redirect /login│                        │
│ /login       │ UserLogin.vue    │ —                      │
│ /register    │ UserRegister.vue │ —                      │
│ /dashboard   │ AppDashboard.vue │ requiresAuth           │
│ /proxy-pool  │ PoolProxy        │ requiresAuth           │
│  -manager    │  Manager.vue     │                        │
│ /admin       │ AdminConfig.vue  │ requiresAuth,          │
│              │                  │ requiresAdmin          │
│ /*           │ → redirect       │                        │
│              │   /dashboard     │                        │
└──────────────┴──────────────────┴────────────────────────┘
```

**Navigation Guard Logic:**
1. Token không tồn tại + route `requiresAuth` → redirect `/login`
2. Đã đăng nhập + vào `/login` hoặc `/register` → redirect `/dashboard`
3. Route `requiresAdmin` → Gọi `GET /user/validate` → check `isAdmin` / `role === 'admin'`

---

## 4. Màn Hình 1: UserLogin.vue

### 4.1 ASCII Wireframe

```
┌──────────────────────────────────────────────────────┐
│                 bg-gray-50/50  min-h-screen          │
│        ┌───────────────────────────────────┐         │
│        │ max-w-[400px] rounded-xl p-10     │         │
│        │ border border-gray-200 bg-white   │         │
│        │ shadow-xl shadow-gray-200/50      │         │
│        │                                   │         │
│        │  ┌──────────────┐                 │         │
│        │  │ h-12 w-12    │  ← bg-blue-600  │         │
│        │  │ rounded-xl   │    User icon    │         │
│        │  │ shadow-lg    │    h-6 w-6      │         │
│        │  └──────────────┘    text-white   │         │
│        │                                   │         │
│        │  "Welcome back!"                  │         │
│        │   text-2xl font-bold              │         │
│        │  "Sign in to your dashboard"      │         │
│        │   text-sm text-gray-500           │         │
│        │                                   │         │
│        │  ┌─[User]──────────────────────┐  │         │
│        │  │ Username                    │  │         │
│        │  │ Enter your username         │  │         │
│        │  └─────────────────────────────┘  │         │
│        │                                   │         │
│        │  Password         Forgot password?│         │
│        │  ┌─[Lock]──────────────────────┐  │         │
│        │  │ ••••••••                    │  │         │
│        │  └─────────────────────────────┘  │         │
│        │                                   │         │
│        │  ┌─────────────────────────────┐  │         │
│        │  │      [Sign In]              │  │         │
│        │  │  bg-blue-600 h-10 w-full    │  │         │
│        │  └─────────────────────────────┘  │         │
│        │                                   │         │
│        │  Don't have an account?           │         │
│        │  Create an account ← link blue   │         │
│        └───────────────────────────────────┘         │
│                                                      │
│    ┌──Toast (bottom-right)─────────────────┐         │
│    │ [✓/✗] Title │ Description             │         │
│    └───────────────────────────────────────┘         │
└──────────────────────────────────────────────────────┘
```

### 4.2 Chi Tiết Thành Phần

| Phần Tử | Tailwind Classes | Ghi Chú |
|---|---|---|
| **Container** | `flex min-h-screen items-center justify-center bg-gray-50/50 px-4 py-12 sm:px-6 lg:px-8` | Căn giữa theo 2 trục |
| **Card** | `w-full max-w-[400px] space-y-8 rounded-xl border border-gray-200 bg-white p-10 shadow-xl shadow-gray-200/50` | Shadow có màu xám nhạt |
| **Icon Container** | `mx-auto flex h-12 w-12 items-center justify-center rounded-xl bg-blue-600 shadow-lg shadow-blue-600/20` | Shadow xanh 20% opacity |
| **Title** | `mt-6 text-2xl font-bold tracking-tight text-gray-900` | — |
| **Subtitle** | `mt-2 text-sm text-gray-500` | — |
| **Label** | `text-sm font-medium leading-none text-gray-700` | Radix `<Label>` |
| **Input** | `flex h-10 w-full rounded-md border border-input bg-transparent px-3 py-2 pl-9 text-sm shadow-sm transition-colors focus-visible:ring-2 focus-visible:ring-blue-600` | Icon prefix `pl-9` |
| **Input Error** | `border-red-500 focus-visible:ring-red-500` | Dynamic binding |
| **Error Text** | `text-[0.8rem] font-medium text-red-500` | — |
| **Submit Button** | `inline-flex h-10 w-full items-center justify-center rounded-md bg-blue-600 px-4 py-2 text-sm font-medium text-white shadow hover:bg-blue-700 active:scale-[0.98]` | Press animation |
| **Footer Link** | `font-semibold text-blue-600 hover:text-blue-500 hover:underline underline-offset-4` | — |

### 4.3 Icons Sử Dụng

| Icon | Vị Trí | Size |
|---|---|---|
| `User` | Icon ô input Username + Header logo | `h-4 w-4` / `h-6 w-6` |
| `Lock` | Icon ô input Password | `h-4 w-4` |
| `Loader2` | Spinner khi loading submit | `h-4 w-4 animate-spin` |
| `CheckCircle2` | Toast success | `h-5 w-5 text-green-600` |
| `AlertCircle` | Toast error | `h-5 w-5 text-red-600` |

### 4.4 Toast

```
Position: fixed bottom-0 right-0
Width: w-[390px] max-w-[100vw]
Padding viewport: --viewport-padding: 25px
Animation:
  open → slideIn (translateX 100% → 0)
  closed → hide (opacity 1 → 0)
  swipe → swipeOut
```

---

## 5. Màn Hình 2: UserRegister.vue

> Cấu trúc gần **100% giống Login** với các khác biệt:

| Khác Biệt | Chi Tiết |
|---|---|
| **Header Icon** | `UserPlus` thay vì `User` |
| **Title** | "Join us today!" |
| **Subtitle** | "Create your account to get started" |
| **Form Fields** | 3 trường: Username, Password, Confirm Password |
| **Confirm Password Icon** | `LockKeyhole` (`h-4 w-4 text-gray-400`) |
| **Placeholder Username** | "Choose a username" |
| **Placeholder Password** | "At least 6 characters" |
| **Placeholder Confirm** | "Re-enter your password" |
| **Submit Text** | "Sign Up" / "Creating Account..." |
| **Footer Link** | "Already have an account? Sign in" → `/login` |

### Icons Bổ Sung

| Icon | Vị Trí |
|---|---|
| `UserPlus` | Header card (`h-6 w-6 text-white`) |
| `LockKeyhole` | Input Confirm Password prefix |

---

## 6. Màn Hình 3: AppDashboard.vue

### 6.1 ASCII Wireframe

```
┌──────────────────────────────────────────────────────────────┐
│ HEADER (sticky top-0 z-40 h-14 bg-white border-b)           │
│ ┌────────────────────────────────────────────────────────────┐│
│ │ [CProxy logo]          [Interface] [Admin] │ [Avatar ▾] ││
│ │  text-lg font-bold       Network    Crown   │ User menu  ││
│ └────────────────────────────────────────────────────────────┘│
│                                                              │
│ MAIN (flex-1 p-4 sm:p-6 max-w-[1920px] mx-auto)             │
│ ┌────────────────────────────────────────────────────────────┐│
│ │              <ServerInfo />  (Embedded Component)         ││
│ │                                                            ││
│ │  ┌──────────┐ ┌──────────┐ ┌──────────┐ ┌──────────┐      ││
│ │  │ System   │ │Connect-  │ │Instances │ │Activity  │      ││
│ │  │ hostname │ │ ivity IP │ │  count   │ │  Live    │      ││
│ │  └──────────┘ └──────────┘ └──────────┘ └──────────┘      ││
│ │                                                            ││
│ │  ┌──────────────────────────────────────────────────────┐  ││
│ │  │  Proxy Instances Monitor  [Proxy Pool] [Refresh]    │  ││
│ │  ├──────────────────────────────────────────────────────┤  ││
│ │  │ Port │ Binding Address │ Protocol │ Status │ Activity│  ││
│ │  │ 8080 │ 1.2.3.4:8080   │ HTTP     │ ● Live │ ~~▲~~  │  ││
│ │  │ ...  │ ...             │ ...      │ ...    │ ...    │  ││
│ │  └──────────────────────────────────────────────────────┘  ││
│ └────────────────────────────────────────────────────────────┘│
│                                                              │
│ ┌─ MODAL: Profile Dialog (max-w-[320px]) ─────────────┐     │
│ │ [User] username / ● role     [X]                     │     │
│ │ Access Token: [code] [Copy]                          │     │
│ │ [Sign out]                                           │     │
│ └──────────────────────────────────────────────────────┘     │
│                                                              │
│ ┌─ MODAL: Network Interface (max-w-[420px]) ──────────┐     │
│ │ Title + IP Badge                                     │     │
│ │ [Cable] eth0 / 192.168.1.1   [✓]                    │     │
│ │ [Cable] wlan0 / 10.0.0.1                             │     │
│ │ [Cancel]                     [Apply]                 │     │
│ └──────────────────────────────────────────────────────┘     │
└──────────────────────────────────────────────────────────────┘
```

### 6.2 Header Bar Chi Tiết

| Phần | Classes | Nội Dung |
|---|---|---|
| **Container** | `sticky top-0 z-40 w-full bg-white border-b border-gray-200 h-14 flex-none` | — |
| **Inner** | `h-full px-4 sm:px-6 flex items-center justify-between max-w-[1920px] mx-auto` | — |
| **Logo** | `text-lg font-bold tracking-tight text-gray-900` | "48**Proxy**" (`<span class="text-blue-600">Proxy</span>`) |
| **Interface Btn** | `flex items-center gap-2 px-3 py-1.5 rounded-md text-sm font-medium text-gray-600 hover:bg-gray-100 hover:text-gray-900 transition-all active:scale-95` | Icon: `Network h-4 w-4` |
| **Admin Btn** | `flex items-center gap-2 px-3 py-1.5 rounded-md text-sm font-medium text-amber-600 hover:bg-amber-50 transition-all active:scale-95` | Icon: `Crown h-4 w-4`, v-if="isAdmin" |
| **Divider** | `h-5 w-px bg-gray-200 mx-2 hidden sm:block` | Vertical line |
| **Avatar Btn** | `flex items-center gap-2 pl-1 pr-1 sm:pr-3 py-1 rounded-full hover:bg-gray-100 border border-transparent hover:border-gray-200 active:scale-95` | — |
| **Avatar Circle** | `h-7 w-7 rounded-full bg-blue-100 flex items-center justify-center text-xs font-bold text-blue-700 ring-2 ring-white shadow-sm` | First char of username |
| **Username** | `hidden sm:block text-sm font-medium text-gray-700 max-w-[100px] truncate` | — |
| **Chevron** | `ChevronDown h-3 w-3 text-gray-400 hidden sm:block` | — |

### 6.3 Profile Dialog

| Phần | Classes |
|---|---|
| **Overlay** | `fixed inset-0 z-50 bg-black/40 transition-opacity duration-300` |
| **Content** | `fixed left-1/2 top-1/2 z-50 w-[90%] max-w-[320px] -translate-x-1/2 -translate-y-1/2 bg-white p-0 shadow-2xl rounded-xl border border-gray-100` |
| **Header Section** | `p-5 border-b border-gray-100 bg-gray-50/50 rounded-t-xl` |
| **User Icon Box** | `h-10 w-10 rounded-full bg-white border border-gray-200 text-blue-600 shadow-sm` → `User h-5 w-5` |
| **Role Dot** | `w-1.5 h-1.5 rounded-full` → admin: `bg-amber-500` / standard: `bg-green-500` |
| **Token Label** | `text-[10px] font-bold text-gray-400 uppercase tracking-wider` |
| **Token Code** | `bg-gray-50 border border-gray-200 rounded px-2.5 py-1.5 text-xs text-gray-600 font-mono truncate select-all` |
| **Copy Btn** | `p-1.5 text-gray-400 hover:text-blue-600 hover:bg-blue-50 rounded border border-transparent hover:border-blue-100 active:scale-90` → `Copy h-3.5 w-3.5` |
| **Logout Btn** | `w-full rounded-md bg-white border border-gray-200 px-4 py-2 text-sm font-medium text-gray-700 hover:bg-red-50 hover:text-red-600 hover:border-red-100 shadow-sm active:scale-[0.98]` → `LogOut h-4 w-4` |
| **Footer** | `p-3 bg-gray-50 border-t border-gray-100 rounded-b-xl` |

### 6.4 Network Interface Dialog

| Phần | Classes |
|---|---|
| **Content** | `w-[95%] max-w-[420px] rounded-xl border border-gray-200 overflow-hidden` |
| **Title** | `text-base font-bold text-gray-900` — "Network Interface" |
| **IP Badge** | `px-2 py-1 rounded bg-blue-50 text-blue-700 text-[10px] font-mono font-bold border border-blue-100` |
| **Loading Spinner** | `Loader2 h-6 w-6 animate-spin mb-2 text-blue-600` |
| **Interface Item (Selected)** | `bg-blue-50 border-blue-200 z-10 shadow-sm` |
| **Interface Item (Default)** | `bg-white border-transparent hover:border-gray-200 hover:bg-gray-50 text-gray-600` |
| **Interface Icon Box (Selected)** | `bg-blue-600 border-blue-600 text-white` → `Cable h-4 w-4` |
| **Interface Icon Box (Default)** | `bg-gray-100 border-gray-200 text-gray-500` |
| **Check Mark** | `Check h-4 w-4 text-blue-600` |
| **Cancel Button** | `px-4 py-2 text-xs font-semibold text-gray-600 hover:text-gray-900 hover:bg-gray-50 rounded` |
| **Apply Button** | `px-6 py-2 text-xs font-semibold text-white bg-blue-600 rounded hover:bg-blue-700 disabled:opacity-50 shadow-sm active:scale-95` |

### 6.5 Toast (AppDashboard)

```
Position: fixed bottom-6 right-6 z-[100]
Card: bg-white rounded border border-gray-200 shadow-xl p-4 flex items-center gap-3 max-w-sm
Animation: transition-all duration-300 ease-[cubic-bezier(0.16,1,0.3,1)]
  open → translate-y-0 opacity-100 scale-100
  closed → translate-y-4 opacity-0 scale-95

Success Icon: p-1 rounded-full bg-green-100 text-green-600 → CheckCircle2 h-4 w-4
Error Icon: p-1 rounded-full bg-red-100 text-red-600 → AlertCircle h-4 w-4
Title: font-semibold text-gray-900 text-sm
Description: text-gray-500 text-xs mt-0.5
```

---

## 7. Component: ServerInfo.vue

### 7.1 Responsive Strategy

| Viewport | Hiển Thị |
|---|---|
| **Mobile** (`block md:hidden`) | Accordion (Radix `AccordionRoot`, type="single", collapsible) |
| **Desktop** (`hidden md:block`) | Tabs (Radix `TabsRoot`, default-value="info") |

### 7.2 Mobile — Accordion Layout

```
┌──────────────────────────────────────────┐
│ "Start enjoying"                         │
│  text-3xl font-bold gradient text        │
│  animate-shine (overlay sweep effect)    │
│ "Experiment with the 3 opening cards"    │
│  text-sm text-gray-500                   │
│                                          │
│ ┌─ Accordion Item: About Proxy ────────┐ │
│ │ [Server icon ● blue] About Proxy     │ │
│ │ Introduction            [ChevronDown]│ │
│ ├──────────────────────────────────────┤ │
│ │ Welcome to our Proxy Server! ...     │ │
│ └──────────────────────────────────────┘ │
│                                          │
│ ┌─ Accordion Item: Contact ────────────┐ │
│ │ [Contact icon ● blue] Contact        │ │
│ │ Get in touch            [ChevronDown]│ │
│ ├──────────────────────────────────────┤ │
│ │ [Facebook] /thancau.c12                  │ │
│ │ [MessageCircle] 0365 434 168          │ │
│ │ [Mail] dangthancau@gmail.com       │ │
│ └──────────────────────────────────────┘ │
│                                          │
│ ┌─ Accordion Item: Server Info ────────┐ │
│ │ [Info ● blue] Server Info [3 Active] │ │
│ │ Details & Statistics    [ChevronDown]│ │
│ ├──────────────────────────────────────┤ │
│ │ Host: <hostname>                     │ │
│ │ IP:   <ip-address> (monospace)       │ │
│ │ ── Proxies ──                        │ │
│ │ Port 8080 | 1.2.3.4:8080  ~~~ ON    │ │
│ │ Port 8081 | 1.2.3.4:8081  ~~~ OFF   │ │
│ └──────────────────────────────────────┘ │
│                                          │
│      [🚀 Proxy Pool Manager]             │
│       gradient button, shadow-lg         │
└──────────────────────────────────────────┘
```

**Accordion Item Styles:**
```
Item:    group rounded-xl border border-gray-200 bg-white shadow-sm overflow-hidden
Trigger: flex flex-1 items-center justify-between px-6 py-4 hover:bg-gray-50
Icon:    h-10 w-10 rounded-full bg-blue-600 text-white shadow-blue-200 shadow-md
Chevron: h-4 w-4 text-gray-400 group-data-[state=open]:rotate-180 duration-300
Content: overflow-hidden data-[state=open]:animate-slideDown data-[state=closed]:animate-slideUp
```

**Active Badge (Accordion Header):**
```
inline-flex items-center rounded-full bg-green-50 px-2 py-0.5 text-xs font-medium text-green-700 border border-green-200
Icon: Check h-3 w-3 mr-1
```

### 7.3 Desktop — Tabs Layout

**Tab Bar:**
```
TabsList: flex border-b border-gray-200 w-full
TabsTrigger: flex items-center gap-2 px-6 py-3 text-sm font-medium text-gray-500
             border-b-2 border-transparent hover:text-blue-600
             data-[state=active]:text-blue-600 data-[state=active]:border-blue-600
```

Tabs: `Overview` | `About us` | `Contact`

### 7.4 Overview Tab — Stat Cards (grid-cols-4 gap-4)

```
┌──────────────┐ ┌──────────────┐ ┌──────────────┐ ┌──────────────┐
│ ● System     │ │ ● Connect.   │ │ ● Instances  │ │ ● Activity   │
│ icon circle  │ │ icon circle  │ │ icon circle  │ │ icon circle  │ ← clickable
│              │ │              │ │              │ │  "Online"    │
│ hostname     │ │ 192.168.x.x  │ │ 5            │ │ Live Monitor │
│ "Hostname"   │ │ "Public IP"  │ │ "Active Port"│ │ "Traffic"    │
└──────────────┘ └──────────────┘ └──────────────┘ └──────────────┘
```

**Card Classes:**
```
group bg-white p-4 rounded-[26px] border border-gray-200/60 shadow-sm transition-all duration-200
Clickable: cursor-pointer hover:bg-gray-50 active:scale-95
Icon Circle: w-9 h-9 rounded-full bg-[#ebf5ff] text-[#0866FF]
SVG: w-4 h-4 stroke-width-2.2
Label: text-[11px] font-bold text-gray-500 uppercase tracking-tight
Value: text-[16px] font-bold text-gray-900 truncate leading-tight
Sub-label: text-[12px] text-gray-500 mt-1 font-normal
```

### 7.5 Proxy Instances Monitor Table

**Table Container:**
```
bg-white rounded-xl border border-gray-200 shadow-sm overflow-hidden flex flex-col
Header: px-6 py-4 border-b border-gray-200 bg-gray-50/50 flex justify-between
Max-height: max-h-[500px] overflow-y-auto
```

**Header Buttons:**

| Button | Classes | Icon |
|---|---|---|
| **Proxy Pool** | `flex items-center gap-2 px-3 py-1.5 rounded-md text-xs font-medium text-gray-600 bg-white border border-gray-200 hover:text-blue-600 hover:border-blue-200 active:scale-95` | `Rocket h-3.5 w-3.5` with hover transform |
| **Refresh Data** | Same as above + `disabled:opacity-50` | `RotateCw h-3.5 w-3.5` (animate-spin when loading, group-hover:rotate-180) |

**Table Columns:**

| # | Column | Align | Width | Font | Classes |
|---|---|---|---|---|---|
| 1 | Port | Left | 150px | `font-mono font-bold text-gray-700` | `px-6 py-3` |
| 2 | Binding Address | Left | auto | `font-mono text-gray-600 text-xs` | Inner: `bg-gray-100 px-2 py-1 rounded text-gray-700` |
| 3 | Protocol | Left | auto | `text-xs text-gray-500` | Static "HTTP" |
| 4 | Status | Left | auto | — | Badge component |
| 5 | Activity (5s) | Center | 160px | — | `<ActivitySparkline>` + request count |

**Status Badge:**
```
Running: inline-flex items-center gap-1.5 px-2.5 py-0.5 rounded-full text-[11px] font-bold border
         bg-green-50 text-green-700 border-green-200
         Dot: w-1.5 h-1.5 rounded-full bg-green-500
         Text: "Running"

Stopped: bg-red-50 text-red-700 border-red-200
         Dot: bg-red-500
         Text: "Stopped"
```

**Empty State:** `Ghost h-8 w-8 mb-2 mx-auto opacity-50` → "No active proxies found."

**Activity Cell:**
```
<ActivitySparkline :data="p.activityHistory" :color="p.IsRunning ? '#10b981' : '#9ca3af'" class="w-32 h-8" />
Request Count (running): text-[9px] text-green-600 font-mono mt-0.5 animate-pulse
Idle: text-[9px] text-gray-300 font-mono mt-0.5
```

### 7.6 System Activity Dialog

```
Overlay:  fixed inset-0 z-[60] bg-black/40 backdrop-blur-sm
Content:  z-[60] w-[95%] max-w-xl rounded-xl shadow-2xl
Header:   px-5 py-4 border-b border-gray-100 bg-orange-50/30
Icon Box: p-2 bg-orange-100 text-orange-600 rounded-lg shadow-sm border border-orange-200
          → Activity h-5 w-5
Title:    "System Activity" text-sm font-bold text-gray-900
Subtitle: "Aggregating Traffic" + green animate-pulse dot

Chart Area: h-64 w-full border border-gray-200 rounded-xl bg-gray-50 shadow-inner
Grid:       6 cols x 4 rows, border-r border-t border-gray-200/50
Chart:      <ActivitySparkline :data="systemActivityData" color="#f97316" />

Stats Grid: grid-cols-3 gap-4
  Card: bg-gray-50 p-3 rounded-lg border border-gray-100 text-center
  Label: text-[10px] text-gray-400 uppercase font-bold tracking-wider
  Value: text-lg font-bold text-gray-900 / text-orange-600 / text-green-600
```

---

## 8. Component: ActivitySparkline.vue

### 8.1 SVG Configuration

```
ViewBox:     0 0 300 100
Aspect:      preserveAspectRatio="none"
Padding Y:   10px (top + bottom)
Curve Style: Cubic Bezier (smooth)
```

### 8.2 Visual Anatomy

```
┌──────────────────────────────────────────────────┐
│  Gradient Fill (linearGradient vertical)         │
│    top: stop-color=<color> stop-opacity=0.3      │
│    bot: stop-color=<color> stop-opacity=0        │
│                                                  │
│    ~~~~~~~~~~~\                                  │
│  /            \ ← stroke: <color> width=2        │
│ /              \     linecap=round               │
│/                \                                │
│                  --- ← Area fill below curve     │
│                                                  │
│   ● ← Hover cursor (r=4 fill=white stroke=color)│
│   ┌─ Tooltip ──────────────────┐                 │
│   │ 5 reqs | 14:32             │                 │
│   │ example.com                │  ← if domain    │
│   └────────────────────────────┘                 │
└──────────────────────────────────────────────────┘
```

### 8.3 Tooltip Styles

```
absolute z-[9999] bg-gray-900/90 text-white text-[10px] p-1.5 rounded shadow-lg
pointer-events-none whitespace-nowrap border border-white/10
transform: translate(-50%, -130%)

Value: text-green-400 font-mono font-bold
Separator: text-gray-400 font-thin "|"
Time: text-gray-300
Domain: text-gray-200 mt-0.5 max-w-[150px] truncate border-t border-white/10 pt-0.5
Arrow: border-4 border-transparent border-t-gray-900/90
```

### 8.4 Props

| Prop | Type | Default |
|---|---|---|
| `data` | `Array<{value, domain?, clientIP?, method?, timestamp?}>` | `[]` |
| `color` | `String` | `'#10b981'` (emerald-500) |

---

## 9. Màn Hình 4: PoolProxyManager.vue

### 9.1 ASCII Wireframe

```
┌──────────────────────────────────────────────────────────────────┐
│                    bg-[#F9FAFB] min-h-screen                     │
│ ┌─ SIDEBAR ─────────┐ ┌─ MAIN CONTENT ────────────────────────┐ │
│ │ w-80 bg-white      │ │ flex-1 p-4 md:p-8                    │ │
│ │ border-r           │ │ max-w-6xl mx-auto                    │ │
│ │ p-6 sticky top-0   │ │                                      │ │
│ │                    │ │  ┌─ <ProxyConfig /> ──────────────┐  │ │
│ │ [← Back] arrow     │ │  │ (Bảng proxy + Terminal)        │  │ │
│ │                    │ │  │ (Xem Section 10)               │  │ │
│ │ "Proxy manager"    │ │  └────────────────────────────────┘  │ │
│ │  gradient text     │ │                                      │ │
│ │  from-gray-700     │ │                                      │ │
│ │  to-blue-600       │ │                                      │ │
│ │ "Manage & Monitor" │ │                                      │ │
│ │                    │ │                                      │ │
│ │ ┌──────────────┐   │ │                                      │ │
│ │ │ Create       │   │ │                                      │ │
│ │ │ Proxies      │   │ │                                      │ │
│ │ │ bg-blue-600  │   │ │                                      │ │
│ │ │ rounded-xl   │   │ │                                      │ │
│ │ │ shadow-md    │   │ │                                      │ │
│ │ │ UPPERCASE    │   │ │                                      │ │
│ │ └──────────────┘   │ │                                      │ │
│ └────────────────────┘ └──────────────────────────────────────┘ │
└──────────────────────────────────────────────────────────────────┘
```

### 9.2 Sidebar Details

| Phần | Classes |
|---|---|
| **Container** | `w-full md:w-80 bg-white border-r border-gray-200 flex-none p-6 space-y-8 h-auto md:h-screen sticky top-0 z-10` |
| **Back Button** | `p-2 hover:bg-gray-100 rounded-full text-gray-600 active:scale-95` → `ArrowLeft h-5 w-5` |
| **Title** | `text-2xl font-bold bg-gradient-to-r from-gray-700 to-blue-600 bg-clip-text text-transparent` |
| **Subtitle** | `text-sm text-gray-500 mt-1 font-medium` |
| **Create Button** | `w-full flex items-center justify-center gap-2 bg-blue-600 hover:bg-blue-700 text-white py-3 px-4 rounded-xl shadow-md font-bold text-sm uppercase tracking-wide active:scale-[0.98]` → `PlusCircle h-5 w-5` |

### 9.3 Create Dialog (Modal)

```
Content: w-[95%] max-w-[600px] rounded-2xl shadow-2xl border border-gray-100
Header: px-6 py-4 border-b border-gray-100
  Icon: Settings2 h-5 w-5 text-gray-600
  Title: "New Instance" text-base font-bold text-gray-800
  Close: p-1.5 hover:bg-gray-200 rounded-lg text-gray-400 → X h-5 w-5
Body: <CreateProxy /> component embedded
```

### 9.4 Terminal / AI Monitor Dialog

```
Content: w-[95%] max-w-[900px] h-[85vh] rounded-xl flex flex-col overflow-hidden

Header: px-5 py-3 border-b border-gray-200 bg-white
  Terminal Icon: p-2 bg-gray-900 text-green-400 rounded-md → TerminalSquare h-5 w-5
  Title: "System Monitor: Port <port>" text-base font-bold
  Live Indicator: animate-ping green dot + "Live Connection" text-[10px] font-mono uppercase

Body: flex-1 flex flex-col md:flex-row

  LEFT PANEL (Terminal):
    bg-[#0d1117] border-r border-gray-800 min-h-[300px]
    Top Bar: bg-[#161b22] border-b border-gray-800
      Label: "Console Output" text-[10px] font-bold text-gray-400 uppercase
      Icon: FileCode2 h-3 w-3
      Refresh: RefreshCw h-3.5 w-3.5 (animate-spin when loading)
    Log Area: p-4 font-mono text-xs space-y-1.5
      Line: flex gap-3 hover:bg-white/5 p-0.5 rounded
        Line#: text-gray-600 shrink-0 w-8 text-right
        Arrow: text-green-500 "➜"
        Text: text-gray-300 group-hover:text-white

  RIGHT PANEL (AI):
    w-full md:w-80 bg-gray-50 border-l border-gray-200
    Header: px-4 py-3 border-b bg-white
      Icon: Bot h-4 w-4 text-purple-600
      Label: "AI Diagnosis" text-xs font-bold uppercase
      Badge: "GEMINI 2.0" px-2 py-0.5 bg-purple-100 text-purple-700 text-[10px] font-bold
    Button: bg-gradient-to-r from-purple-600 to-blue-600 text-xs font-bold uppercase
      Icon: Sparkles h-4 w-4 / Loader2 h-4 w-4 animate-spin
    Insight Card: p-3 bg-white border border-purple-100 rounded-lg shadow-sm
      Header: Zap h-3.5 w-3.5 fill-current text-purple-700
    Empty State: Fingerprint h-12 w-12 text-gray-300
```

---

## 10. Component: ProxyConfig.vue

### 10.1 Layout Tổng Quan

```
┌──────────────────────────────────────────────────────────┐
│ space-y-6 max-w-7xl pb-10                                │
│                                                          │
│ ┌─ PROXY TABLE CARD ─────────────────────────────────┐   │
│ │ bg-white rounded-xl shadow-sm border border-gray-200│   │
│ │ Header: "My Proxies" + blue pulse dot + Refresh     │   │
│ │ ┌─ TABLE ──────────────────────────────────────────┐│   │
│ │ │ #  │ Endpoint     │ State  │ Controls            ││   │
│ │ │ 1  │ 1.2.3.4:8080 │ ● LIVE │ ⏻ 📺 ⚙️ 🗑️        ││   │
│ │ │ 2  │ 1.2.3.4:8081 │ ○ OFF  │ ⏻ 📺 ⚙️ 🗑️        ││   │
│ │ └──────────────────────────────────────────────────┘│   │
│ └────────────────────────────────────────────────────────┘│
│                                                          │
│ ┌─ TERMINAL PANEL ───────────────────────────────────┐   │
│ │ rounded-xl bg-[#0d1117] shadow-2xl border-gray-800 │   │
│ │ Header: bg-[#161b22]                               │   │
│ │   root@proxy-8080:~ | 14:32:05                     │   │
│ │   [TXT|JSON] [Eraser] [AI ANALYZE] [▾ toggle]      │   │
│ │ ┌─ Log Output ───────────────────────────────────┐ │   │
│ │ │ 14:32:01 | GET https://example.com → 200       │ │   │
│ │ │ 14:32:03 | POST https://api.test.io → 403     │ │   │
│ │ └───────────────────────────────────────────────┘ │   │
│ └────────────────────────────────────────────────────────┘│
└──────────────────────────────────────────────────────────┘
```

### 10.2 Proxy Table Details

**Header Bar:**
```
px-4 py-3 sm:px-6 border-b border-gray-100 bg-gray-50/50
Blue dot: h-2 w-2 rounded-full bg-blue-500 animate-pulse
Title: "My Proxies" text-sm font-bold text-gray-800 uppercase tracking-wide
Refresh: p-2 text-gray-500 hover:text-blue-600 hover:bg-blue-50 rounded-lg → RefreshCw h-4 w-4
```

**Table Columns:**

| # | Header | Width | Classes |
|---|---|---|---|
| 1 | `#` | `w-14` | `text-center text-xs font-mono text-gray-400` |
| 2 | `Endpoint` | auto | `font-mono text-sm text-gray-700 hover:text-blue-600` + `Copy h-3 w-3` on hover |
| 3 | `State` | `w-28` center | Badge (see below) |
| 4 | `Controls` | `w-40` center | 4 icon buttons |

**State Badge (ProxyConfig version):**
```
Running: bg-emerald-50 text-emerald-700 border-emerald-100 text-[11px] font-bold
         Dot: bg-emerald-500 animate-[pulse_3s_infinite]
         Text: "LIVE"
Stopped: bg-rose-50 text-rose-700 border-rose-100
         Dot: bg-rose-500
         Text: "OFF"
```

### 10.3 Control Buttons (với Tooltip)

| # | Icon | Size | Default Color | Hover Color | Hover BG | Tooltip | Action |
|---|---|---|---|---|---|---|---|
| 1 | `Power` | `h-4 w-4` | Running: `text-rose-500`, Stopped: `text-emerald-500` | — | `hover:bg-rose-50` / `hover:bg-emerald-50` | "Shutdown" / "Boot Up" | `toggleProxyStatus()` |
| 2 | `TerminalSquare` | `h-4 w-4` | `text-gray-400` (active: `text-blue-600 bg-blue-100`) | `text-blue-600` | `hover:bg-blue-50` | "Open Terminal" | `selectProxyForLogs()` |
| 3 | `Settings2` | `h-4 w-4` | `text-gray-400` | `text-indigo-600` | `hover:bg-indigo-50` | "Configure" | `openConfigDialog()` |
| 4 | `Trash2` | `h-4 w-4` | `text-gray-300` | `text-rose-600` | `hover:bg-rose-50` | "Delete" | `openDeleteDialog()` |

**Tooltip Style:** `bg-gray-900 text-white text-xs px-2 py-1 rounded shadow-lg`

### 10.4 Terminal Panel

```
Container: rounded-xl shadow-2xl border border-gray-800 bg-[#0d1117]
           h-[500px] when open, h-auto when closed

Header Bar: px-4 py-2.5 bg-[#161b22] border-b border-gray-800
            cursor-pointer hover:bg-[#1f242e] select-none

  Prompt: Terminal h-3 w-3 → "root@proxy-<port>:~" text-green-400 font-mono
  Clock:  text-gray-400 font-mono
  Stream: "[receiving stream]" text-blue-500 animate-pulse text-[9px] uppercase

  View Toggle: bg-gray-800/80 rounded p-0.5 border border-gray-700/50
    Active:  bg-gray-600 text-white shadow-sm
    Idle:    text-gray-400 hover:text-gray-200
    Labels:  "TXT" | "JSON" — text-[10px] font-medium

  Eraser:   text-gray-400 hover:text-rose-400 hover:bg-gray-800 → Eraser h-3.5 w-3.5
  AI Btn:   bg-gradient-to-r from-blue-600 to-indigo-600 text-[10px] font-bold
            rounded-md shadow-lg shadow-blue-500/20 border border-white/10
            → Bot h-3 w-3 + "AI ANALYZE"
  Chevron:  ChevronDown h-4 w-4 rotate-180 when open

Log Area: p-4 overflow-y-auto font-mono text-xs leading-relaxed bg-[#0d1117]
  Empty: MousePointerClick h-6 w-6 in p-3 rounded-full bg-gray-800/30 border border-gray-700/50
  Waiting: "→" text-green-500, "~" text-blue-400, "Session started at..."

  Text Mode: TransitionGroup name="log-list"
    Line: flex gap-3 break-all hover:bg-white/5 py-0.5 rounded
      Time: text-gray-500 w-[65px] text-right text-[10px] opacity-60
      Sep:  text-gray-700 font-thin "|"
      Msg:  color by content (error→red-400, warn→yellow-400, success→emerald-400, request→blue-300, default→gray-300)

  JSON Mode: pre text-[10px] text-yellow-100/90 bg-gray-800/40 p-3 rounded-lg
             border border-white/5 shadow-inner
```

### 10.5 Config Dialog (ProxyConfig)

```
Overlay: z-[60] bg-black/60 backdrop-blur-sm
Content: z-[60] w-[95vw] sm:w-full max-w-lg rounded-xl max-h-[90vh] flex flex-col

Header: px-5 py-4 border-b border-gray-100
  Title: "CONFIG / Port <port>" text-sm font-bold uppercase
  Close: hover:bg-gray-100 p-1.5 rounded-full → X h-4 w-4

Form: p-5 bg-gray-50/50 grid grid-cols-1 sm:grid-cols-2 gap-4
  Labels: text-[10px] font-bold text-gray-500 uppercase
  Inputs: px-3 py-2 border border-gray-200 rounded text-sm focus:border-blue-500

  Fields:
  ┌───────────────┬──────────────────┐
  │ Port (disabled)│ Bandwidth (MB)  │
  ├───────────────┼──────────────────┤
  │ Start Time    │ End Time         │
  ├───────────────┴──────────────────┤
  │ Forward Proxy (full width)       │
  │ placeholder: "192.168.1.1:8080"  │
  ├──────────────────────────────────┤
  │ Whitelist Domains (textarea 3)   │
  ├──────────────────────────────────┤
  │ BlackList Domains (textarea 3)   │
  └──────────────────────────────────┘

Footer: p-4 border-t bg-white flex justify-end gap-3
  Cancel: text-sm font-medium text-gray-600 hover:text-gray-900
  Save:   px-6 py-2 bg-blue-600 hover:bg-blue-700 text-white text-sm font-bold rounded-lg shadow-sm
```

### 10.6 Delete Confirmation Dialog

```
Content: w-[90vw] max-w-[400px] rounded-xl p-0

Body: p-6 text-center
  Icon: h-12 w-12 rounded-full bg-red-100 → AlertCircle h-6 w-6 text-red-600
  Title: "Delete Proxy?" text-lg font-bold
  Port: font-mono font-bold text-gray-700
  Warning: "This action cannot be undone."

Footer: flex gap-3 p-4 bg-gray-50/50 border-t
  Cancel: flex-1 bg-transparent border border-gray-300
  Delete: flex-1 bg-red-600 hover:bg-red-700 text-white font-bold
```

---

## 11. Component: CreateProxy.vue

### 11.1 ASCII Wireframe

```
┌──────────────────────────────────────────────────┐
│ bg-white rounded-xl shadow-sm border p-6         │
│                                                  │
│ ADD PORTS (label uppercase text-xs font-bold)     │
│ ┌──[Network]────────────────────────┐ ┌───┐      │
│ │ Enter ports (e.g., 4562 or ...)   │ │ + │      │
│ └────────────────────────────────────┘ └───┘      │
│ Warning: Port error message (if any)             │
│                                                  │
│ Suggested available ports:                       │
│ [#1024] [#1025] [#1026] [#1027] [#1028]          │
│  bg-blue-50 text-blue-700 border-blue-100        │
│  font-mono                                       │
│                                                  │
│ Selected ports (3)               Clear all       │
│ ┌──────────────────────────────────────────┐     │
│ │ bg-gray-50 rounded-lg border p-3         │     │
│ │ [● 1024 x] [● 1025 x] [● 1026 x]       │     │
│ │  rounded-full bg-white border shadow-sm  │     │
│ └──────────────────────────────────────────┘     │
│                                                  │
│ ┌──────────────────────────────────────────┐     │
│ │  [✓ Create Proxies]                      │     │
│ │  bg-gradient-to-r from-blue-600          │     │
│ │  to-blue-500 w-full rounded-lg           │     │
│ │  font-bold shadow-md                     │     │
│ └──────────────────────────────────────────┘     │
└──────────────────────────────────────────────────┘
```

### 11.2 Chi Tiết Thành Phần

| Phần | Classes |
|---|---|
| **Port Input** | `pl-10 pr-3 py-2.5 border border-gray-200 rounded-lg text-sm focus:border-blue-500 focus:ring-1 focus:ring-blue-500` |
| **Input Icon** | `Network h-4 w-4 text-gray-400` (absolute left pl-3) |
| **Add Button** | `bg-blue-600 hover:bg-blue-700 text-white p-2.5 rounded-lg shadow-sm active:scale-95` → `Plus h-5 w-5` |
| **Error** | `text-xs text-red-500 font-medium` + `AlertCircle h-3 w-3` |
| **Suggested Port** | `px-2.5 py-1 rounded-md bg-blue-50 text-blue-700 border border-blue-100 text-xs font-mono font-medium hover:bg-blue-100 active:scale-95` → `Hash h-3 w-3 opacity-50` |
| **Selected Port Chip** | `px-3 py-1.5 rounded-full bg-white border border-gray-200 text-gray-700 text-sm font-mono shadow-sm` + green dot `w-1.5 h-1.5 rounded-full bg-green-500` |
| **Remove Chip** | `p-0.5 text-gray-400 hover:text-red-500 hover:bg-red-50 rounded-full` → `X h-3 w-3` |
| **Create Button** | `w-full py-3 rounded-lg text-sm font-bold text-white shadow-md bg-gradient-to-r from-blue-600 to-blue-500 hover:from-blue-700 hover:to-blue-600 active:scale-[0.98]` |
| **Create Icon** | Loading: `Loader2 h-4 w-4 animate-spin` / Ready: `CheckCircle2 h-4 w-4` |

---

## 12. Màn Hình 5: AdminConfig.vue

### 12.1 ASCII Wireframe

```
┌──────────────────────────────────────────────────────────────────┐
│ min-h-screen bg-gray-50/50 p-4 sm:p-6 lg:p-8                    │
│ max-w-7xl grid grid-cols-1 lg:grid-cols-12 gap-6                │
│                                                                  │
│ ┌─ LEFT SIDEBAR ──────┐ ┌─ RIGHT CONTENT (col-span-9) ────────┐│
│ │ lg:col-span-3        │ │                                      ││
│ │                      │ │ ┌─ PROXY TABLE CARD ──────────────┐  ││
│ │ [← Back]             │ │ │ h-[650px] relative overflow     │  ││
│ │ "Proxy Manager"      │ │ │                                  │  ││
│ │ "Bulk operations"    │ │ │ HEADER (normal / selection mode) │  ││
│ │                      │ │ │                                  │  ││
│ │ ┌─ Actions Card ───┐ │ │ │  ☐ │ # │ Endpoint │ Owner │     │  ││
│ │ │ [ShieldCheck]     │ │ │ │    │   │          │       │ St  │  ││
│ │ │ Actions           │ │ │ │  ☑ │ 1 │ 1.2.3:80 │ [U]   │ ●  │  ││
│ │ │                   │ │ │ │  ☐ │ 2 │ 1.2.3:81 │ [A]   │ ○  │  ││
│ │ │ [Single Proxy]    │ │ │ │                                  │  ││
│ │ │  bg-blue-600      │ │ │ └──────────────────────────────────┘  ││
│ │ │                   │ │ │                                      ││
│ │ │ [Batch Create]    │ │ │ ┌─ TERMINAL (if selected) ────────┐  ││
│ │ │  bg-white border  │ │ │ │ bg-[#0d1117] rounded-xl h-[250]│  ││
│ │ │  Layers icon      │ │ │ │ root@proxy-<port>:~             │  ││
│ │ └───────────────────┘ │ │ │ [Refresh] [Eraser] [X]          │  ││
│ │                      │ │ │ Logs...                          │  ││
│ └──────────────────────┘ │ └──────────────────────────────────┘  ││
│                          └──────────────────────────────────────┘│
└──────────────────────────────────────────────────────────────────┘
```

### 12.2 Sidebar Details

| Phần | Classes |
|---|---|
| **Back** | `inline-flex items-center text-sm text-gray-500 hover:text-gray-900 group` → `ArrowLeft h-4 w-4 group-hover:-translate-x-1` |
| **Title** | `text-2xl font-bold tracking-tight text-gray-900` — "Proxy Manager" |
| **Subtitle** | `text-sm text-gray-500` — "Bulk operations & configuration" |
| **Actions Card** | `bg-white rounded-xl border border-gray-200 shadow-sm p-4 space-y-3` |
| **Actions Icon** | `p-2 bg-blue-50 rounded-lg` → `ShieldCheck h-6 w-6 text-blue-600` |
| **Single Proxy Btn** | `h-10 bg-blue-600 text-white font-bold rounded-lg shadow-sm hover:bg-blue-700 active:scale-[0.98]` → `Plus h-4 w-4` |
| **Batch Create Btn** | `h-10 bg-white border border-gray-200 text-gray-700 font-bold rounded-lg shadow-sm hover:bg-gray-50 hover:text-blue-600 active:scale-[0.98]` → `Layers h-4 w-4` |

### 12.3 Proxy Table (Admin version — with checkbox + owner)

**Normal Header:**
```
px-6 py-4 border-b border-gray-100 bg-white
Green dot: h-2 w-2 rounded-full bg-green-500 animate-pulse
Title: "All Proxies" font-bold text-gray-900 text-sm uppercase tracking-wide
Refresh: p-2 text-gray-400 hover:text-blue-600 hover:bg-blue-50 → RefreshCw h-4 w-4
```

**Selection Mode Header:**
```
px-6 py-3 border-b border-blue-100 bg-blue-50/80
Badge: "3 selected" bg-blue-600 text-white text-xs font-bold px-2 py-0.5 rounded-md
Clear: text-xs text-blue-600 hover:underline

Bulk Action Buttons (with Tooltips):
  Start All:  p-2 bg-white border border-blue-200 text-emerald-600 hover:bg-emerald-50 → Play h-4 w-4
  Stop All:   p-2 bg-white border border-blue-200 text-rose-600 hover:bg-rose-50 → Square h-4 w-4 fill-current
  Config All: p-2 bg-white border border-blue-200 text-indigo-600 hover:bg-indigo-50 → Settings2 h-4 w-4
  Delete All: p-2 bg-white border border-blue-200 text-red-600 hover:bg-red-50 → Trash2 h-4 w-4
```

**Bulk Loading Overlay:**
```
absolute inset-0 z-30 bg-white/50 backdrop-blur-[1px]
Pill: bg-white shadow-xl rounded-full px-4 py-2 border border-gray-100
  Loader2 h-5 w-5 text-blue-600 animate-spin
  "Processing N items..." text-sm font-medium text-gray-700
```

**Table Columns (Admin):**

| # | Column | Width | Special |
|---|---|---|---|
| 0 | Checkbox | `w-[40px]` | `h-4 w-4 rounded border-gray-300 text-blue-600 focus:ring-blue-500` |
| 1 | `#` | `w-[60px]` | `text-center font-mono text-xs text-gray-400` |
| 2 | Endpoint | auto | Click-to-copy with `Copy h-3 w-3` hover reveal |
| 3 | Owner | auto | Avatar circle `h-6 w-6 rounded-full bg-gradient-to-br from-blue-100 to-indigo-100 text-blue-600 text-[10px] font-bold ring-1 ring-white shadow-sm` + name `text-gray-600 font-medium truncate max-w-[100px]` |
| 4 | Status | center | Same badge as ProxyConfig |
| 5 | Actions | right | `TerminalSquare` + `Settings2` (2 buttons only) |

### 12.4 Terminal Panel (Admin)

```
Container: rounded-xl border border-gray-800 bg-[#0d1117] shadow-2xl
Header: bg-[#161b22] border-b border-gray-800
  Prompt: Terminal h-3 w-3, "root@proxy-<port>:~" text-green-400
  Buttons: RefreshCw, Eraser, X (h-3.5 w-3.5 each)
Log Area: p-4 h-[250px] overflow-y-auto font-mono text-xs text-gray-300
  Empty: Activity h-5 w-5 + "Waiting for traffic..."
```

### 12.5 Config Dialog (Admin — Single/Bulk)

```
Content: w-[90vw] max-w-lg rounded-xl max-h-[85vh] flex flex-col
Header: px-6 py-4 border-b
  Title: "Configure Proxy" / "Configure N Proxies" text-lg font-bold
  Close: text-gray-400 hover:text-gray-600 p-1 rounded-full → X h-5 w-5

Bulk Info Banner: p-3 bg-blue-50 text-blue-700 rounded-lg text-xs
  Icon: Info h-4 w-4

Form: p-6 space-y-5
  Labels: Radix <Label> text-xs font-bold text-gray-500 uppercase
  Inputs: h-10 rounded-lg border border-gray-300 shadow-sm
          focus:border-blue-500 focus:ring-2 focus:ring-blue-100

  Layout:
  ┌ Port (single only, disabled) ────────────────────┐
  ┌───────────────┬──────────────────┐
  │ Bandwidth     │ Upstream Proxy   │ grid-cols-2
  ├───────────────┼──────────────────┤
  │ Start Time    │ End Time         │ grid-cols-2
  ├───────────────┼──────────────────┤
  │ Allowed       │ Blocked          │ grid-cols-2
  │ Domains       │ Domains          │ textarea rows=3
  └───────────────┴──────────────────┘

Footer: px-6 py-4 border-t bg-gray-50/50
  Cancel: px-4 py-2 text-gray-700 bg-white border border-gray-300 rounded-lg
  Save:   px-6 py-2 bg-blue-600 text-white font-bold rounded-lg
          Bulk: "Update All" / Single: "Save Changes"
```

### 12.6 Create Dialog (Admin — Single/Batch)

```
Content: w-[90vw] max-w-sm rounded-xl
Header: px-6 py-4 border-b
  Title: "New Proxy" / "Batch Create" text-lg font-bold
Form: p-6 space-y-5
  Start Port: input type=number, min=1 max=65535
  Quantity (batch only): input type=number, min=1 max=100
    Preview: "Will create ports from X to Y" text-[10px] text-gray-500
  Assign to User: <select> dropdown
Footer: flex justify-end gap-3 pt-2
```

### 12.7 Delete Confirmation (Admin — Bulk)

```
Same structure as ProxyConfig delete dialog.
Content: "Permanently delete N selected proxies?"
Buttons: "Cancel" / "Delete All" bg-red-600
```

---

## 13. Component: AISecurityHelp.vue

### 13.1 Overview

```
Dialog: z-[70] w-[95%] max-w-[800px] max-h-[85vh] rounded-xl flex flex-col
Overlay: bg-black/40 backdrop-blur-[2px]

Header: border-b bg-gray-50/50 px-6 py-4
  Icon: ShieldAlert h-6 w-6 (color dynamic by threat level)
  Title: "AI Security Analysis" text-lg font-bold
  Description: "Target: Port <port>" text-xs font-mono

States:
  Loading: Bot h-10 w-10 text-blue-600 animate-pulse with ping ring
  Error: AlertOctagon h-8 w-8 text-red-500 in bg-red-50 ring-4 ring-red-50/50
  Result: Threat Level bar + Accordion sections

Threat Level Bar:
  bg-gray-100 h-3 rounded-full overflow-hidden
  Progress: dynamic width% + color by level
  Labels: "Safe" <-> "Critical" text-[10px] uppercase tracking-widest

Accordion Sections (Radix AccordionRoot, type="single", collapsible):
  Each section has icon + title + collapsible content
```

---

## 14. Bảng Tổng Hợp Icon Lucide

| Icon Name | Screens/Components Used | Typical Size |
|---|---|---|
| `Activity` | ServerInfo, AdminConfig | `h-5 w-5` |
| `AlertCircle` | Dashboard, PoolProxy, ProxyConfig, CreateProxy, AdminConfig, Login, Register | `h-4~6 w-4~6` |
| `AlertOctagon` | AISecurityHelp | `h-8 w-8` |
| `ArrowLeft` | PoolProxyManager, AdminConfig | `h-4~5 w-4~5` |
| `Bot` | PoolProxy, ProxyConfig, AISecurityHelp | `h-3~10 w-3~10` |
| `Cable` | Dashboard (Network Dialog) | `h-4 w-4` |
| `Check` | Dashboard, ServerInfo | `h-3~4 w-3~4` |
| `CheckCircle2` | Dashboard, PoolProxy, ProxyConfig, Login, Register, CreateProxy | `h-4~5 w-4~5` |
| `ChevronDown` | Dashboard, ServerInfo, ProxyConfig | `h-3~4 w-3~4` |
| `Contact` | ServerInfo (mobile) | `h-5 w-5` |
| `Copy` | Dashboard, ProxyConfig, AdminConfig | `h-3~3.5 w-3~3.5` |
| `Crown` | Dashboard (Admin button) | `h-4 w-4` |
| `Eraser` | ProxyConfig, AdminConfig | `h-3.5 w-3.5` |
| `Facebook` | ServerInfo | `h-5 w-5` |
| `FileCode2` | PoolProxyManager | `h-3 w-3` |
| `Fingerprint` | PoolProxyManager (AI empty) | `h-12 w-12` |
| `Ghost` | ServerInfo (empty table) | `h-8 w-8` |
| `Hash` | CreateProxy (suggested ports) | `h-3 w-3` |
| `Info` | ServerInfo, AdminConfig | `h-4~5 w-4~5` |
| `Layers` | AdminConfig (Batch Create) | `h-4 w-4` |
| `Loader2` | All screens | `h-4~5 w-4~5 animate-spin` |
| `Lock` | Login, Register | `h-4 w-4` |
| `LockKeyhole` | Register | `h-4 w-4` |
| `LogOut` | Dashboard | `h-4 w-4` |
| `Mail` | ServerInfo | `h-5 w-5` |
| `MessageCircle` | ServerInfo | `h-5 w-5` |
| `MousePointerClick` | ProxyConfig (terminal empty) | `h-6 w-6` |
| `Network` | Dashboard, ServerInfo, CreateProxy | `h-4 w-4` |
| `Play` | AdminConfig (Bulk Start) | `h-4 w-4` |
| `Plus` | AdminConfig, CreateProxy | `h-4~5 w-4~5` |
| `PlusCircle` | PoolProxyManager | `h-5 w-5` |
| `Power` | ProxyConfig | `h-4 w-4` |
| `Radio` | ServerInfo (mobile) | `h-4 w-4` |
| `RefreshCw` | PoolProxy, ProxyConfig, AdminConfig, ServerInfo | `h-3.5~4 w-3.5~4` |
| `Rocket` | ServerInfo | `h-3.5~4 w-3.5~4` |
| `RotateCw` | ServerInfo | `h-3.5 w-3.5` |
| `Server` | ServerInfo | `h-4~5 w-4~5` |
| `Settings2` | PoolProxy, ProxyConfig, AdminConfig | `h-4~5 w-4~5` |
| `ShieldAlert` | AISecurityHelp | `h-6 w-6` |
| `ShieldCheck` | AdminConfig | `h-6 w-6` |
| `Sparkles` | PoolProxyManager (AI) | `h-4 w-4` |
| `Square` | AdminConfig (Bulk Stop) | `h-4 w-4 fill-current` |
| `Terminal` | ProxyConfig, AdminConfig | `h-3 w-3` |
| `TerminalSquare` | PoolProxy, ProxyConfig, AdminConfig | `h-4~5 w-4~5` |
| `Trash2` | ProxyConfig, AdminConfig | `h-4 w-4` |
| `User` | Dashboard, Login, Register | `h-4~6 w-4~6` |
| `UserPlus` | Register | `h-6 w-6` |
| `X` | All Dialogs | `h-4~5 w-4~5` |
| `Zap` | PoolProxyManager (AI Insight) | `h-3.5 w-3.5 fill-current` |

---

## 15. Hệ Thống Animation & Keyframes

### 15.1 Global Animations

| Name | Keyframes | Duration | Easing | Dùng Ở |
|---|---|---|---|---|
| `fadeIn` | `opacity: 0 → 1` (+ translateY 5px → 0 in some) | 200-300ms | ease-out | Dialog overlays, Tab content, AI results |
| `fadeOut` | `opacity: 1 → 0` | 200ms | ease-in | Dialog close |
| `scaleIn` | `opacity: 0, scale(0.95-0.96) → 1, scale(1)` + translate(-50%,-50%) | 200-300ms | `cubic-bezier(0.16, 1, 0.3, 1)` | Modal content appear |
| `scaleOut` | `opacity: 1, scale(1) → 0, scale(0.95)` | 200ms | same bezier | Modal content close |
| `slideIn` | `translateX(100%) → translateX(0)` | — | — | Toast (Login/Register) |
| `hide` | `opacity: 1 → 0` | — | — | Toast dismiss |
| `swipeOut` | `translateX(swipe-end-x) → translateX(100%)` | — | — | Toast swipe |
| `slideDown` | `height: 0 → var(--radix-accordion-content-height)` | 300ms | `cubic-bezier(0.87, 0, 0.13, 1)` | Accordion open |
| `slideUp` | `height: content-height → 0` | 300ms | same | Accordion close |
| `shine` | `translateX(-100%) → translateX(200%)` with skewX(-20deg) | 3s infinite linear | — | Title shimmer in ServerInfo mobile |
| `contentShow` | `opacity: 0, translate(-50%,-48%) scale(0.96) → 1, translate(-50%,-50%) scale(1)` | 300ms | bezier | AdminConfig dialogs |
| `contentHide` | inverse of contentShow | 200ms | bezier | AdminConfig dialogs |

### 15.2 Tailwind Utility Animations Used

| Class | Effect |
|---|---|
| `animate-spin` | Infinite rotation (Loader2 spinner) |
| `animate-pulse` | Opacity pulse (status dots, badges) |
| `animate-ping` | Scale + opacity ping (live indicator dot) |
| `active:scale-95` / `active:scale-[0.98]` | Button press micro-animation |
| `group-hover:rotate-180` | Chevron rotation on accordion hover |
| `group-hover:-translate-y-0.5` | Rocket icon lift on hover |
| `transition-all duration-300` | Sparkline smooth transitions |

### 15.3 Log List Transition (ProxyConfig)

```css
.log-list-move, .log-list-enter-active, .log-list-leave-active {
  transition: all 0.4s cubic-bezier(0.25, 0.8, 0.25, 1);
}
.log-list-enter-from { opacity: 0; transform: translateY(-10px); }
.log-list-leave-to { opacity: 0; }
.log-list-leave-active { position: absolute; }
```

### 15.4 Custom Scrollbar Styles

| Variant | Track | Thumb | Thumb Hover | Width |
|---|---|---|---|---|
| **Light** | `transparent` | `#cbd5e1` | `#94a3b8` | 4-6px |
| **Dark (Terminal)** | `#0d1117` | `#30363d` | `#58a6ff` / `#484f58` | 6-8px |

---

## Phu Luc: Checklist Sao Chep

- [ ] Setup Vite + Vue 3 + TailwindCSS 3.4 + Radix Vue + lucide-vue-next
- [ ] Copy `tailwind.config.js` tokens + `main.css` CSS variables + `theme.css`
- [ ] Implement `UserLogin.vue` (card center, icon header, form, toast)
- [ ] Implement `UserRegister.vue` (3 fields, same card pattern)
- [ ] Implement `AppDashboard.vue` (header bar, profile dialog, network dialog)
- [ ] Implement `ServerInfo.vue` (mobile accordion + desktop tabs, stat cards, table, chart dialog)
- [ ] Implement `ActivitySparkline.vue` (SVG viewBox 300x100, cubic bezier curves, gradient fill, hover tooltip)
- [ ] Implement `PoolProxyManager.vue` (sidebar + main, create dialog, terminal/AI dialog)
- [ ] Implement `ProxyConfig.vue` (proxy table, terminal panel, config dialog, delete dialog)
- [ ] Implement `CreateProxy.vue` (port input, suggestions, chips, create button)
- [ ] Implement `AdminConfig.vue` (12-col grid, checkbox table, bulk actions, terminal, config/create/delete dialogs)
- [ ] Implement `AISecurityHelp.vue` (AI analysis dialog, threat bar, accordion results)
- [ ] Setup Router with auth guards
- [ ] Verify all 40+ Lucide icons imported and placed correctly
- [ ] Test all animations: fadeIn/scaleIn/slideDown/shine/toast-slide
- [ ] Verify scrollbar custom styles on all panels
