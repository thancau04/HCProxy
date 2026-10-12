<template>
  <DialogRoot v-model:open="isOpen">
    <DialogPortal>
      <DialogOverlay class="fixed inset-0 z-[70] bg-black/40 backdrop-blur-[2px] data-[state=open]:animate-fadeIn data-[state=closed]:animate-fadeOut" />
      
      <DialogContent class="fixed left-1/2 top-1/2 z-[70] w-[95%] max-w-[800px] max-h-[85vh] -translate-x-1/2 -translate-y-1/2 rounded-xl bg-white shadow-2xl focus:outline-none overflow-hidden flex flex-col data-[state=open]:animate-scaleIn data-[state=closed]:animate-scaleOut font-sans text-gray-900">
        
        <div class="flex items-center justify-between border-b border-gray-100 bg-gray-50/50 px-6 py-4 shrink-0">
          <div class="flex items-center gap-3">
            <div :class="['p-2 rounded-lg shadow-sm transition-colors', overallThreatColorClass.bg]">
              <ShieldAlert :class="['h-6 w-6', overallThreatColorClass.text]" />
            </div>
            <div>
              <DialogTitle class="text-lg font-bold text-gray-900 leading-tight">
                AI Security Analysis
              </DialogTitle>
              <DialogDescription class="text-xs text-gray-500 font-medium font-mono mt-0.5">
                Target: Port {{ port }}
              </DialogDescription>
            </div>
          </div>
          <DialogClose class="rounded-md p-2 text-gray-400 hover:bg-gray-100 hover:text-gray-600 transition-colors">
            <X class="h-5 w-5" />
          </DialogClose>
        </div>

        <div class="flex-1 overflow-y-auto p-6 bg-white custom-scrollbar">
          
          <div v-if="loading" class="flex flex-col items-center justify-center py-16 space-y-5">
            <div class="relative">
              <div class="absolute inset-0 rounded-full bg-blue-100 animate-ping opacity-75"></div>
              <div class="relative bg-white p-4 rounded-full shadow-sm border border-blue-50">
                <Bot class="h-10 w-10 text-blue-600 animate-pulse" />
              </div>
            </div>
            <div class="text-center">
              <p class="text-sm font-bold text-gray-800">Analyzing Network Traffic</p>
              <p class="text-xs text-gray-500 mt-1">AI is scanning logs for anomalies...</p>
            </div>
          </div>

          <div v-else-if="error" class="flex flex-col items-center justify-center py-12 text-center">
            <div class="p-3 bg-red-50 rounded-full mb-4 ring-4 ring-red-50/50">
              <AlertOctagon class="h-8 w-8 text-red-500" />
            </div>
            <h3 class="text-sm font-bold text-gray-900">Analysis Failed</h3>
            <p class="text-xs text-gray-500 mt-2 max-w-xs mx-auto leading-relaxed">{{ error }}</p>
            <button 
              @click="fetchAIInsights" 
              class="mt-5 px-4 py-2 bg-white border border-gray-200 rounded-lg text-xs font-bold text-gray-700 hover:bg-gray-50 hover:text-blue-600 transition-all shadow-sm active:scale-95"
            >
              Try Again
            </button>
          </div>

          <div v-else-if="aiResult" class="space-y-6 animate-fadeIn">
            
            <div class="rounded-xl border border-gray-200 bg-white p-5 shadow-sm">
              <div class="flex items-center justify-between mb-4">
                <span class="text-sm font-bold text-gray-600 uppercase tracking-wider">Threat Level</span>
                <span :class="['px-3 py-1 rounded-full text-xs font-bold uppercase flex items-center gap-1.5 border', overallThreatColorClass.badgeBg, overallThreatColorClass.text, overallThreatColorClass.border]">
                  <component :is="overallThreatIcon" class="h-3.5 w-3.5" />
                  {{ overallThreatLevel }}
                </span>
              </div>
              
              <div class="relative h-3 w-full rounded-full bg-gray-100 overflow-hidden">
                <div 
                  class="h-full rounded-full transition-all duration-1000 ease-out shadow-sm"
                  :class="overallThreatColorClass.progressBg"
                  :style="{ width: `${threatPercentage}%` }"
                ></div>
              </div>
              <div class="flex justify-between mt-2 text-[10px] font-bold text-gray-400 uppercase tracking-widest">
                <span>Safe</span>
                <span>Critical</span>
              </div>
            </div>

            <AccordionRoot type="single" collapsible class="space-y-3">
              <AccordionItem 
                v-for="(threat, index) in aiResult.threatIndicators" 
                :key="index" 
                :value="`threat-${index}`"
                class="group rounded-xl border border-gray-200 bg-white overflow-hidden shadow-sm transition-all data-[state=open]:ring-2 data-[state=open]:ring-blue-500/10"
              >
                <AccordionHeader class="flex">
                  <AccordionTrigger class="flex flex-1 items-center justify-between px-5 py-4 text-sm font-medium transition-colors hover:bg-gray-50/80">
                    <div class="flex items-center gap-3">
                      <component :is="getThreatIconComponent(threat.level)" :class="['h-5 w-5', getThreatColorClass(threat.level).text]" />
                      <div class="flex flex-col text-left">
                        <span class="text-gray-900 font-bold">{{ threat.title }}</span>
                        <span class="text-[10px] text-gray-500 font-normal mt-0.5">{{ threat.category || 'General' }}</span>
                      </div>
                    </div>
                    <ChevronDown class="h-4 w-4 text-gray-400 transition-transform duration-300 group-data-[state=open]:rotate-180" />
                  </AccordionTrigger>
                </AccordionHeader>
                
                <AccordionContent class="overflow-hidden text-sm data-[state=open]:animate-slideDown data-[state=closed]:animate-slideUp">
                  <div class="px-5 py-4 bg-gray-50/50 border-t border-gray-100 space-y-4">
                    
                    <div class="grid grid-cols-1 sm:grid-cols-2 gap-4 text-xs">
                       <div class="bg-white p-2.5 rounded border border-gray-200">
                          <span class="block font-bold text-gray-400 uppercase text-[10px] mb-1">Affected Domain</span>
                          <span class="font-mono text-gray-800 break-all">{{ threat.domain || 'N/A' }}</span>
                       </div>
                       <div class="bg-white p-2.5 rounded border border-gray-200">
                          <span class="block font-bold text-gray-400 uppercase text-[10px] mb-1">AI Confidence</span>
                          <div class="flex items-center gap-2">
                             <div class="flex-1 h-1.5 bg-gray-100 rounded-full overflow-hidden">
                                <div class="h-full bg-blue-500 rounded-full" :style="{width: threat.confidence + '%'}"></div>
                             </div>
                             <span class="font-bold text-blue-600">{{ threat.confidence }}%</span>
                          </div>
                       </div>
                    </div>
                    
                    <div>
                      <h4 class="text-xs font-bold text-gray-900 uppercase mb-1.5 flex items-center gap-1.5">
                        <Info class="h-3 w-3 text-gray-400" /> Description
                      </h4>
                      <p class="text-gray-600 leading-relaxed text-xs">{{ threat.description }}</p>
                    </div>

                    <div v-if="threat.recommendations?.length" class="bg-blue-50/50 rounded-lg p-3 border border-blue-100">
                      <h4 class="text-xs font-bold text-blue-800 uppercase mb-2 flex items-center gap-1.5">
                        <Zap class="h-3 w-3" /> Recommended Actions
                      </h4>
                      <ul class="space-y-1.5">
                        <li v-for="(rec, i) in threat.recommendations" :key="i" class="flex gap-2 text-xs text-blue-900">
                          <span class="text-blue-400">•</span> {{ rec }}
                        </li>
                      </ul>
                    </div>

                    <div v-if="threat.level === 'red' && threat.domain" class="pt-2 flex justify-end">
                       <button 
                          @click="blockDomain(threat.domain)"
                          :disabled="blockingDomain === threat.domain"
                          class="flex items-center gap-2 px-4 py-2 bg-red-600 text-white hover:bg-red-700 rounded-lg text-xs font-bold transition-all shadow-sm hover:shadow active:scale-95 disabled:opacity-50 disabled:cursor-not-allowed"
                       >
                          <Ban v-if="blockingDomain !== threat.domain" class="h-3.5 w-3.5" />
                          <Loader2 v-else class="h-3.5 w-3.5 animate-spin" />
                          {{ blockingDomain === threat.domain ? 'Blocking...' : 'Block Domain Immediately' }}
                       </button>
                    </div>
                  </div>
                </AccordionContent>
              </AccordionItem>
            </AccordionRoot>

            <div class="grid grid-cols-3 gap-4">
              <div v-for="(summary, key) in aiResult.summary" :key="key" class="p-4 rounded-xl border bg-gray-50 flex flex-col items-center text-center transition-all hover:bg-white hover:shadow-md">
                 <div class="text-[10px] font-bold text-gray-400 uppercase tracking-widest mb-2">{{ summary.title }}</div>
                 <div class="text-2xl font-black mb-1" :class="getSummaryColorText(summary.color)">{{ summary.value }}</div>
                 <div class="text-[10px] font-medium text-gray-500">{{ summary.description }}</div>
              </div>
            </div>

          </div>
          
          <div v-else class="flex flex-col items-center justify-center py-16 text-center text-gray-400">
             <Bot class="h-12 w-12 mb-3 opacity-20" />
             <p class="text-sm font-medium">Ready to analyze. Waiting for data...</p>
          </div>

        </div>
      </DialogContent>
    </DialogPortal>
  </DialogRoot>
