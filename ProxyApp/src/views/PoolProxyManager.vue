<template>
  <ToastProvider>
    <div class="min-h-screen bg-[#F9FAFB] flex flex-col md:flex-row font-sans text-gray-900">
      
      <aside class="w-full md:w-80 bg-white border-r border-gray-200 flex-none p-6 space-y-8 h-auto md:h-screen sticky top-0 z-10">
        <div class="space-y-4">
          <button @click="goBack" class="p-2 hover:bg-gray-100 rounded-full transition-colors text-gray-600 active:scale-95">
            <ArrowLeft class="h-5 w-5" />
          </button>
          <div>
            <h1 class="text-2xl font-bold bg-gradient-to-r from-gray-700 to-blue-600 bg-clip-text text-transparent">Proxy manager</h1>
            <p class="text-sm text-gray-500 mt-1 font-medium">Manage & Monitor Instances</p>
          </div>
        </div>

        <button @click="openCreateDialog" class="w-full flex items-center justify-center gap-2 bg-blue-600 hover:bg-blue-700 text-white py-3 px-4 rounded-xl shadow-md transition-all active:scale-[0.98] font-bold text-sm uppercase tracking-wide">
          <PlusCircle class="h-5 w-5" /> Create Proxies
        </button>
      </aside>

      <main class="flex-1 p-4 md:p-8 overflow-x-hidden">
        <div class="max-w-6xl mx-auto">
          <proxy-config 
            :proxies="proxies" 
            @update-proxies="fetchProxies" 
            @show-snackbar="showToast" 
            @open-log-ai="openLogAiDialog" 
          />
        </div>
      </main>

      <DialogRoot v-model:open="createDialog">
        <DialogPortal>
          <DialogOverlay class="fixed inset-0 z-50 bg-black/40 animate-fadeIn" />
          <DialogContent class="fixed left-1/2 top-1/2 z-50 w-[95%] max-w-[600px] -translate-x-1/2 -translate-y-1/2 bg-white rounded-2xl shadow-2xl border border-gray-100 animate-scaleIn">
            <div class="flex items-center justify-between px-6 py-4 border-b border-gray-100">
              <div class="flex items-center gap-2">
                <Settings2 class="h-5 w-5 text-gray-600" />
                <DialogTitle class="text-base font-bold text-gray-800">New Instance</DialogTitle>
              </div>
              <DialogClose class="p-1.5 hover:bg-gray-200 rounded-lg text-gray-400"><X class="h-5 w-5" /></DialogClose>
            </div>
            <CreateProxy @proxy-created="handleProxyCreated" @close="createDialog = false" />
          </DialogContent>
        </DialogPortal>
      </DialogRoot>

      <DialogRoot v-model:open="logAiDialog.open">
        <DialogPortal>
          <DialogOverlay class="fixed inset-0 z-[60] bg-black/60 backdrop-blur-sm animate-fadeIn" />
          <DialogContent class="fixed left-1/2 top-1/2 z-[60] w-[95%] max-w-[900px] h-[85vh] -translate-x-1/2 -translate-y-1/2 bg-white rounded-xl shadow-2xl border border-gray-200 flex flex-col overflow-hidden animate-scaleIn">
            
            <div class="px-5 py-3 border-b border-gray-200 flex items-center justify-between bg-white shrink-0">
              <div class="flex items-center gap-3">
                <div class="p-2 bg-gray-900 text-green-400 rounded-md shadow-sm">
                  <TerminalSquare class="h-5 w-5" />
                </div>
                <div>
                  <DialogTitle class="text-base font-bold text-gray-900">System Monitor: Port {{ logAiDialog.port }}</DialogTitle>
                  <div class="flex items-center gap-2">
                    <span class="relative flex h-2 w-2">
                      <span class="animate-ping absolute inline-flex h-full w-full rounded-full bg-green-400 opacity-75"></span>
                      <span class="relative inline-flex rounded-full h-2 w-2 bg-green-500"></span>
                    </span>
                    <p class="text-[10px] text-gray-500 font-mono uppercase tracking-widest">Live Connection</p>
                  </div>
                </div>
              </div>
              <DialogClose class="p-1.5 hover:bg-gray-100 rounded-lg text-gray-400 hover:text-gray-900 transition-colors">
                <X class="h-5 w-5" />
              </DialogClose>
            </div>

            <div class="flex-1 flex flex-col md:flex-row overflow-hidden">
              
              <div class="flex-1 flex flex-col bg-[#0d1117] border-r border-gray-800 min-h-[300px]">
                <div class="flex items-center justify-between px-4 py-2 bg-[#161b22] border-b border-gray-800">
                  <span class="text-[10px] font-bold text-gray-400 uppercase tracking-widest flex items-center gap-2">
                    <FileCode2 class="h-3 w-3" /> Console Output
                  </span>
                  <button 
                    @click="fetchLogs" 
                    class="text-gray-400 hover:text-white transition-colors p-1 rounded hover:bg-gray-800" 
                    :disabled="loadingLogs"
                    title="Refresh Logs"
                  >
                    <RefreshCw :class="['h-3.5 w-3.5', loadingLogs && 'animate-spin']" />
                  </button>
                </div>
                
                <div class="flex-1 overflow-y-auto p-4 font-mono text-xs space-y-1.5 custom-scrollbar-dark">
                  <div v-if="loadingLogs" class="text-gray-500 italic">Fetching logs...</div>
                  <div v-else-if="!logs.length" class="h-full flex flex-col items-center justify-center text-gray-600">
                    <TerminalSquare class="h-8 w-8 mb-2 opacity-20" />
                    <span>No output logs found.</span>
                  </div>
                  <div v-else v-for="(log, i) in logs" :key="i" class="flex gap-3 leading-relaxed group hover:bg-white/5 p-0.5 rounded">
                    <span class="text-gray-600 shrink-0 select-none w-8 text-right">{{ i+1 }}</span>
                    <span class="text-gray-300 break-all group-hover:text-white transition-colors">
                      <span class="text-green-500 mr-2">➜</span>{{ log.message || log }}
                    </span>
                  </div>
                </div>
              </div>

              <div class="w-full md:w-80 bg-gray-50 flex flex-col shrink-0 border-l border-gray-200">
                <div class="px-4 py-3 border-b border-gray-200 flex items-center justify-between bg-white">
                  <div class="flex items-center gap-2">
                    <Bot class="h-4 w-4 text-purple-600" />
                    <span class="text-xs font-bold text-gray-800 uppercase">AI Diagnosis</span>
                  </div>
                  <div v-if="aiInsight" class="px-2 py-0.5 bg-purple-100 text-purple-700 rounded text-[10px] font-bold">GEMINI 2.0</div>
                </div>

                <div class="flex-1 overflow-y-auto p-4 space-y-4 custom-scrollbar">
                  <button 
                    @click="analyzeWithAI" 
                    :disabled="loadingAI || !logs.length" 
                    class="w-full py-2.5 bg-gradient-to-r from-purple-600 to-blue-600 hover:from-purple-700 hover:to-blue-700 disabled:from-gray-300 disabled:to-gray-400 text-white rounded-lg text-xs font-bold shadow-md flex items-center justify-center gap-2 uppercase tracking-wide transition-all active:scale-[0.98]"
                  >
                    <Sparkles v-if="!loadingAI" class="h-4 w-4" />
                    <Loader2 v-else class="h-4 w-4 animate-spin" />
                    {{ loadingAI ? 'Analyzing Logs...' : 'Run Analysis' }}
                  </button>
                  
                  <div v-if="aiInsight" class="animate-fadeIn space-y-3">
                    <div class="p-3 bg-white border border-purple-100 rounded-lg shadow-sm">
                      <div class="flex items-center gap-2 mb-2 text-purple-700 pb-2 border-b border-gray-50">
                        <Zap class="h-3.5 w-3.5 fill-current" />
                        <span class="text-[10px] font-bold uppercase">Insight Summary</span>
                      </div>
                      <div class="prose prose-xs text-gray-600 leading-relaxed">
                        {{ typeof aiInsight === 'string' ? aiInsight : 'Analysis complete. Check details below.' }}
                      </div>
                    </div>

                    <div v-if="aiInsight.threatIndicators" class="space-y-2">
                        <div v-for="(threat, tIdx) in aiInsight.threatIndicators" :key="tIdx" class="p-2 bg-white rounded border border-gray-200 text-xs">
                           <div class="font-bold flex items-center gap-1" :class="threat.level === 'red' ? 'text-red-600' : 'text-orange-600'">
                              <AlertCircle class="h-3 w-3" /> {{ threat.title }}
                           </div>
                           <p class="text-gray-500 mt-1">{{ threat.description }}</p>
                        </div>
                    </div>
                  </div>

                  <div v-else-if="!loadingAI" class="text-center py-8 opacity-50">
                    <Fingerprint class="h-12 w-12 mx-auto text-gray-300 mb-2" />
                    <p class="text-xs text-gray-400">Run analysis to detect anomalies.</p>
                  </div>
                </div>
              </div>

            </div>
          </DialogContent>
        </DialogPortal>
      </DialogRoot>

      <ToastRoot v-model:open="toast.show" class="bg-white rounded-xl border border-gray-200 shadow-xl p-4 fixed bottom-6 right-6 z-[100] flex items-center gap-3 animate-scaleIn">
        <div :class="['shrink-0 p-1 rounded-full', toast.color === 'error' ? 'bg-red-100 text-red-600' : 'bg-green-100 text-green-600']">
          <CheckCircle2 v-if="toast.color !== 'error'" class="h-4 w-4" />
          <AlertCircle v-else class="h-4 w-4" />
        </div>
        <div>
          <ToastTitle class="font-bold text-gray-900 text-sm">Notification</ToastTitle>
          <ToastDescription class="text-gray-500 text-xs mt-0.5">{{ toast.message }}</ToastDescription>
        </div>
      </ToastRoot>
      <ToastViewport class="fixed bottom-0 right-0 p-4 flex flex-col gap-2 w-full max-w-sm z-[100]" />
    </div>
  </ToastProvider>
