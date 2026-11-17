<template>
  <div class="space-y-6 max-w-7xl mx-auto pb-10">
    
    <div class="bg-white rounded-xl shadow-sm border border-gray-200 overflow-hidden transition-all hover:shadow-md flex flex-col">
      
      <div class="px-4 py-3 sm:px-6 border-b border-gray-100 flex items-center justify-between bg-gray-50/50 shrink-0">
        <div class="flex items-center gap-2">
          <div class="h-2 w-2 rounded-full bg-blue-500 animate-pulse"></div>
          <h2 class="text-sm font-bold text-gray-800 uppercase tracking-wide">My Proxies</h2>
        </div>
        <button 
          @click="emit('update-proxies')" 
          :disabled="loadingRefresh"
          class="p-2 text-gray-500 hover:text-blue-600 hover:bg-blue-50 rounded-lg transition-all active:scale-95"
          title="Refresh List"
        >
          <RefreshCw :class="['h-4 w-4', loadingRefresh ? 'animate-spin' : '']" />
        </button>
      </div>

     <div class="flex-1 min-h-0">
      <div class="overflow-x-auto overflow-y-auto max-h-[500px] custom-scrollbar">
        <table class="w-full text-left border-collapse">
          <thead class="sticky top-0 bg-gray-50 border-b border-gray-200">
            <tr class="text-xs font-semibold text-gray-500 uppercase tracking-wider">
              <th class="px-4 py-3 text-center w-14 bg-gray-50">#</th>
              <th class="px-4 py-3 bg-gray-50">Endpoint</th>
              <th class="px-4 py-3 text-center w-28 bg-gray-50">State</th>
              <th class="px-4 py-3 text-center w-40 bg-gray-50">Controls</th>
            </tr>
          </thead>

          <tbody class="divide-y divide-gray-50 bg-white">
              <tr v-for="(item, index) in proxies" :key="index" :class="['transition-colors group', selectedPort === item.Port ? 'bg-blue-50/50' : 'hover:bg-gray-50']">
                <td class="px-4 py-3 text-center text-xs font-mono text-gray-400">{{ index + 1 }}</td>
                <td class="px-4 py-3">
                  <div 
                    @click="handleCopy(item.IpPort)" 
                    class="flex items-center gap-2 cursor-pointer font-mono text-sm text-gray-700 hover:text-blue-600 w-fit group-hover:font-medium"
                  >
                    {{ item.IpPort }}
                    <Copy class="h-3 w-3 opacity-0 group-hover:opacity-100 transition-opacity text-gray-400" />
                  </div>
                </td>
                <td class="px-4 py-3 text-center">
                  <span :class="['inline-flex items-center gap-1.5 px-2 py-0.5 rounded text-[11px] font-bold border', item.IsRunning ? 'bg-emerald-50 text-emerald-700 border-emerald-100' : 'bg-rose-50 text-rose-700 border-rose-100']">
                    <span :class="['w-1.5 h-1.5 rounded-full', item.IsRunning ? 'bg-emerald-500 animate-[pulse_3s_infinite]' : 'bg-rose-500']"></span>
                    {{ item.IsRunning ? 'LIVE' : 'OFF' }}
                  </span>
                </td>
                <td class="px-4 py-3 text-center">
                  <div class="flex items-center justify-center gap-1">
                    <TooltipProvider :delay-duration="200">
                      
                      <TooltipRoot>
                        <TooltipTrigger as-child>
                          <button @click="toggleProxyStatus(item)" :disabled="loading[item.Port]" :class="['p-1.5 rounded-md transition-colors', item.IsRunning ? 'text-rose-500 hover:bg-rose-50' : 'text-emerald-500 hover:bg-emerald-50']">
                            <Loader2 v-if="loading[item.Port]" class="h-4 w-4 animate-spin" />
                            <Power v-else class="h-4 w-4" />
                          </button>
                        </TooltipTrigger>
                        <TooltipContent class="bg-gray-900 text-white text-xs px-2 py-1 rounded shadow-lg">{{ item.IsRunning ? 'Shutdown' : 'Boot Up' }}</TooltipContent>
                      </TooltipRoot>

                      <TooltipRoot>
                        <TooltipTrigger as-child>
                          <button @click="selectProxyForLogs(item)" :class="['p-1.5 rounded-md transition-colors', selectedPort === item.Port ? 'text-blue-600 bg-blue-100' : 'text-gray-400 hover:text-blue-600 hover:bg-blue-50']">
                            <TerminalSquare class="h-4 w-4" />
                          </button>
                        </TooltipTrigger>
                        <TooltipContent class="bg-gray-900 text-white text-xs px-2 py-1 rounded shadow-lg">Open Terminal</TooltipContent>
                      </TooltipRoot>

                      <TooltipRoot>
                        <TooltipTrigger as-child>
                          <button @click="openConfigDialog(item)" :disabled="loadingConfig[item.Port]" class="p-1.5 rounded-md text-gray-400 hover:text-indigo-600 hover:bg-indigo-50 transition-colors">
                            <Loader2 v-if="loadingConfig[item.Port]" class="h-4 w-4 animate-spin text-indigo-600" />
                            <Settings2 v-else class="h-4 w-4" />
                          </button>
                        </TooltipTrigger>
                        <TooltipContent class="bg-gray-900 text-white text-xs px-2 py-1 rounded shadow-lg">Configure</TooltipContent>
                      </TooltipRoot>

                      <TooltipRoot>
                        <TooltipTrigger as-child>
                          <button @click="openDeleteDialog(item)" :disabled="loading[item.Port]" class="p-1.5 rounded-md text-gray-300 hover:text-rose-600 hover:bg-rose-50 transition-colors">
                            <Trash2 class="h-4 w-4" />
                          </button>
                        </TooltipTrigger>
                        <TooltipContent class="bg-gray-900 text-white text-xs px-2 py-1 rounded shadow-lg">Delete</TooltipContent>
                      </TooltipRoot>

                    </TooltipProvider>
                  </div>
                </td>
              </tr>
              
              <tr v-if="!proxies.length">
                <td colspan="4" class="px-6 py-12 text-center text-gray-400 text-sm">No active proxies. Initialize a new instance.</td>
              </tr>
            </tbody>
          </table>
        </div>
      </div>
    </div>

    <div 
      ref="terminalRef"
      class="rounded-xl overflow-hidden shadow-2xl border border-gray-800 bg-[#0d1117] flex flex-col mt-6 transition-all duration-300 ease-in-out" 
      :class="isTerminalOpen ? 'h-[500px]' : 'h-auto'"
    >
      
      <div 
        class="flex flex-wrap items-center justify-between px-4 py-2.5 bg-[#161b22] border-b border-gray-800 shrink-0 gap-2 cursor-pointer hover:bg-[#1f242e] transition-colors select-none group"
        @click="isTerminalOpen = !isTerminalOpen"
      >
        <div class="flex items-center gap-3">
          <div class="flex items-center gap-2 ml-2 text-xs font-mono text-gray-400">
            <Terminal class="h-3 w-3" />
            <span v-if="selectedPort" class="text-green-400 font">root@proxy-{{ selectedPort }}:~</span>
            <span v-else class="text-green-400 font">root@server:~</span>
            
            <span class="text-gray-600 mx-1">|</span>
            <span class="text-gray-400 font-mono">{{ currentTime }}</span>
            
            <span v-if="loadingLogs && isTerminalOpen" class="text-blue-500 animate-pulse ml-2 text-[9px] uppercase tracking-wider">[receiving stream]</span>
          </div>
        </div>

        <div class="flex items-center gap-3" @click.stop>
          <div v-if="selectedPort && isTerminalOpen" class="flex items-center gap-3 animate-fadeIn">
            
            <div class="flex bg-gray-800/80 rounded p-0.5 border border-gray-700/50">
              <button @click="viewMode = 'text'" :class="['px-2.5 py-0.5 text-[10px] font-medium rounded transition-all', viewMode === 'text' ? 'bg-gray-600 text-white shadow-sm' : 'text-gray-400 hover:text-gray-200']">TXT</button>
              <button @click="viewMode = 'json'" :class="['px-2.5 py-0.5 text-[10px] font-medium rounded transition-all', viewMode === 'json' ? 'bg-gray-600 text-white shadow-sm' : 'text-gray-400 hover:text-gray-200']">JSON</button>
            </div>

            <div class="h-4 w-[1px] bg-gray-700/50"></div>

            <button @click="clearLogs" :disabled="loadingClearLogs" class="p-1.5 text-gray-400 hover:text-rose-400 hover:bg-gray-800 rounded-md transition-colors" title="Clear Console">
              <Eraser class="h-3.5 w-3.5" />
            </button>

            <button 
              @click="handleAI" 
              class="flex items-center gap-1.5 px-3 py-1.5 bg-gradient-to-r from-blue-600 to-indigo-600 hover:from-blue-500 hover:to-indigo-500 text-white text-[10px] font-bold rounded-md shadow-lg shadow-blue-500/20 hover:shadow-blue-500/40 transition-all active:scale-95 border border-white/10"
            >
              <Bot class="h-3 w-3" />
              <span>AI ANALYZE</span>
            </button>
          </div>

          <div class="pl-2 border-l border-gray-700/50">
            <button class="p-1 text-gray-500 hover:text-white rounded transition-colors">
              <ChevronDown :class="['h-4 w-4 transition-transform duration-300', isTerminalOpen ? 'rotate-180' : 'rotate-0']" />
            </button>
          </div>
        </div>
      </div>

      <div 
        v-show="isTerminalOpen"
        class="flex-1 p-4 overflow-y-auto font-mono text-xs leading-relaxed custom-console-scroll bg-[#0d1117] text-gray-300"
      >
        <div v-if="!selectedPort" class="h-full flex flex-col items-center justify-center text-gray-600 gap-3 opacity-60">
          <div class="p-3 rounded-full bg-gray-800/30 border border-gray-700/50">
            <MousePointerClick class="h-6 w-6" />
          </div>
          <p>Select a proxy to attach terminal session</p>
        </div>

        <div v-else-if="logs.length === 0" class="mt-2 text-gray-500 italic">
          <span class="text-green-500">➜</span> <span class="text-blue-400">~</span> Session started at {{ currentTime }} <br>
          <span class="text-green-500">➜</span> <span class="text-blue-400">~</span> Waiting for incoming traffic...
        </div>

        <div v-else class="pb-2">
          <template v-if="viewMode === 'text'">
            <TransitionGroup name="log-list" tag="div" class="flex flex-col gap-1">
              <div v-for="(log, idx) in logs" :key="idx" class="flex gap-3 break-all hover:bg-white/5 -mx-2 px-2 py-0.5 rounded transition-colors border-b border-transparent hover:border-white/5">
                 <span class="text-gray-500 shrink-0 select-none w-[65px] text-right text-[10px] pt-[2px] opacity-60 font-medium">{{ formatLogTime(log) }}</span>
                 <span class="text-gray-700 select-none font-thin">|</span>
                 <span :class="['flex-1 font-medium tracking-tight', getLogColor(log)]">
                   {{ log.message || log }}
                 </span>
              </div>
            </TransitionGroup>
          </template>

          <template v-else-if="viewMode === 'json'">
            <pre class="text-[10px] text-yellow-100/90 bg-gray-800/40 p-3 rounded-lg overflow-x-auto custom-scrollbar border border-white/5 shadow-inner">{{ JSON.stringify(logs, null, 2) }}</pre>
          </template>
        </div>
      </div>
    </div>

    <AISecurityHelp :port="selectedPort" :dialog="aiDialog" @update:dialog="aiDialog = $event" @show-snackbar="emit('show-snackbar', $event)" />

    <DialogRoot v-model:open="configDialog">
      <DialogPortal>
        <DialogOverlay class="fixed inset-0 z-[60] bg-black/60 backdrop-blur-sm data-[state=open]:animate-fadeIn data-[state=closed]:animate-fadeOut" />
        <DialogContent class="fixed left-1/2 top-1/2 z-[60] w-[95vw] sm:w-full max-w-lg -translate-x-1/2 -translate-y-1/2 bg-white rounded-xl shadow-2xl outline-none overflow-hidden data-[state=open]:animate-scaleIn data-[state=closed]:animate-scaleOut max-h-[90vh] flex flex-col">
          
          <div class="px-5 py-4 border-b border-gray-100 flex items-center justify-between bg-white shrink-0">
            <div class="flex items-center gap-2">
              <DialogTitle class="text-sm font-bold text-gray-900 uppercase">Config <span class="text-gray-400 normal-case ml-1">/ Port {{ configForm.port }}</span></DialogTitle>
            </div>
            <DialogClose class="text-gray-400 hover:text-gray-600 hover:bg-gray-100 p-1.5 rounded-full transition-colors"><X class="h-4 w-4" /></DialogClose>
          </div>

          <div class="p-5 overflow-y-auto custom-scrollbar bg-gray-50/50">
            <form @submit.prevent="saveProxyConfig" id="configForm" class="grid grid-cols-1 sm:grid-cols-2 gap-4">
              <div class="space-y-1">
                <label class="text-[10px] font-bold text-gray-500 uppercase">Port</label>
                <input :value="configForm.port" type="number" disabled class="w-full px-3 py-2 bg-gray-200 border border-gray-300 rounded text-sm text-gray-500 font-mono" />
              </div>
              <div class="space-y-1">
                <label class="text-[10px] font-bold text-gray-500 uppercase">Bandwidth</label>
                <input v-model="configForm.bandwidth" type="number" min="0" class="w-full px-3 py-2 bg-white border border-gray-200 rounded text-sm focus:border-blue-500 focus:ring-1 focus:ring-blue-500 outline-none" />
              </div>
              <div class="space-y-1">
                <label class="text-[10px] font-bold text-gray-500 uppercase">Start Time</label>
                <input v-model="configForm.startTime" type="time" class="w-full px-3 py-2 bg-white border border-gray-200 rounded text-sm focus:border-blue-500 outline-none" />
              </div>
              <div class="space-y-1">
                <label class="text-[10px] font-bold text-gray-500 uppercase">End Time</label>
                <input v-model="configForm.endTime" type="time" class="w-full px-3 py-2 bg-white border border-gray-200 rounded text-sm focus:border-blue-500 outline-none" />
              </div>
              <div class="col-span-1 sm:col-span-2 space-y-1">
                <label class="text-[10px] font-bold text-gray-500 uppercase">Forward proxy</label>
                <input v-model="configForm.forwardProxy" type="text" placeholder="192.168.1.1:8080" class="w-full px-3 py-2 bg-white border border-gray-200 rounded text-sm font-mono placeholder:font-sans focus:border-blue-500 outline-none" />
              </div>
              <div class="col-span-1 sm:col-span-2 space-y-3 pt-2">
                <div class="space-y-1">
                  <label class="text-[10px] font-bold text-gray-500 uppercase">Whitelist Domains</label>
                  <textarea v-model="configForm.allowedDomains" rows="3" class="w-full px-3 py-2 bg-white border border-gray-200 rounded text-xs font-mono focus:border-blue-500 outline-none" placeholder="example.com"></textarea>
                </div>
                <div class="space-y-1">
                  <label class="text-[10px] font-bold text-gray-500 uppercase">BlackList Domains</label>
                  <textarea v-model="configForm.blockedDomains" rows="3" class="w-full px-3 py-2 bg-white border border-gray-200 rounded text-xs font-mono focus:border-blue-500 outline-none" placeholder="ads.com"></textarea>
                </div>
              </div>
            </form>
          </div>

          <div class="p-4 border-t border-gray-100 bg-white flex justify-end gap-3 shrink-0">
             <DialogClose class="px-4 py-2 text-sm font-medium text-gray-600 hover:text-gray-900 hover:bg-gray-100 rounded-lg transition-colors">Cancel</DialogClose>
             <button type="submit" form="configForm" :disabled="configLoading" class="flex items-center gap-2 px-6 py-2 bg-blue-600 hover:bg-blue-700 text-white text-sm font-bold rounded-lg shadow-sm transition-all active:scale-[0.98] disabled:opacity-50">
               Save
             </button>
          </div>
        </DialogContent>
      </DialogPortal>
    </DialogRoot>

    <DialogRoot v-model:open="deleteDialog">
      <DialogPortal>
        <DialogOverlay class="fixed inset-0 z-[60] bg-black/60 backdrop-blur-sm data-[state=open]:animate-fadeIn data-[state=closed]:animate-fadeOut" />
        <DialogContent class="fixed left-1/2 top-1/2 z-[60] w-[90vw] max-w-[400px] -translate-x-1/2 -translate-y-1/2 bg-white rounded-xl shadow-2xl outline-none p-0 overflow-hidden data-[state=open]:animate-scaleIn data-[state=closed]:animate-scaleOut">
          <div class="p-6 text-center">
            <div class="mx-auto flex h-12 w-12 items-center justify-center rounded-full bg-red-100 mb-4">
              <AlertCircle class="h-6 w-6 text-red-600" />
            </div>
            <DialogTitle class="text-lg font-bold text-gray-900">Delete Proxy?</DialogTitle>
            <div class="mt-2">
              <p class="text-sm text-gray-500">
                Are you sure you want to delete the proxy on port <span class="font-mono font-bold text-gray-700">{{ proxyToDelete?.Port }}</span>?
                <br>This action cannot be undone.
              </p>
            </div>
          </div>
          <div class="flex items-center gap-3 p-4 bg-gray-50/50 border-t border-gray-100">
            <button 
              @click="deleteDialog = false" 
              class="flex-1 px-4 py-2 text-sm font-medium text-gray-700 hover:bg-white hover:text-gray-900 bg-transparent border border-gray-300 hover:border-gray-400 rounded-lg transition-all"
            >
              Cancel
            </button>
            <button 
              @click="confirmDelete" 
              :disabled="loadingDelete"
              class="flex-1 flex items-center justify-center gap-2 px-4 py-2 text-sm font-bold text-white bg-red-600 hover:bg-red-700 rounded-lg shadow-sm transition-all active:scale-[0.98]"
            >
              <Loader2 v-if="loadingDelete" class="h-4 w-4 animate-spin" />
              {{ loadingDelete ? 'Deleting...' : 'Delete' }}
            </button>
          </div>
        </DialogContent>
      </DialogPortal>
    </DialogRoot>
  </div>
