<template>
  <div class="min-h-screen bg-gray-50/50 p-4 sm:p-6 lg:p-8 font-sans">
    <div class="mx-auto max-w-7xl grid grid-cols-1 lg:grid-cols-12 gap-6">
      
      <div class="lg:col-span-3 space-y-6">
        <div class="space-y-2">
          <button @click="goBack" class="inline-flex items-center text-sm text-gray-500 hover:text-gray-900 transition-colors group">
            <ArrowLeft class="mr-2 h-4 w-4 transition-transform group-hover:-translate-x-1" /> Back
          </button>
          <div>
            <h1 class="text-2xl font-bold tracking-tight text-gray-900">Proxy Manager</h1>
            <p class="text-sm text-gray-500">Bulk operations & configuration</p>
          </div>
        </div>

        <div class="bg-white rounded-xl border border-gray-200 shadow-sm p-4 space-y-3">
          <div class="flex items-center gap-3 text-blue-600 mb-2">
            <div class="p-2 bg-blue-50 rounded-lg">
              <ShieldCheck class="h-6 w-6" />
            </div>
            <span class="font-semibold text-sm">Actions</span>
          </div>
          
          <button 
            @click="openCreateDialog(false)" 
            class="w-full inline-flex h-10 items-center justify-center rounded-lg bg-blue-600 px-4 py-2 text-sm font-bold text-white shadow-sm hover:bg-blue-700 transition-all active:scale-[0.98]"
          >
            <Plus class="mr-2 h-4 w-4" /> Single Proxy
          </button>

          <button 
            @click="openCreateDialog(true)" 
            class="w-full inline-flex h-10 items-center justify-center rounded-lg bg-white border border-gray-200 px-4 py-2 text-sm font-bold text-gray-700 shadow-sm hover:bg-gray-50 hover:text-blue-600 transition-all active:scale-[0.98]"
          >
            <Layers class="mr-2 h-4 w-4" /> Batch Create
          </button>
        </div>
      </div>

      <div class="lg:col-span-9 space-y-6">
        
        <div class="rounded-xl border border-gray-200 bg-white shadow-sm flex flex-col h-[650px] relative overflow-hidden">
          
          <div v-if="selectedPorts.size === 0" class="px-6 py-4 border-b border-gray-100 flex items-center justify-between bg-white shrink-0 transition-all">
            <div class="flex items-center gap-2">
              <div class="h-2 w-2 rounded-full bg-green-500 animate-pulse"></div>
              <h2 class="font-bold text-gray-900 text-sm uppercase tracking-wide">All Proxies</h2>
            </div>
            <button 
              @click="fetchProxies" 
              :disabled="loadingRefresh"
              class="p-2 text-gray-400 hover:text-blue-600 hover:bg-blue-50 rounded-lg transition-all active:scale-95"
            >
              <RefreshCw :class="['h-4 w-4', loadingRefresh ? 'animate-spin' : '']" />
            </button>
          </div>

          <div v-else class="px-6 py-3 border-b border-blue-100 flex items-center justify-between bg-blue-50/80 shrink-0 transition-all animate-in slide-in-from-top-2">
            <div class="flex items-center gap-3">
              <span class="bg-blue-600 text-white text-xs font-bold px-2 py-0.5 rounded-md">{{ selectedPorts.size }} selected</span>
              <button @click="clearSelection" class="text-xs text-blue-600 hover:underline">Clear</button>
            </div>
            <div class="flex items-center gap-2">
              <TooltipProvider :delay-duration="100">
                <TooltipRoot>
                  <TooltipTrigger as-child>
                    <button @click="bulkAction('start')" :disabled="loadingBulk" class="p-2 bg-white border border-blue-200 text-emerald-600 rounded-lg hover:bg-emerald-50 hover:border-emerald-200 transition-colors">
                      <Play class="h-4 w-4" />
                    </button>
                  </TooltipTrigger>
                  <TooltipContent class="bg-gray-900 text-white text-xs px-2 py-1 rounded">Start All</TooltipContent>
                </TooltipRoot>

                <TooltipRoot>
                  <TooltipTrigger as-child>
                    <button @click="bulkAction('stop')" :disabled="loadingBulk" class="p-2 bg-white border border-blue-200 text-rose-600 rounded-lg hover:bg-rose-50 hover:border-rose-200 transition-colors">
                      <Square class="h-4 w-4 fill-current" />
                    </button>
                  </TooltipTrigger>
                  <TooltipContent class="bg-gray-900 text-white text-xs px-2 py-1 rounded">Stop All</TooltipContent>
                </TooltipRoot>

                <TooltipRoot>
                  <TooltipTrigger as-child>
                    <button @click="openBulkConfig" :disabled="loadingBulk" class="p-2 bg-white border border-blue-200 text-indigo-600 rounded-lg hover:bg-indigo-50 hover:border-indigo-200 transition-colors">
                      <Settings2 class="h-4 w-4" />
                    </button>
                  </TooltipTrigger>
                  <TooltipContent class="bg-gray-900 text-white text-xs px-2 py-1 rounded">Config All</TooltipContent>
                </TooltipRoot>

                <TooltipRoot>
                  <TooltipTrigger as-child>
                    <button @click="openBulkDelete" :disabled="loadingBulk" class="p-2 bg-white border border-blue-200 text-red-600 rounded-lg hover:bg-red-50 hover:border-red-200 transition-colors">
                      <Trash2 class="h-4 w-4" />
                    </button>
                  </TooltipTrigger>
                  <TooltipContent class="bg-gray-900 text-white text-xs px-2 py-1 rounded">Delete All</TooltipContent>
                </TooltipRoot>
              </TooltipProvider>
            </div>
          </div>

          <div class="flex-1 overflow-auto custom-scrollbar relative">
            <div v-if="loadingBulk" class="absolute inset-0 z-30 bg-white/50 backdrop-blur-[1px] flex items-center justify-center">
              <div class="bg-white shadow-xl rounded-full px-4 py-2 flex items-center gap-3 border border-gray-100">
                <Loader2 class="h-5 w-5 text-blue-600 animate-spin" />
                <span class="text-sm font-medium text-gray-700">Processing {{ selectedPorts.size }} items...</span>
              </div>
            </div>

            <table class="w-full text-sm text-left border-collapse">
              <thead class="sticky top-0 z-20 bg-gray-50 shadow-sm">
                <tr>
                  <th class="px-4 py-3 w-[40px] border-b border-gray-200 bg-gray-50 text-center">
                    <input type="checkbox" :checked="isAllSelected" @change="toggleSelectAll" class="h-4 w-4 rounded border-gray-300 text-blue-600 focus:ring-blue-500 cursor-pointer" />
                  </th>
                  <th class="px-4 py-3 w-[60px] text-center text-xs font-semibold text-gray-500 uppercase border-b border-gray-200 bg-gray-50">#</th>
                  <th class="px-4 py-3 text-xs font-semibold text-gray-500 uppercase border-b border-gray-200 bg-gray-50">Endpoint</th>
                  <th class="px-4 py-3 text-xs font-semibold text-gray-500 uppercase border-b border-gray-200 bg-gray-50">Owner</th>
                  <th class="px-4 py-3 text-center text-xs font-semibold text-gray-500 uppercase border-b border-gray-200 bg-gray-50">Status</th>
                  <th class="px-4 py-3 text-right text-xs font-semibold text-gray-500 uppercase border-b border-gray-200 bg-gray-50">Actions</th>
                </tr>
              </thead>
              <tbody class="divide-y divide-gray-100 bg-white">
                <tr 
                  v-for="(item, index) in proxies" 
                  :key="item.port" 
                  :class="['transition-colors group', selectedPorts.has(item.port) ? 'bg-blue-50/40' : (selectedPort === item.port ? 'bg-gray-50' : 'hover:bg-gray-50')]"
                >
                  <td class="px-4 py-4 text-center">
                    <input type="checkbox" :checked="selectedPorts.has(item.port)" @change="toggleSelection(item.port)" class="h-4 w-4 rounded border-gray-300 text-blue-600 focus:ring-blue-500 cursor-pointer" />
                  </td>
                  <td class="px-4 py-4 text-center text-gray-400 font-mono text-xs">{{ index + 1 }}</td>
                  <td class="px-4 py-4">
                    <div @click="handleCopy(item.ipPort)" class="flex items-center gap-2 cursor-pointer group/copy w-fit px-2 py-1 rounded hover:bg-white hover:shadow-sm border border-transparent hover:border-gray-200 transition-all">
                      <span class="font-mono text-gray-700 font-medium">{{ item.ipPort }}</span>
                      <Copy class="h-3 w-3 text-gray-400 opacity-0 group-hover/copy:opacity-100 transition-opacity" />
                    </div>
                  </td>
                  <td class="px-4 py-4">
                    <div class="flex items-center gap-2">
                      <div class="h-6 w-6 rounded-full bg-gradient-to-br from-blue-100 to-indigo-100 text-blue-600 flex items-center justify-center text-[10px] font-bold ring-1 ring-white shadow-sm">
                        {{ (item.owner || 'U').charAt(0).toUpperCase() }}
                      </div>
                      <span class="text-gray-600 font-medium truncate max-w-[100px]">{{ item.owner || 'Unknown' }}</span>
                    </div>
                  </td>
                  <td class="px-4 py-4 text-center">
                    <span :class="['inline-flex items-center gap-1.5 px-2 py-0.5 rounded-md text-[10px] font-bold border shadow-sm', item.isRunning ? 'bg-emerald-50 text-emerald-700 border-emerald-100' : 'bg-rose-50 text-rose-700 border-rose-100']">
                      <span :class="['h-1.5 w-1.5 rounded-full', item.isRunning ? 'bg-emerald-500 animate-pulse' : 'bg-rose-500']"></span>
                      {{ item.isRunning ? 'LIVE' : 'OFF' }}
                    </span>
                  </td>
                  <td class="px-4 py-4 text-right">
                    <div class="flex items-center justify-end gap-1">
                      <button @click="showProxyInfo(item)" :class="['p-1.5 rounded-md transition-colors border border-transparent', selectedPort === item.port ? 'text-blue-600 bg-blue-100' : 'text-gray-400 hover:text-blue-600 hover:bg-blue-50']">
                        <TerminalSquare class="h-4 w-4" />
                      </button>
                      <button @click="openConfigDialog(item)" class="p-1.5 text-gray-400 hover:text-indigo-600 hover:bg-indigo-50 rounded-md transition-colors">
                        <Settings2 class="h-4 w-4" />
                      </button>
                    </div>
                  </td>
                </tr>
                <tr v-if="proxies.length === 0">
                  <td colspan="6" class="px-6 py-12 text-center text-gray-500 text-sm">
                    No active proxies.
                  </td>
                </tr>
              </tbody>
            </table>
          </div>
        </div>

        <div v-if="selectedPort" class="rounded-xl border border-gray-800 bg-[#0d1117] overflow-hidden shadow-2xl transition-all animate-in fade-in slide-in-from-bottom-4 duration-300">
          <div class="flex items-center justify-between px-4 py-2 border-b border-gray-800 bg-[#161b22]">
            <div class="flex items-center gap-2 text-gray-400 text-xs font-mono">
              <Terminal class="h-3 w-3" />
              <span class="text-green-400">root@proxy-{{ selectedPort }}:~</span>
            </div>
            <div class="flex items-center gap-2">
              <button @click="fetchLogs" :disabled="loadingLogs" class="p-1.5 hover:bg-gray-800 rounded text-gray-500 hover:text-white transition-colors">
                <RefreshCw :class="['h-3.5 w-3.5', loadingLogs ? 'animate-spin' : '']" />
              </button>
              <button @click="clearLogs" :disabled="loadingClearLogs" class="p-1.5 hover:bg-gray-800 rounded text-gray-500 hover:text-rose-400 transition-colors">
                <Eraser class="h-3.5 w-3.5" />
              </button>
              <button @click="selectedPort = null" class="p-1.5 hover:bg-gray-800 rounded text-gray-500 hover:text-white transition-colors ml-2">
                <X class="h-3.5 w-3.5" />
              </button>
            </div>
          </div>
          <div class="p-4 h-[250px] overflow-y-auto font-mono text-xs text-gray-300 space-y-1 custom-scrollbar">
            <template v-if="logs.length > 0">
              <div v-for="(log, idx) in logs" :key="idx" class="flex gap-3 hover:bg-white/5 px-2 py-0.5 rounded -mx-2 border-b border-transparent hover:border-white/5 transition-colors">
                 <span class="text-gray-600 select-none shrink-0 w-[60px] text-right">{{ formatLogTime(log) }}</span>
                 <span class="text-gray-600 select-none">|</span>
                 <span class="break-all">{{ log.message || log }}</span>
              </div>
            </template>
            <div v-else class="h-full flex flex-col items-center justify-center text-gray-600 gap-3 opacity-60">
              <Activity class="h-5 w-5" />
              <span>Waiting for traffic...</span>
            </div>
          </div>
        </div>

      </div>
    </div>

    <AISecurityHelp :port="selectedPort" :dialog="aiDialog" @update:dialog="aiDialog = $event" />

    <DialogRoot v-model:open="configDialog">
      <DialogPortal>
        <DialogOverlay class="fixed inset-0 z-50 bg-black/60 backdrop-blur-sm data-[state=open]:animate-fadeIn data-[state=closed]:animate-fadeOut" />
        <DialogContent class="fixed left-[50%] top-[50%] z-50 w-[90vw] max-w-lg translate-x-[-50%] translate-y-[-50%] rounded-xl bg-white shadow-2xl focus:outline-none data-[state=open]:animate-contentShow data-[state=closed]:animate-contentHide flex flex-col max-h-[85vh] overflow-hidden">
          
          <div class="flex items-center justify-between px-6 py-4 border-b border-gray-100 bg-white shrink-0">
            <DialogTitle class="text-lg font-bold text-gray-900">
              {{ isBulkConfig ? `Configure ${selectedPorts.size} Proxies` : 'Configure Proxy' }}
            </DialogTitle>
            <DialogClose class="text-gray-400 hover:text-gray-600 p-1 rounded-full"><X class="h-5 w-5" /></DialogClose>
          </div>

          <div class="p-6 overflow-y-auto custom-scrollbar">
            <div v-if="isBulkConfig" class="mb-4 p-3 bg-blue-50 text-blue-700 rounded-lg text-xs flex gap-2">
              <Info class="h-4 w-4 shrink-0 mt-0.5" />
              <span>Only fields you fill in will be updated. Empty fields will keep their current values for each proxy.</span>
            </div>

            <form @submit.prevent="saveConfig" id="configForm" class="space-y-5">
              <div v-if="!isBulkConfig" class="space-y-1.5">
                <Label class="text-xs font-bold text-gray-500 uppercase">Port</Label>
                <input :value="configForm.port" disabled class="flex h-10 w-full rounded-lg border border-gray-200 bg-gray-100 px-3 py-2 text-sm text-gray-500 font-mono cursor-not-allowed" />
              </div>

              <div class="grid grid-cols-1 sm:grid-cols-2 gap-5">
                <div class="space-y-1.5">
                   <Label class="text-xs font-bold text-gray-500 uppercase">Bandwidth (KB/s)</Label>
                   <input v-model="configForm.bandwidth" type="number" placeholder="No Limit" class="flex h-10 w-full rounded-lg border border-gray-300 bg-white px-3 py-2 text-sm shadow-sm transition-all focus:border-blue-500 focus:ring-2 focus:ring-blue-100 outline-none" />
                </div>
                 <div class="space-y-1.5">
                   <Label class="text-xs font-bold text-gray-500 uppercase">Upstream Proxy</Label>
                   <input v-model="configForm.forwardProxy" placeholder="1.2.3.4:8080" class="flex h-10 w-full rounded-lg border border-gray-300 bg-white px-3 py-2 text-sm font-mono shadow-sm transition-all focus:border-blue-500 focus:ring-2 focus:ring-blue-100 outline-none" />
                </div>
              </div>

              <div class="grid grid-cols-1 sm:grid-cols-2 gap-5">
                 <div class="space-y-1.5">
                  <Label class="text-xs font-bold text-gray-500 uppercase">Start Time</Label>
                  <input v-model="configForm.startTime" type="time" class="flex h-10 w-full rounded-lg border border-gray-300 bg-white px-3 py-2 text-sm shadow-sm transition-all focus:border-blue-500 focus:ring-2 focus:ring-blue-100 outline-none" />
                </div>
                <div class="space-y-1.5">
                  <Label class="text-xs font-bold text-gray-500 uppercase">End Time</Label>
                  <input v-model="configForm.endTime" type="time" class="flex h-10 w-full rounded-lg border border-gray-300 bg-white px-3 py-2 text-sm shadow-sm transition-all focus:border-blue-500 focus:ring-2 focus:ring-blue-100 outline-none" />
                </div>
              </div>

              <div class="grid grid-cols-1 sm:grid-cols-2 gap-5">
                 <div class="space-y-1.5">
                  <Label class="text-xs font-bold text-gray-500 uppercase">Allowed Domains</Label>
                  <textarea v-model="configForm.allowedDomains" rows="3" class="flex w-full rounded-lg border border-gray-300 bg-white px-3 py-2 text-xs font-mono shadow-sm transition-all focus:border-blue-500 focus:ring-2 focus:ring-blue-100 outline-none" placeholder="example.com"></textarea>
                </div>
                <div class="space-y-1.5">
                  <Label class="text-xs font-bold text-gray-500 uppercase">Blocked Domains</Label>
                  <textarea v-model="configForm.blockedDomains" rows="3" class="flex w-full rounded-lg border border-gray-300 bg-white px-3 py-2 text-xs font-mono shadow-sm transition-all focus:border-blue-500 focus:ring-2 focus:ring-blue-100 outline-none" placeholder="ads.com"></textarea>
                </div>
              </div>
            </form>
          </div>

          <div class="flex justify-end gap-3 px-6 py-4 border-t border-gray-100 bg-gray-50/50 shrink-0">
             <DialogClose as-child><button type="button" class="px-4 py-2 text-sm font-semibold text-gray-700 bg-white border border-gray-300 rounded-lg hover:bg-gray-50">Cancel</button></DialogClose>
             <button type="submit" form="configForm" :disabled="configLoading" class="inline-flex items-center justify-center px-6 py-2 text-sm font-bold text-white bg-blue-600 rounded-lg shadow-sm hover:bg-blue-700 transition-all active:scale-[0.98]">
               <Loader2 v-if="configLoading" class="mr-2 h-4 w-4 animate-spin" />
               {{ isBulkConfig ? 'Update All' : 'Save Changes' }}
             </button>
          </div>
        </DialogContent>
      </DialogPortal>
    </DialogRoot>

    <DialogRoot v-model:open="createDialog">
      <DialogPortal>
        <DialogOverlay class="fixed inset-0 z-50 bg-black/60 backdrop-blur-sm data-[state=open]:animate-fadeIn data-[state=closed]:animate-fadeOut" />
        <DialogContent class="fixed left-[50%] top-[50%] z-50 w-[90vw] max-w-sm translate-x-[-50%] translate-y-[-50%] rounded-xl bg-white shadow-2xl focus:outline-none data-[state=open]:animate-contentShow data-[state=closed]:animate-contentHide">
          <div class="flex items-center justify-between px-6 py-4 border-b border-gray-100 bg-white">
            <DialogTitle class="text-lg font-bold text-gray-900">{{ isBatchCreate ? 'Batch Create' : 'New Proxy' }}</DialogTitle>
            <DialogClose class="text-gray-400 hover:text-gray-600"><X class="h-5 w-5" /></DialogClose>
          </div>

          <form @submit.prevent="createProxy" class="p-6 space-y-5">
             <div class="space-y-1.5">
                <Label class="text-xs font-bold text-gray-500 uppercase">Start Port</Label>
                <input v-model="createForm.port" type="number" min="1" max="65535" class="flex h-10 w-full rounded-lg border border-gray-300 bg-white px-3 py-2 text-sm shadow-sm transition-all focus:border-blue-500 focus:ring-2 focus:ring-blue-100 outline-none" placeholder="e.g. 8080" required />
              </div>
              
              <div v-if="isBatchCreate" class="space-y-1.5 animate-in fade-in slide-in-from-top-2">
                <Label class="text-xs font-bold text-gray-500 uppercase">Quantity (Count)</Label>
                <input v-model="createForm.count" type="number" min="1" max="100" class="flex h-10 w-full rounded-lg border border-gray-300 bg-white px-3 py-2 text-sm shadow-sm transition-all focus:border-blue-500 focus:ring-2 focus:ring-blue-100 outline-none" placeholder="e.g. 10" required />
                <p class="text-[10px] text-gray-500">Will create ports from {{ createForm.port }} to {{ parseInt(createForm.port) + parseInt(createForm.count) - 1 }}</p>
              </div>

              <div class="space-y-1.5">
                <Label class="text-xs font-bold text-gray-500 uppercase">Assign to User</Label>
                <select v-model="createForm.userId" class="flex h-10 w-full rounded-lg border border-gray-300 bg-white px-3 py-2 text-sm shadow-sm transition-all focus:border-blue-500 focus:ring-2 focus:ring-blue-100 outline-none" required>
                  <option :value="null" disabled>Select a user</option>
                  <option v-for="user in users" :key="user.id" :value="user.id">{{ user.username }}</option>
                </select>
              </div>

             <div class="flex justify-end gap-3 pt-2">
              <DialogClose as-child><button type="button" class="px-4 py-2 text-sm font-semibold text-gray-700 bg-white border border-gray-300 rounded-lg hover:bg-gray-50">Cancel</button></DialogClose>
              <button type="submit" :disabled="loadingCreate" class="inline-flex items-center justify-center px-6 py-2 text-sm font-bold text-white bg-blue-600 rounded-lg shadow-sm hover:bg-blue-700 transition-all active:scale-[0.98]">
                <Loader2 v-if="loadingCreate" class="mr-2 h-4 w-4 animate-spin" />
                {{ isBatchCreate ? 'Create Batch' : 'Create' }}
              </button>
            </div>
          </form>
        </DialogContent>
      </DialogPortal>
    </DialogRoot>

    <DialogRoot v-model:open="deleteDialog">
      <DialogPortal>
        <DialogOverlay class="fixed inset-0 z-50 bg-black/60 backdrop-blur-sm data-[state=open]:animate-fadeIn data-[state=closed]:animate-fadeOut" />
        <DialogContent class="fixed left-[50%] top-[50%] z-50 w-[90vw] max-w-[400px] translate-x-[-50%] translate-y-[-50%] rounded-xl bg-white shadow-2xl focus:outline-none data-[state=open]:animate-contentShow data-[state=closed]:animate-contentHide overflow-hidden p-0">
          <div class="p-6 text-center">
            <div class="mx-auto flex h-12 w-12 items-center justify-center rounded-full bg-red-100 mb-4">
              <AlertCircle class="h-6 w-6 text-red-600" />
            </div>
            <DialogTitle class="text-lg font-bold text-gray-900">Confirm Deletion</DialogTitle>
            <div class="mt-2">
              <p class="text-sm text-gray-500 leading-relaxed">
                Permanently delete <span class="font-bold text-gray-800">{{ selectedPorts.size }}</span> selected proxies?
                <br>This action cannot be undone.
              </p>
            </div>
          </div>
          <div class="flex items-center gap-3 p-4 bg-gray-50/50 border-t border-gray-100">
            <button @click="deleteDialog = false" class="flex-1 px-4 py-2 text-sm font-semibold text-gray-700 bg-white border border-gray-300 hover:bg-gray-50 rounded-lg">Cancel</button>
            <button @click="bulkAction('delete')" :disabled="loadingBulk" class="flex-1 flex items-center justify-center gap-2 px-4 py-2 text-sm font-bold text-white bg-red-600 hover:bg-red-700 rounded-lg shadow-sm transition-all active:scale-[0.98]">
              <Loader2 v-if="loadingBulk" class="h-4 w-4 animate-spin" /> Delete All
            </button>
          </div>
        </DialogContent>
      </DialogPortal>
    </DialogRoot>

  </div>