</template>

<script setup>
import { ref, onMounted } from 'vue';
import { apiRequest } from '@/utils/api';
import CreateProxy from '@/components/CreateProxy.vue';
import ProxyConfig from '@/components/ProxyConfig.vue';
import { DialogRoot, DialogPortal, DialogOverlay, DialogContent, DialogTitle, DialogClose, ToastProvider, ToastRoot, ToastTitle, ToastDescription, ToastViewport } from 'radix-vue';
import { 
  ArrowLeft, PlusCircle, X, CheckCircle2, AlertCircle, Settings2, 
  TerminalSquare, RefreshCw, FileCode2, Bot, Sparkles, Loader2, Zap, Fingerprint 
} from 'lucide-vue-next';

const proxies = ref([]);
const createDialog = ref(false);
const logAiDialog = ref({ open: false, port: null }); // State cho dialog Log/AI
const toast = ref({ show: false, message: '', color: 'success' });

// Log & AI Data
const logs = ref([]);
const aiInsight = ref(null);
const loadingLogs = ref(false);
const loadingAI = ref(false);

const fetchProxies = async (newProxies) => {
  if (newProxies) { proxies.value = newProxies.map(mapProxy); return; }
  try {
    const data = await apiRequest('/proxy/manage', 'GET', { action: 'info' });
    proxies.value = data.map(mapProxy);
  } catch (error) { showToast(error.message, 'error'); }
};