</template>

<script setup>
import { ref, onMounted, onUnmounted, nextTick } from 'vue';
import { apiRequest, copyToClipboard as copyUtil } from '@/utils/api';
import AISecurityHelp from './AISecurityHelp.vue';

import {
  TooltipProvider, TooltipRoot, TooltipTrigger, TooltipContent,
  DialogRoot, DialogPortal, DialogOverlay, DialogContent, DialogTitle, DialogClose
} from 'radix-vue';

import { 
  RefreshCw, Copy, Power, TerminalSquare, Settings2, Trash2, 
  Terminal, Bot, Eraser, MousePointerClick, X, Loader2, CheckCircle2,
  ChevronDown, AlertCircle
} from 'lucide-vue-next';

const props = defineProps({
  proxies: { type: Array, required: true },
});

const emit = defineEmits(['update-proxies', 'show-snackbar']);

// State
const aiDialog = ref(false);
const configDialog = ref(false);
const deleteDialog = ref(false);
const proxyToDelete = ref(null);
const loadingDelete = ref(false);

const configLoading = ref(false);
const selectedPort = ref(null);
const logs = ref([]);
const loading = ref({});
const loadingConfig = ref({});
const loadingRefresh = ref(false);
const loadingLogs = ref(false);
const loadingClearLogs = ref(false);
const isTerminalOpen = ref(true);