</template>

<script setup>
import { ref, onMounted, computed, watch } from 'vue';
import { apiRequest, copyToClipboard as copyUtil } from '@/utils/api';
import AISecurityHelp from '@/components/AISecurityHelp.vue';

import {
  DialogRoot, DialogPortal, DialogOverlay, DialogContent, DialogTitle, DialogClose,
  Label, TooltipProvider, TooltipRoot, TooltipTrigger, TooltipContent
} from 'radix-vue';

import {
  ArrowLeft, ShieldCheck, Plus, RefreshCw, Copy, Loader2, Layers,
  Play, Square, TerminalSquare, Settings2, Trash2, Info,
  Terminal, Eraser, X, Activity, AlertCircle
} from 'lucide-vue-next';

const emit = defineEmits(['show-snackbar']);

// State
const proxies = ref([]);
const users = ref([]);
const logs = ref([]);
const selectedPort = ref(null); // Single selection for logs/terminal
const selectedPorts = ref(new Set()); // Bulk selection

// Dialogs
const aiDialog = ref(false);
const configDialog = ref(false);
const createDialog = ref(false);
const deleteDialog = ref(false);

// Flags
const isBatchCreate = ref(false);
const isBulkConfig = ref(false);

// Loading
const loadingRefresh = ref(false);
const loadingLogs = ref(false);
const loadingClearLogs = ref(false);
const configLoading = ref(false);
const loadingCreate = ref(false);
const loadingBulk = ref(false);