const mapProxy = (p) => ({
  Port: p.port, IpPort: p.ipPort, IsRunning: p.isRunning,
  BandwidthLimit: p.bandwidthLimit ?? 0, StartTime: p.startTime ?? '', EndTime: p.endTime ?? ''
});

// --- MỞ DIALOG LOG & AI ---
const openLogAiDialog = (proxy) => {
  logAiDialog.value = { open: true, port: proxy.Port };
  logs.value = [];
  aiInsight.value = null;
  fetchLogs(); // Tự động load log
};

const fetchLogs = async () => {
  if (!logAiDialog.value.port) return;
  loadingLogs.value = true;
  try {
    const data = await apiRequest('/logs', 'GET', { port: logAiDialog.value.port });
    logs.value = Array.isArray(data) ? data.map(l => (typeof l === 'string' ? { message: l } : l)) : [];
  } catch (e) { 
    logs.value = []; 
    // Không show toast lỗi ở đây để tránh spam nếu chưa có log
  } finally { 
    loadingLogs.value = false; 
  }
};

const analyzeWithAI = async () => {
  loadingAI.value = true;
  try {
    // Gọi API Backend của bạn để nhờ AI phân tích
    // Hoặc gọi trực tiếp Gemini nếu bạn cấu hình ở frontend (như code cũ)
    const prompt = `Analyze these logs for security issues. Respond in plain text summary. Logs: ${JSON.stringify(logs.value)}`;
    
    // Ví dụ gọi qua backend wrapper để bảo mật API Key
    // const res = await apiRequest('/proxy/ai-help', 'POST', { logs: logs.value });
    
    // Đọc VITE_API_GEMINI (giữ fallback VITE_APP_API_GEMINI để tương thích ngược)
    const apiKey = import.meta.env.VITE_API_GEMINI || import.meta.env.VITE_APP_API_GEMINI;
    if (!apiKey) throw new Error("Missing VITE_API_GEMINI in .env");
    
    const url = `https://generativelanguage.googleapis.com/v1beta/models/gemini-3.5-flash-lite:generateContent?key=${apiKey}`;
    const response = await fetch(url, {
      method: 'POST',
      headers: {'Content-Type': 'application/json'},
      body: JSON.stringify({ contents: [{ parts: [{ text: prompt }] }] })
    });
    if (!response.ok) throw new Error(`HTTP ${response.status}`);
    const data = await response.json();
    const text = data.candidates?.[0]?.content?.parts?.[0]?.text;
    
    aiInsight.value = text || "No insight generated.";

  } catch (e) {
    aiInsight.value = "AI Analysis failed: " + e.message;
  } finally {
    loadingAI.value = false;
  }
};