// -- NEW: Reference for scrolling --
const terminalRef = ref(null);

// Clock State
const currentTime = ref('');
let clockInterval = null;

// Log View Features
const viewMode = ref('text'); // 'text' | 'json'
let logInterval = null;

const configForm = ref({
  token: '', port: 0, bandwidth: 0, startTime: '', endTime: '',
  forwardProxy: '', allowedDomains: '', blockedDomains: '', allowedMethods: '',
});

// Helpers
const handleCopy = async (text) => {
  const success = await copyUtil(text);
  emit('show-snackbar', { message: success ? 'Copied' : 'Failed', color: success ? 'success' : 'error' });
};

const formatLogTime = (log) => {
  const ts = log.Timestamp || log.timestamp;
  return ts ? new Date(ts).toLocaleTimeString('en-US', { hour12: false, hour: '2-digit', minute: '2-digit', second: '2-digit' }) : '--:--:--';
};

const getLogColor = (log) => {
  const msg = (log.message || log || '').toString().toLowerCase();
  if (msg.includes('error') || msg.includes('fail')) return 'text-red-400 font-bold';
  if (msg.includes('warn')) return 'text-yellow-400';
  if (msg.includes('success') || msg.includes('connected')) return 'text-emerald-400';
  if (msg.includes('request')) return 'text-blue-300';
  return 'text-gray-300';
};