</template>

<script setup>
import { ref, computed, watch } from 'vue';
import { apiRequest } from '@/utils/api';

// Radix Vue Components
import {
  DialogRoot, DialogPortal, DialogOverlay, DialogContent, DialogTitle, DialogDescription, DialogClose,
  AccordionRoot, AccordionItem, AccordionHeader, AccordionTrigger, AccordionContent
} from 'radix-vue';

// Lucide Icons
import { 
  ShieldAlert, X, Bot, AlertOctagon, ChevronDown, Ban, Loader2, 
  CheckCircle, AlertTriangle, AlertCircle, ShieldCheck, Shield, Zap, Info
} from 'lucide-vue-next';

const props = defineProps({
  port: { type: [Number, String], required: true },
  dialog: { type: Boolean, required: true },
});

const emit = defineEmits(['update:dialog', 'show-snackbar']);

// State
const loading = ref(false);
const error = ref('');
const aiResult = ref(null);
const isOpen = ref(false);
const blockingDomain = ref(null);

// Sync Prop to Local State
watch(() => props.dialog, (val) => {
  isOpen.value = val;
  if (val) fetchAIInsights();
});

watch(isOpen, (val) => {
  emit('update:dialog', val);
});

// --- Computed Styles ---
const overallThreatLevel = computed(() => aiResult.value?.overallThreatLevel || 'unknown');

