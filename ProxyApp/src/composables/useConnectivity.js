import { ref, onMounted, onUnmounted } from 'vue';
import { Network } from '@capacitor/network';

/**
 * Composable useConnectivity
 * Theo dõi trạng thái kết nối mạng qua @capacitor/network với fallback navigator.onLine.
 * Tự động giải phóng listener khi unmount để chống rò rỉ bộ nhớ (memory leak) trên WebView.
 */
export function useConnectivity() {
  const isConnected = ref(
    typeof navigator !== 'undefined' ? navigator.onLine : true
  );
  const connectionType = ref('unknown'); // 'wifi' | 'cellular' | 'none' | 'unknown'
  let networkListenerHandle = null;

  const handleWebOnline = () => {
    isConnected.value = true;
  };

  const handleWebOffline = () => {
    isConnected.value = false;
    connectionType.value = 'none';
  };

  const checkStatus = async () => {
    try {
      const status = await Network.getStatus();
      isConnected.value = status.connected;
      connectionType.value = status.connectionType;
    } catch (err) {
      console.warn('[useConnectivity] Capacitor Network getStatus fallback:', err);
      if (typeof navigator !== 'undefined') {
        isConnected.value = navigator.onLine;
      }
    }
  };

  onMounted(async () => {
    // Kiểm tra trạng thái mạng khởi tạo
    await checkStatus();

    // Đăng ký listener từ @capacitor/network
    try {
      networkListenerHandle = await Network.addListener('networkStatusChange', (status) => {
        isConnected.value = status.connected;
        connectionType.value = status.connectionType;
      });
    } catch (err) {
      console.warn('[useConnectivity] Không thể gắn Capacitor listener, dùng Web Event fallback:', err);
    }

    // Đăng ký fallback web event listeners
    if (typeof window !== 'undefined') {
      window.addEventListener('online', handleWebOnline);
      window.addEventListener('offline', handleWebOffline);
    }
  });

  onUnmounted(async () => {
    // Giải phóng listener @capacitor/network
    if (networkListenerHandle && typeof networkListenerHandle.remove === 'function') {
      try {
        await networkListenerHandle.remove();
      } catch (err) {
        console.warn('[useConnectivity] Lỗi gỡ listener handle:', err);
      }
      networkListenerHandle = null;
    } else {
      try {
        await Network.removeAllListeners();
      } catch (err) {
        console.warn('[useConnectivity] Lỗi removeAllListeners:', err);
      }
    }

    // Dọn dẹp fallback web listeners
    if (typeof window !== 'undefined') {
      window.removeEventListener('online', handleWebOnline);
      window.removeEventListener('offline', handleWebOffline);
    }
  });

  return {
    isConnected,
    connectionType,
    checkStatus,
  };
}

export default useConnectivity;