// Clock Logic
const updateTime = () => {
  const now = new Date();
  currentTime.value = now.toLocaleTimeString('en-US', { hour12: false, hour: '2-digit', minute: '2-digit', second: '2-digit' });
};

// Actions
const handleAI = () => {
  if (selectedPort.value) aiDialog.value = true;
  else emit('show-snackbar', { message: 'Open a terminal session first', color: 'error' });
};

const toggleProxyStatus = async (proxy) => {
  const action = proxy.IsRunning ? 'stop' : 'start';
  loading.value[proxy.Port] = true;
  try {
    await apiRequest('/proxy/manage', 'GET', { action, port: proxy.Port });
    emit('show-snackbar', { message: `Proxy ${action}ed`, color: 'success' });
    emit('update-proxies');
  } catch (error) {
    emit('show-snackbar', { message: error.message, color: 'error' });
  } finally {
    loading.value[proxy.Port] = false;
  }
};

// --- REALTIME LOGIC ---
const selectProxyForLogs = (proxy) => {
  // If clicking the same port, just ensure it's open and scroll
  if (selectedPort.value === proxy.Port) {
    if (!isTerminalOpen.value) isTerminalOpen.value = true;
    
    // Auto Scroll logic
    nextTick(() => {
      terminalRef.value?.scrollIntoView({ behavior: 'smooth', block: 'start' });
    });
    return;
  }
   
  if (logInterval) clearInterval(logInterval);
   
  selectedPort.value = proxy.Port;
  logs.value = []; 
  isTerminalOpen.value = true; 
  
  // -- NEW: Auto Scroll logic when selecting a new proxy --
  // Use setTimeout to allow a tiny delay for the UI transition (height expansion) to start
  setTimeout(() => {
    if (terminalRef.value) {
      terminalRef.value.scrollIntoView({ behavior: 'smooth', block: 'center' });
    }
  }, 100);
   
  fetchLogs();

  logInterval = setInterval(() => {
    fetchLogs(true);
  }, 2000);
};