const handleProxyCreated = () => { createDialog.value = false; fetchProxies(); showToast('Created!', 'success'); };
const openCreateDialog = () => { createDialog.value = true; };
const showToast = (message, color = 'success') => {
  toast.value = { show: true, message: typeof message === 'object' ? message.message : message, color };
  setTimeout(() => toast.value.show = false, 3000);
};
const goBack = () => window.history.back();

onMounted(fetchProxies);
</script>

<style scoped>
/* Animations */
@keyframes fadeIn { from { opacity: 0; } to { opacity: 1; } }
@keyframes scaleIn { from { opacity: 0; transform: translate(-50%, -48%) scale(0.96); } to { opacity: 1; transform: translate(-50%, -50%) scale(1); } }

.animate-fadeIn { animation: fadeIn 0.2s ease-out; }
.animate-scaleIn { animation: scaleIn 0.3s cubic-bezier(0.16, 1, 0.3, 1); }

/* Custom Scrollbar cho Terminal (Tối) */
.custom-scrollbar-dark::-webkit-scrollbar { width: 6px; }
.custom-scrollbar-dark::-webkit-scrollbar-track { background: #0d1117; }
.custom-scrollbar-dark::-webkit-scrollbar-thumb { background: #30363d; border-radius: 4px; }
.custom-scrollbar-dark::-webkit-scrollbar-thumb:hover { background: #58a6ff; }

/* Custom Scrollbar cho AI Panel (Sáng) */
.custom-scrollbar::-webkit-scrollbar { width: 5px; }
.custom-scrollbar::-webkit-scrollbar-track { background: transparent; }
.custom-scrollbar::-webkit-scrollbar-thumb { background: #cbd5e1; border-radius: 4px; }
</style>