const overallThreatColorClass = computed(() => {
  const map = {
    red: { bg: 'bg-red-50', text: 'text-red-600', badgeBg: 'bg-red-50', border: 'border-red-100', progressBg: 'bg-red-500' },
    yellow: { bg: 'bg-amber-50', text: 'text-amber-600', badgeBg: 'bg-amber-50', border: 'border-amber-100', progressBg: 'bg-amber-500' },
    green: { bg: 'bg-green-50', text: 'text-green-600', badgeBg: 'bg-green-50', border: 'border-green-100', progressBg: 'bg-green-500' },
    unknown: { bg: 'bg-gray-50', text: 'text-gray-600', badgeBg: 'bg-gray-50', border: 'border-gray-100', progressBg: 'bg-gray-400' }
  };
  return map[overallThreatLevel.value] || map.unknown;
});

const overallThreatIcon = computed(() => {
  const map = { red: AlertOctagon, yellow: AlertTriangle, green: ShieldCheck, unknown: Shield };
  return map[overallThreatLevel.value] || Shield;
});

const threatPercentage = computed(() => {
  const map = { red: 90, yellow: 55, green: 15 };
  return map[overallThreatLevel.value] || 0;
});

// --- Helpers ---
const getThreatColorClass = (level) => {
  const map = {
    red: { text: 'text-red-600' },
    yellow: { text: 'text-amber-600' },
    green: { text: 'text-green-600' },
    unknown: { text: 'text-gray-400' }
  };
  return map[level] || map.unknown;
};

const getThreatIconComponent = (level) => {
  const map = { red: AlertCircle, yellow: AlertTriangle, green: CheckCircle, unknown: Shield };
  return map[level] || Shield;
};

const getSummaryColorText = (color) => {
  const map = { red: 'text-red-600', yellow: 'text-amber-600', green: 'text-green-600' };
  return map[color] || 'text-gray-600';
};

// --- Actions ---
const fetchAIInsights = async () => {
  loading.value = true;
  error.value = '';
  aiResult.value = null;

  try {
    // 1. Get Logs
    const logs = await apiRequest('/logs', 'GET', { port: props.port });
    if (!logs || !logs.length) throw new Error('No logs available for this port to analyze.');

    // 2. Prepare Prompt
    const prompt = `Analyze these network logs and return a JSON with security assessment. 
    Return ONLY the raw JSON object, no markdown formatting.
    Format:
    {
      "threatIndicators": [
        { 
          "title": string, 
          "domain": string (if applicable), 
          "category": string, 
          "level": "red"|"yellow"|"green", 
          "confidence": number (0-100), 
          "description": string, 
          "recommendations": string[] 
        }
      ],
      "summary": {
        "highRisk": { "title": "High Risk", "value": number, "color": "red", "description": "Critical Threats" },
        "mediumRisk": { "title": "Medium Risk", "value": number, "color": "yellow", "description": "Warnings" },
        "lowRisk": { "title": "Low Risk", "value": number, "color": "green", "description": "Safe Info" }
      },
      "overallThreatLevel": "red"|"yellow"|"green"
    }
    Logs: ${JSON.stringify(logs, null, 2)}`;

    // 3. Call Gemini API (Using Vite Env)
    const model = "gemini-2.5-flash-preview-09-2025"; 
    const geminiUrl = `https://generativelanguage.googleapis.com/v1beta/models/${model}:generateContent?key=${import.meta.env.VITE_API_GEMINI}`;

    const aiResponse = await fetch(geminiUrl, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({
        contents: [{ parts: [{ text: prompt }] }],
        generationConfig: { response_mime_type: "application/json" }
      })
    });

    const aiData = await aiResponse.json();
    
    if (!aiResponse.ok) {
      const msg = aiData.error?.message || aiResponse.statusText;
      throw new Error(`AI Service Error: ${msg}`);
    }

    const rawText = aiData.candidates?.[0]?.content?.parts?.[0]?.text;
    if (!rawText) throw new Error('AI returned empty response');

    // Clean JSON if needed (sometimes models wrap in markdown)
    const jsonText = rawText.replace(/```json|```/g, '').trim();
    aiResult.value = JSON.parse(jsonText);

  } catch (e) {
    console.error("AI Analysis Error:", e);
    error.value = e.message;
    emit('show-snackbar', { message: error.value, color: 'error' });
  } finally {
    loading.value = false;
  }
};