const fetchLogs = async (silent = false) => {
  if (!selectedPort.value) return;
  if (!silent) loadingLogs.value = true;
  try {
    const data = await apiRequest('/logs', 'GET', { port: selectedPort.value });
    let newLogs = Array.isArray(data) ? data.map(log => (typeof log === 'string' ? { message: log } : log)) : [];
    logs.value = newLogs; 

  } catch (error) {
    if (!silent) emit('show-snackbar', { message: 'Log stream error', color: 'error' });
  } finally {
    if (!silent) loadingLogs.value = false;
  }
};

const clearLogs = async () => {
  if (!selectedPort.value) return;
  loadingClearLogs.value = true;
  try {
    await apiRequest('/logs', 'DELETE', { port: selectedPort.value });
    logs.value = [];
    emit('show-snackbar', { message: 'Console cleared', color: 'success' });
  } catch (error) {
    emit('show-snackbar', { message: error.message, color: 'error' });
  } finally {
    loadingClearLogs.value = false;
  }
};

// --- DELETE LOGIC ---
const openDeleteDialog = (proxy) => {
  proxyToDelete.value = proxy;
  deleteDialog.value = true;
};

const confirmDelete = async () => {
  if (!proxyToDelete.value) return;
  const port = proxyToDelete.value.Port;
  
  loadingDelete.value = true;
  loading.value[port] = true;

  try {
    await apiRequest('/proxy/manage', 'GET', { action: 'delete', port: port });
    emit('show-snackbar', { message: 'Proxy deleted successfully', color: 'success' });
    
    if(selectedPort.value === port) {
       selectedPort.value = null;
       if (logInterval) clearInterval(logInterval);
    }
    emit('update-proxies');
    deleteDialog.value = false; 
  } catch (error) {
    emit('show-snackbar', { message: error.message, color: 'error' });
  } finally {
    loadingDelete.value = false;
    if (loading.value[port]) loading.value[port] = false;
    proxyToDelete.value = null;
  }
};

