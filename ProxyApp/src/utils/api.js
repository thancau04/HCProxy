import axios from 'axios';
import { Preferences } from '@capacitor/preferences';

const API_BASE_URL = import.meta.env.VITE_API_BASE_URL || 'http://localhost:5243/api';

export const apiClient = axios.create({
  baseURL: API_BASE_URL,
  timeout: 10000, // Timeout 10s theo chuẩn resilience
  headers: {
    'ngrok-skip-browser-warning': 'true',
    'Content-Type': 'application/json',
    'Accept': '*/*',
  },
});

// Request Interceptor: Lấy token bất đồng bộ từ @capacitor/preferences ('auth_token')
apiClient.interceptors.request.use(
  async (config) => {
    try {
      const { value: token } = await Preferences.get({ key: 'auth_token' });
      if (token) {
        config.headers = config.headers || {};
        config.headers['Authorization'] = `Bearer ${token}`;
        // Giữ param token cho tương thích ngược
        config.params = {
          ...config.params,
          token: token,
        };
      }
    } catch (err) {
      console.warn('[API Interceptor] Failed to retrieve auth_token from Preferences:', err);
    }

    config.headers = config.headers || {};
    config.headers['ngrok-skip-browser-warning'] = 'true';

    return config;
  },
  (error) => {
    return Promise.reject(error);
  }
);

// Response Interceptor: Retry logic an toàn
// - Chỉ retry tối đa 2 lần với exponential backoff cho các request GET đọc dữ liệu tĩnh
// - TUYỆT ĐỐI KHÔNG retry đối với: POST, PUT, DELETE, PATCH và các request kiểm tra tức thời (/probe, /ping, /health)
apiClient.interceptors.response.use(
  (response) => response,
  async (error) => {
    const config = error.config;

    if (!config) {
      return Promise.reject(error);
    }

    const method = (config.method || '').toUpperCase();

    // TUYỆT ĐỐI KHÔNG retry đối với POST, PUT, DELETE, PATCH hoặc các method không phải GET
    if (method !== 'GET') {
      return Promise.reject(error);
    }

    // TUYỆT ĐỐI KHÔNG retry đối với request kiểm tra tức thời (/probe, /ping, /health)
    const url = config.url || '';
    const isProbingOrLive = /\/(probe|ping|health)($|\?|\/)/i.test(url);
    if (isProbingOrLive) {
      return Promise.reject(error);
    }

    // Chỉ retry khi gặp lỗi mạng không có phản hồi, timeout, hoặc lỗi server 5xx
    const isNetworkOr5xx = !error.response || (error.response.status >= 500 && error.response.status <= 599) || error.code === 'ECONNABORTED';
    if (!isNetworkOr5xx) {
      return Promise.reject(error);
    }

    // Khởi tạo và kiểm tra số lần retry (tối đa 2 lần)
    config.__retryCount = config.__retryCount || 0;
    const MAX_RETRIES = 2;

    if (config.__retryCount < MAX_RETRIES) {
      config.__retryCount += 1;
      // Exponential backoff: Lần 1 = 1000ms (1s), Lần 2 = 2000ms (2s)
      const delayMs = Math.pow(2, config.__retryCount - 1) * 1000;
      console.warn(`[API Retry] Retrying GET ${url} (Attempt ${config.__retryCount}/${MAX_RETRIES}) in ${delayMs}ms...`);

      await new Promise((resolve) => setTimeout(resolve, delayMs));
      return apiClient(config);
    }

    return Promise.reject(error);
  }
);

export const apiRequest = async (url, method = 'GET', params = {}, data = {}) => {
  try {
    const config = {
      method,
      url,
      params,
      data,
    };

    console.log(`[API] ${method} ${url}`, config.params);
    const response = await apiClient(config);
    return response.data;
  } catch (error) {
    console.error('[API Error]:', error);
    const message = error.response?.data?.message || error.message || 'Something went wrong';
    throw new Error(message);
  }
};

export const copyToClipboard = async (text) => {
  try {
    await navigator.clipboard.writeText(text);
    return true;
  } catch (err) {
    console.error('Copy failed:', err);
    return false;
  }
};

export default apiClient;