// Forms
const configForm = ref({ token: '', port: 0, bandwidth: null, startTime: '', endTime: '', forwardProxy: '', allowedDomains: '', blockedDomains: '', allowedMethods: '' });
const createForm = ref({ port: null, count: 1, userId: null });

// Helpers
const goBack = () => window.history.back();
const handleCopy = async (text) => {
  const s = await copyUtil(text);
  emit('show-snackbar', { message: s ? 'Copied!' : 'Failed', color: s ? 'success' : 'error' });
};
const formatLogTime = (log) => {
  const ts = log.timestamp || log.Timestamp;
  return ts ? new Date(ts).toLocaleTimeString('en-US', { hour12: false, hour: '2-digit', minute: '2-digit', second: '2-digit' }) : '';
};

// --- API Calls ---
const fetchProxies = async () => {
  loadingRefresh.value = true;
  try {
    const data = await apiRequest('/admin/proxy/manage', 'GET', { action: 'info' });
    proxies.value = data.map(p => ({ ...p, owner: p.owner || 'Unknown' }));
    // Re-validate selection (remove selected IDs that no longer exist)
    const currentPorts = new Set(proxies.value.map(p => p.port));
    selectedPorts.value = new Set([...selectedPorts.value].filter(p => currentPorts.has(p)));
  } catch (e) { emit('show-snackbar', { message: e.message, color: 'error' }); }
  finally { loadingRefresh.value = false; }
};

