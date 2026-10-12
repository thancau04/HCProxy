<template>
  <div class="bg-white rounded-xl shadow-sm border border-gray-100 p-6">
    
    <div class="mb-6">
      <label class="block text-xs font-bold text-gray-500 uppercase tracking-wider mb-2">
        Add Ports
      </label>
      <div class="flex gap-2">
        <div class="relative flex-1">
          <div class="absolute inset-y-0 left-0 pl-3 flex items-center pointer-events-none">
            <Network class="h-4 w-4 text-gray-400" />
          </div>
          <input 
            v-model="portInput" 
            type="text" 
            placeholder="Enter ports (e.g., 4562 or 4562,4563)" 
            class="block w-full pl-10 pr-3 py-2.5 border border-gray-200 rounded-lg text-sm placeholder-gray-400 focus:outline-none focus:border-blue-500 focus:ring-1 focus:ring-blue-500 transition-all"
            :class="{'border-red-300 focus:border-red-500 focus:ring-red-500': portError}"
            @keyup.enter="confirmPorts(portInput)"
            @input="portError = ''"
          />
        </div>
        <button 
          @click="confirmPorts(portInput)"
          class="bg-blue-600 hover:bg-blue-700 text-white p-2.5 rounded-lg transition-colors shadow-sm active:scale-95"
        >
          <Plus class="h-5 w-5" />
        </button>
      </div>
      <p v-if="portError" class="mt-1 text-xs text-red-500 font-medium flex items-center gap-1">
        <AlertCircle class="h-3 w-3" /> {{ portError }}
      </p>
    </div>

    <div v-if="suggestedPorts.length" class="mb-6 animate-fadeIn">
      <div class="text-xs text-gray-400 font-medium mb-2">Suggested available ports:</div>
      <div class="flex flex-wrap gap-2">
        <button 
          v-for="port in suggestedPorts" 
          :key="port" 
          @click="addSuggestedPort(port)"
          class="flex items-center gap-1 px-2.5 py-1 rounded-md bg-blue-50 text-blue-700 border border-blue-100 text-xs font-mono font-medium hover:bg-blue-100 hover:border-blue-200 transition-all active:scale-95"
        >
          <Hash class="h-3 w-3 opacity-50" />
          {{ port }}
        </button>
      </div>
    </div>

    <div v-if="ports.length" class="mb-6 animate-fadeIn">
      <div class="flex items-center justify-between mb-2">
        <div class="text-xs text-gray-500 font-medium">Selected ports ({{ ports.length }})</div>
        <button @click="ports = []" class="text-[10px] text-red-500 hover:underline">Clear all</button>
      </div>
      
      <div class="flex flex-wrap gap-2 p-3 bg-gray-50 rounded-lg border border-gray-100 max-h-[150px] overflow-y-auto custom-scrollbar">
        <div 
          v-for="port in ports" 
          :key="port" 
          class="group flex items-center gap-2 px-3 py-1.5 rounded-full bg-white border border-gray-200 text-gray-700 text-sm font-mono shadow-sm"
        >
          <span class="w-1.5 h-1.5 rounded-full bg-green-500"></span>
          {{ port }}
          <button 
            @click="removePort(port)" 
            class="ml-1 p-0.5 text-gray-400 hover:text-red-500 hover:bg-red-50 rounded-full transition-colors"
          >
            <X class="h-3 w-3" />
          </button>
        </div>
      </div>
    </div>

    <button 
      @click="createProxies"
      :disabled="!ports.length || loading"
      class="w-full flex items-center justify-center gap-2 py-3 px-4 rounded-lg text-sm font-bold text-white transition-all shadow-md disabled:opacity-50 disabled:cursor-not-allowed disabled:shadow-none"
      :class="loading ? 'bg-gray-400' : 'bg-gradient-to-r from-blue-600 to-blue-500 hover:from-blue-700 hover:to-blue-600 hover:shadow-lg active:scale-[0.98]'"
    >
      <Loader2 v-if="loading" class="h-4 w-4 animate-spin" />
      <CheckCircle2 v-else class="h-4 w-4" />
      <span>{{ loading ? 'Creating...' : 'Create Proxies' }}</span>
    </button>

  </div>