const blockDomain = async (domain) => {
  blockingDomain.value = domain;
  try {
    const token = localStorage.getItem('token');
    
    // 1. Get current config
    const currentConfig = await apiRequest('/proxy/manage', 'GET', { action: 'info', port: props.port });

    // 2. Merge blocked domains
    const existingBlocks = currentConfig.BlockedDomains || currentConfig.blockedDomains || [];
    const newBlockedList = [...existingBlocks, domain].filter((d, i, arr) => d && arr.indexOf(d) === i);

    // 3. Update config
    const payload = {
      Token: token,
      Port: props.port,
      Bandwidth: currentConfig.BandwidthLimit || currentConfig.bandwidthLimit || 0,
      StartTime: currentConfig.StartTime || currentConfig.startTime || null,
      EndTime: currentConfig.EndTime || currentConfig.endTime || null,
      ForwardProxy: currentConfig.ForwardProxy || currentConfig.forwardProxy || null,
      AllowedDomains: currentConfig.AllowedDomains || currentConfig.allowedDomains || [],
      BlockedDomains: newBlockedList,
      AllowedMethods: currentConfig.AllowedMethods || currentConfig.allowedMethods || [],
    };

    await apiRequest('/proxy/config', 'POST', {}, payload);
    emit('show-snackbar', { message: `Domain ${domain} blocked successfully`, color: 'success' });
  } catch (e) {
    emit('show-snackbar', { message: `Failed to block: ${e.message}`, color: 'error' });
  } finally {
    blockingDomain.value = null;
  }
};
</script>

<style scoped>
/* Animations */
@keyframes fadeIn { from { opacity: 0; } to { opacity: 1; } }
@keyframes fadeOut { from { opacity: 1; } to { opacity: 0; } }
@keyframes scaleIn { 
  from { opacity: 0; transform: translate(-50%, -48%) scale(0.96); } 
  to { opacity: 1; transform: translate(-50%, -50%) scale(1); } 
}
@keyframes scaleOut { 
  from { opacity: 1; transform: translate(-50%, -50%) scale(1); } 
  to { opacity: 0; transform: translate(-50%, -48%) scale(0.96); } 
}
@keyframes slideDown { 
  from { height: 0; } 
  to { height: var(--radix-accordion-content-height); } 
}
@keyframes slideUp { 
  from { height: var(--radix-accordion-content-height); } 
  to { height: 0; } 
}

.data-\[state\=open\]\:animate-fadeIn[data-state='open'] { animation: fadeIn 0.2s ease-out; }
.data-\[state\=closed\]\:animate-fadeOut[data-state='closed'] { animation: fadeOut 0.2s ease-in; }
.data-\[state\=open\]\:animate-scaleIn[data-state='open'] { animation: scaleIn 0.3s cubic-bezier(0.16, 1, 0.3, 1); }
.data-\[state\=closed\]\:animate-scaleOut[data-state='closed'] { animation: scaleOut 0.2s cubic-bezier(0.16, 1, 0.3, 1); }
.data-\[state\=open\]\:animate-slideDown[data-state='open'] { animation: slideDown 0.3s cubic-bezier(0.87, 0, 0.13, 1); }
.data-\[state\=closed\]\:animate-slideUp[data-state='closed'] { animation: slideUp 0.3s cubic-bezier(0.87, 0, 0.13, 1); }

/* Custom Scrollbar */
.custom-scrollbar::-webkit-scrollbar { width: 6px; }
.custom-scrollbar::-webkit-scrollbar-track { background: transparent; }
.custom-scrollbar::-webkit-scrollbar-thumb { background: #d1d5db; border-radius: 10px; }
.custom-scrollbar::-webkit-scrollbar-thumb:hover { background: #9ca3af; }
</style>