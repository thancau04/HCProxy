<template>
  <div 
    class="relative w-full h-full group select-none" 
    ref="container"
    @mousemove="handleMouseMove"
    @mouseleave="handleMouseLeave"
    @touchstart.passive="handleTouch"
    @touchmove.passive="handleTouch"
  >
    <svg viewBox="0 0 300 100" class="w-full h-full overflow-visible" preserveAspectRatio="none">
      <defs>
        <linearGradient :id="gradId" x1="0" y1="0" x2="0" y2="1">
          <stop offset="0%" :stop-color="color" stop-opacity="0.3" />
          <stop offset="100%" :stop-color="color" stop-opacity="0" />
        </linearGradient>
      </defs>
      
      <path :d="areaPath" :fill="`url(#${gradId})`" class="transition-all duration-300 ease-linear" />
      <path :d="linePath" fill="none" :stroke="color" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" class="transition-all duration-300 ease-linear" />
      
      <circle 
        v-if="hoverIndex !== -1"
        :cx="cursorX" :cy="cursorY" 
        r="4" fill="white" :stroke="color" stroke-width="2"
        class="drop-shadow-md"
      />
    </svg>

    <div 
      v-if="hoverIndex !== -1 && activePoint"
      class="absolute z-[9999] bg-gray-900/90 text-white text-[10px] p-1.5 rounded shadow-lg pointer-events-none whitespace-nowrap border border-white/10"
      :style="{ 
        left: tooltipLeft, 
        top: tooltipTop, 
        transform: 'translate(-50%, -130%)' 
      }"
    >
      <div class="font-bold flex gap-2">
        <span class="text-green-400 font-mono">{{ activePoint.value }} reqs</span>
        <span class="text-gray-400 font-thin">|</span>
        <span class="text-gray-300">{{ formatTime(activePoint.timestamp) }}</span>
      </div>
      <div v-if="activePoint.domain" class="text-gray-200 mt-0.5 max-w-[150px] truncate border-t border-white/10 pt-0.5">
        {{ activePoint.domain }}
      </div>
      
      <div class="absolute left-1/2 bottom-0 -translate-x-1/2 translate-y-full border-4 border-transparent border-t-gray-900/90"></div>
    </div>
  </div>
</template>

<script setup>
import { computed, ref, toRefs } from 'vue';

const props = defineProps({
  data: { type: Array, default: () => [] },
  color: { type: String, default: '#10b981' }
});

const { data } = toRefs(props);
const container = ref(null);
const gradId = `grad-${Math.random().toString(36).substr(2, 9)}`;
const hoverIndex = ref(-1);

// Cấu hình ViewBox tĩnh
const SVG_W = 300;
const SVG_H = 100;
const PADDING_Y = 10; // Padding để đỉnh không bị cắt

// --- TÍNH TOẠ ĐỘ ---
const points = computed(() => {
  const rawData = data.value.length ? data.value : Array(20).fill({ value: 0 });
  const values = rawData.map(d => Number(d.value) || 0);
  const maxVal = Math.max(...values, 5); 
  
  return values.map((val, i) => {
    const x = (i / (values.length - 1)) * SVG_W;
    const availableH = SVG_H - (PADDING_Y * 2);
    const y = (SVG_H - PADDING_Y) - (val / maxVal) * availableH;
    return { x, y };
  });
});

// --- VẼ ĐƯỜNG CONG ---
const linePath = computed(() => {
  const pts = points.value;
  if (pts.length < 2) return `M 0,${SVG_H} L ${SVG_W},${SVG_H}`;

  let d = `M ${pts[0].x},${pts[0].y}`;
  for (let i = 0; i < pts.length - 1; i++) {
    const p0 = pts[i];
    const p1 = pts[i + 1];
    const midX = (p0.x + p1.x) / 2;
    d += ` C ${midX},${p0.y} ${midX},${p1.y} ${p1.x},${p1.y}`;
  }
  return d;
});

const areaPath = computed(() => `${linePath.value} L ${SVG_W},${SVG_H} L 0,${SVG_H} Z`);

// --- XỬ LÝ HOVER ---
const activePoint = computed(() => hoverIndex.value !== -1 ? data.value[hoverIndex.value] : null);

const cursorX = computed(() => points.value[hoverIndex.value]?.x || 0);
const cursorY = computed(() => points.value[hoverIndex.value]?.y || SVG_H);

// Tooltip chạy theo điểm dữ liệu
const tooltipLeft = computed(() => `${(cursorX.value / SVG_W) * 100}%`);
const tooltipTop = computed(() => `${(cursorY.value / SVG_H) * 100}%`);

const formatTime = (ts) => ts ? new Date(ts).toLocaleTimeString([], {hour12:false, minute:'2-digit', second:'2-digit'}) : '';

const handleMouseMove = (e) => {
  if (!container.value || data.value.length === 0) return;
  const rect = container.value.getBoundingClientRect();
  const x = e.clientX - rect.left;
  const ratio = Math.max(0, Math.min(1, x / rect.width));
  hoverIndex.value = Math.round(ratio * (data.value.length - 1));
};

const handleTouch = (e) => {
  if (!container.value || data.value.length === 0) return;
  const rect = container.value.getBoundingClientRect();
  const x = e.touches[0].clientX - rect.left;
  const ratio = Math.max(0, Math.min(1, x / rect.width));
  hoverIndex.value = Math.round(ratio * (data.value.length - 1));
};

const handleMouseLeave = () => { hoverIndex.value = -1; };
</script>