const fetchUsers = async () => {
  try {
    const data = await apiRequest('/admin/users', 'GET');
    users.value = data.map(u => ({ id: u.id, username: u.username }));
  } catch (e) { emit('show-snackbar', { message: 'Failed to load users', color: 'error' }); }
};

const fetchLogs = async () => {
  if (!selectedPort.value) return;
  loadingLogs.value = true;
  try {
    const data = await apiRequest('/logs', 'GET', { port: selectedPort.value });
    logs.value = Array.isArray(data) ? data.map(l => (typeof l === 'string' ? { message: l } : l)) : [];
  } catch (e) { emit('show-snackbar', { message: 'Log error', color: 'error' }); }
  finally { loadingLogs.value = false; }
};

const clearLogs = async () => {
  if (!selectedPort.value) return;
  loadingClearLogs.value = true;
  try {
    await apiRequest('/logs', 'DELETE', { port: selectedPort.value });
    logs.value = [];
    emit('show-snackbar', { message: 'Logs cleared', color: 'success' });
  } catch (e) { emit('show-snackbar', { message: e.message, color: 'error' }); }
  finally { loadingClearLogs.value = false; }
};

const showProxyInfo = (item) => { selectedPort.value = item.port; fetchLogs(); };

// --- Selection Logic ---
const isAllSelected = computed(() => proxies.value.length > 0 && selectedPorts.value.size === proxies.value.length);
const toggleSelection = (port) => {
  if (selectedPorts.value.has(port)) selectedPorts.value.delete(port);
  else selectedPorts.value.add(port);
};
const toggleSelectAll = () => {
  if (isAllSelected.value) selectedPorts.value.clear();
  else proxies.value.forEach(p => selectedPorts.value.add(p.port));
};
const clearSelection = () => selectedPorts.value.clear();