// --- CONFIG DIALOG ---
const openConfigDialog = async (proxy) => {
  loadingConfig.value[proxy.Port] = true;
  try {
    const data = await apiRequest('/proxy/manage', 'GET', { action: 'info', port: proxy.Port });
    configForm.value = {
      token: localStorage.getItem('token'),
      port: data.Port || data.port,
      bandwidth: data.BandwidthLimit || data.bandwidthLimit || 0,
      startTime: data.StartTime || data.startTime || '',
      endTime: data.EndTime || data.endTime || '',
      forwardProxy: data.ForwardProxy || data.forwardProxy || '',
      allowedDomains: (data.AllowedDomains || data.allowedDomains || []).join('\n'),
      blockedDomains: (data.BlockedDomains || data.blockedDomains || []).join('\n'),
      allowedMethods: (data.AllowedMethods || data.allowedMethods || []).join('\n'),
    };
    configDialog.value = true;
  } catch (error) {
    emit('show-snackbar', { message: 'Could not load config', color: 'error' });
  } finally {
    loadingConfig.value[proxy.Port] = false;
  }
};

const saveProxyConfig = async () => {
  configLoading.value = true;
  try {
    const payload = {
      Token: configForm.value.token,
      Port: configForm.value.port,
      Bandwidth: parseInt(configForm.value.bandwidth) || 0,
      StartTime: configForm.value.startTime ? configForm.value.startTime.trim() : "",
      EndTime: configForm.value.endTime ? configForm.value.endTime.trim() : "",
      ForwardProxy: configForm.value.forwardProxy ? configForm.value.forwardProxy.trim() : "",
      AllowedDomains: configForm.value.allowedDomains.split('\n').map(d => d.trim()).filter(d => d),
      BlockedDomains: configForm.value.blockedDomains.split('\n').map(d => d.trim()).filter(d => d),
      AllowedMethods: configForm.value.allowedMethods.split('\n').map(m => m.trim()).filter(m => m),
    };
    await apiRequest('/proxy/config', 'POST', {}, payload);
    emit('show-snackbar', { message: 'Configuration saved', color: 'success' });
    configDialog.value = false;
    emit('update-proxies');
  } catch (error) {
    emit('show-snackbar', { message: error.message, color: 'error' });
  } finally {
    configLoading.value = false;
  }
};