</template>

<script setup>
import { ref, computed, onMounted } from 'vue';
import { apiRequest } from '@/utils/api';
import { Network, Plus, AlertCircle, Hash, X, Loader2, CheckCircle2 } from 'lucide-vue-next';

// Emits để báo cho parent hiển thị Toast
const emit = defineEmits(['proxy-created', 'show-toast']);

const portInput = ref('');
const ports = ref([]);
const usedPorts = ref([]);
const loading = ref(false);
const portError = ref('');

const fetchUsedPorts = async () => {
  try {
    const data = await apiRequest('/server/info');
    const proxies = data.Proxies ? JSON.parse(data.Proxies) : [];
    if (Array.isArray(proxies)) {
      usedPorts.value = proxies.map(proxy => proxy.Port).filter(p => typeof p === 'number');
    }
  } catch (error) {
    emit('show-toast', { message: error.message, color: 'error' });
  }
};

const suggestedPorts = computed(() => {
  const suggestions = [];
  let port = 1024;
  while (suggestions.length < 5 && port <= 65535) {
    if (!usedPorts.value.includes(port) && !ports.value.includes(port)) {
      suggestions.push(port);
    }
    port++;
  }
  return suggestions;
});

const validateAndParsePorts = (input) => {
  const rawPorts = input.split(',').map(p => parseInt(p.trim())).filter(p => p >= 1 && p <= 65535 && !isNaN(p));
  if (!rawPorts.length) return { error: 'Invalid ports. Use numbers 1-65535.' };

  const duplicates = rawPorts.filter(p => usedPorts.value.includes(p) || ports.value.includes(p));
  if (duplicates.length) return { error: `Ports already used/selected: ${duplicates.join(', ')}` };

  const uniquePorts = [...new Set(rawPorts)];
  if (uniquePorts.length < rawPorts.length) return { error: 'Duplicate ports in input.' };

  return { data: uniquePorts };
};

const confirmPorts = (inputValue) => {
  const input = (inputValue || '').trim();
  if (!input) return;

  const result = validateAndParsePorts(input);
  if (result.error) {
    portError.value = result.error;
    return;
  }

  ports.value = [...ports.value, ...result.data];
  portInput.value = '';
  portError.value = '';
};

const addSuggestedPort = (port) => {
  if (!ports.value.includes(port) && !usedPorts.value.includes(port)) {
    ports.value.push(port);
  }
};

const removePort = (port) => {
  ports.value = ports.value.filter(p => p !== port);
};

const createProxies = async () => {
  // Add input còn sót lại
  if (portInput.value.trim()) {
    const result = validateAndParsePorts(portInput.value);
    if (result.error) {
      portError.value = result.error;
      return;
    }
    ports.value = [...ports.value, ...result.data];
    portInput.value = '';
  }

  if (!ports.value.length) {
    portError.value = 'No ports selected';
    return;
  }

  loading.value = true;
  let successCount = 0;

  for (const port of ports.value) {
    try {
      await apiRequest('/proxy/create', 'GET', { port });
      usedPorts.value.push(port);
      successCount++;
    } catch (error) {
      console.error(`Port ${port} failed:`, error);
    }
  }

  const isAllSuccess = successCount === ports.value.length;
  
  if (successCount > 0) {
    emit('show-toast', { 
      message: `Successfully created ${successCount} proxies.`, 
      color: isAllSuccess ? 'success' : 'warning' 
    });
    ports.value = ports.value.filter(p => !usedPorts.value.includes(p));
    emit('proxy-created'); // Báo cho parent reload list
  } else {
    emit('show-toast', { message: 'Failed to create proxies.', color: 'error' });
  }
  
  loading.value = false;
};

onMounted(fetchUsedPorts);
</script>

<style scoped>
.custom-scrollbar::-webkit-scrollbar { width: 4px; }
.custom-scrollbar::-webkit-scrollbar-thumb { background: #e5e7eb; border-radius: 4px; }
.animate-fadeIn { animation: fadeIn 0.3s ease-out; }
@keyframes fadeIn { from { opacity: 0; transform: translateY(5px); } to { opacity: 1; transform: translateY(0); } }
</style>