// --- Bulk Actions ---
const openBulkDelete = () => deleteDialog.value = true;

const bulkAction = async (action) => {
  if (selectedPorts.value.size === 0) return;
  
  if (action === 'delete') {
    // Confirmation handled by dialog
    deleteDialog.value = false; 
  }

  loadingBulk.value = true;
  let successCount = 0;
  const ports = [...selectedPorts.value];

  try {
    // Parallel processing with Promise.all might be too heavy, doing batches or sequence
    // For simplicity: Sequence or Parallel. Let's do parallel 5 at a time logic if needed, 
    // but here we just map all.
    const promises = ports.map(port => 
      apiRequest('/admin/proxy/manage', 'GET', { action, port })
        .then(() => { successCount++; })
        .catch(err => console.error(`Failed ${action} for ${port}`, err))
    );
    
    await Promise.all(promises);
    
    emit('show-snackbar', { 
      message: `${action.charAt(0).toUpperCase() + action.slice(1)}ed ${successCount}/${ports.length} proxies`, 
      color: successCount === ports.length ? 'success' : 'warning' 
    });

    if (action === 'delete') {
      selectedPorts.value.clear();
      selectedPort.value = null;
    }
    await fetchProxies();

  } finally {
    loadingBulk.value = false;
  }
};

// --- Create Logic (Single & Batch) ---
const openCreateDialog = async (batch = false) => {
  await fetchUsers();
  isBatchCreate.value = batch;
  createForm.value = { port: null, count: 1, userId: null };
  createDialog.value = true;
};