onMounted(() => {
  updateTime();
  clockInterval = setInterval(updateTime, 1000);
});

onUnmounted(() => {
  if (logInterval) clearInterval(logInterval);
  if (clockInterval) clearInterval(clockInterval);
});
</script>

<style scoped>
/* Animations */
@keyframes fadeIn { from { opacity: 0; } to { opacity: 1; } }
@keyframes fadeOut { from { opacity: 1; } to { opacity: 0; } }
@keyframes scaleIn { from { opacity: 0; transform: translate(-50%, -50%) scale(0.95); } to { opacity: 1; transform: translate(-50%, -50%) scale(1); } }
@keyframes scaleOut { from { opacity: 1; transform: translate(-50%, -50%) scale(1); } to { opacity: 0; transform: translate(-50%, -50%) scale(0.95); } }

.data-\[state\=open\]\:animate-fadeIn[data-state='open'] { animation: fadeIn 0.2s ease-out; }
.data-\[state\=closed\]\:animate-fadeOut[data-state='closed'] { animation: fadeOut 0.2s ease-in; }
.data-\[state\=open\]\:animate-scaleIn[data-state='open'] { animation: scaleIn 0.3s cubic-bezier(0.16, 1, 0.3, 1); }
.data-\[state\=closed\]\:animate-scaleOut[data-state='closed'] { animation: scaleOut 0.2s cubic-bezier(0.16, 1, 0.3, 1); }

/* iOS 16 Style Log Transitions */
.log-list-move,
.log-list-enter-active,
.log-list-leave-active {
  transition: all 0.4s cubic-bezier(0.25, 0.8, 0.25, 1);
}

.log-list-enter-from {
  opacity: 0;
  transform: translateY(-10px);
}

.log-list-leave-to {
  opacity: 0;
}

.log-list-leave-active {
  position: absolute;
}

/* Custom Scrollbars */
.custom-console-scroll::-webkit-scrollbar { width: 8px; }
.custom-console-scroll::-webkit-scrollbar-track { background: #0d1117; }
.custom-console-scroll::-webkit-scrollbar-thumb { background: #30363d; border-radius: 4px; border: 2px solid #0d1117; }
.custom-console-scroll::-webkit-scrollbar-thumb:hover { background: #484f58; }

.custom-scrollbar::-webkit-scrollbar { width: 6px; height: 6px; }
.custom-scrollbar::-webkit-scrollbar-track { background: transparent; }
.custom-scrollbar::-webkit-scrollbar-thumb { background: #cbd5e1; border-radius: 4px; }
.custom-scrollbar::-webkit-scrollbar-thumb:hover { background: #94a3b8; }
</style>