const createProxy = async () => {
  loadingCreate.value = true;
  try {
    const startPort = parseInt(createForm.value.port);
    const count = isBatchCreate.value ? parseInt(createForm.value.count) : 1;
    const userId = createForm.value.userId;

    let successCount = 0;
    const errors = [];

    // Loop create
    for (let i = 0; i < count; i++) {
      const port = startPort + i;
      try {
        await apiRequest('/admin/proxy/manage', 'GET', { action: 'create', port, userId });
        successCount++;
      } catch (err) {
        errors.push(port);
      }
    }

    if (errors.length > 0) {
      emit('show-snackbar', { message: `Created ${successCount}. Failed: ${errors.join(', ')}`, color: 'warning' });
    } else {
      emit('show-snackbar', { message: `Successfully created ${successCount} proxies`, color: 'success' });
      createDialog.value = false;
    }
    await fetchProxies();
  } catch (e) {
    emit('show-snackbar', { message: e.message, color: 'error' });
  } finally {
    loadingCreate.value = false;
  }
};

// --- Config Logic (Single & Bulk) ---
const openConfigDialog = async (item) => {
  isBulkConfig.value = false;
  try {
    // Load existing data for single
    const data = await apiRequest('/admin/proxy/manage', 'GET', { action: 'info', port: item.port });
    configForm.value = mapConfigData(data);
    configDialog.value = true;
  } catch (e) { emit('show-snackbar', { message: 'Failed to load config', color: 'error' }); }
};

const openBulkConfig = () => {
  isBulkConfig.value = true;
  // Reset form for bulk (empty means no change)
  configForm.value = { token: localStorage.getItem('token'), port: 0, bandwidth: null, startTime: '', endTime: '', forwardProxy: '', allowedDomains: '', blockedDomains: '', allowedMethods: '' };
  configDialog.value = true;
};

const mapConfigData = (data) => ({
  token: localStorage.getItem('token'),
  port: data.port,
  bandwidth: data.bandwidthLimit || 0,
  startTime: data.startTime || '',
  endTime: data.endTime || '',
  forwardProxy: data.forwardProxy || '',
  allowedDomains: (data.allowedDomains || []).join('\n'),
  blockedDomains: (data.blockedDomains || []).join('\n'),
  allowedMethods: (data.allowedMethods || []).join('\n'),
});

const saveConfig = async () => {
  configLoading.value = true;
  const ports = isBulkConfig.value ? [...selectedPorts.value] : [configForm.value.port];
  let successCount = 0;

  try {
    const payloadTemplate = {
      Token: configForm.value.token,
      Bandwidth: configForm.value.bandwidth ? parseInt(configForm.value.bandwidth) : undefined, // undefined to skip in backend if handled, or just logic here
      StartTime: configForm.value.startTime || null,
      EndTime: configForm.value.endTime || null,
      ForwardProxy: configForm.value.forwardProxy || null,
      AllowedDomains: configForm.value.allowedDomains ? configForm.value.allowedDomains.split('\n').map(d=>d.trim()).filter(d=>d) : [],
      BlockedDomains: configForm.value.blockedDomains ? configForm.value.blockedDomains.split('\n').map(d=>d.trim()).filter(d=>d) : [],
      AllowedMethods: [],
    };

    // If Bulk, we might need a more intelligent logic: 
    // Usually, bulk update means "Overwrite these fields for all". 
    // If a field is empty in the form, do we overwrite with empty or keep existing?
    // Here: Simple overwrite logic.

    const promises = ports.map(port => {
      const payload = { ...payloadTemplate, Port: port };
      return apiRequest('/proxy/config', 'POST', {}, payload)
        .then(() => successCount++)
        .catch(e => console.error(e));
    });

    await Promise.all(promises);
    
    emit('show-snackbar', { message: `Updated ${successCount}/${ports.length} proxies`, color: 'success' });
    configDialog.value = false;
    await fetchProxies();

  } catch (e) {
    emit('show-snackbar', { message: e.message, color: 'error' });
  } finally {
    configLoading.value = false;
  }
};

onMounted(() => { fetchProxies(); });
watch(selectedPort, (val) => { if(val) fetchLogs(); });
</script>

<style scoped>
/* Scrollbar */
.custom-scrollbar::-webkit-scrollbar { width: 6px; height: 6px; }
.custom-scrollbar::-webkit-scrollbar-track { background: transparent; }
.custom-scrollbar::-webkit-scrollbar-thumb { background: #cbd5e1; border-radius: 4px; }
.custom-scrollbar::-webkit-scrollbar-thumb:hover { background: #94a3b8; }

/* Animations */
@keyframes fadeIn { from { opacity: 0; } to { opacity: 1; } }
@keyframes fadeOut { from { opacity: 1; } to { opacity: 0; } }
@keyframes contentShow { from { opacity: 0; transform: translate(-50%, -48%) scale(0.96); } to { opacity: 1; transform: translate(-50%, -50%) scale(1); } }
@keyframes contentHide { from { opacity: 1; transform: translate(-50%, -50%) scale(1); } to { opacity: 0; transform: translate(-50%, -48%) scale(0.96); } }

.data-\[state\=open\]\:animate-fadeIn[data-state='open'] { animation: fadeIn 200ms ease-out; }
.data-\[state\=closed\]\:animate-fadeOut[data-state='closed'] { animation: fadeOut 200ms ease-in; }
.data-\[state\=open\]\:animate-contentShow[data-state='open'] { animation: contentShow 300ms cubic-bezier(0.16, 1, 0.3, 1); }
.data-\[state\=closed\]\:animate-contentHide[data-state='closed'] { animation: contentHide 200ms cubic-bezier(0.16, 1, 0.3, 1); }
</style>