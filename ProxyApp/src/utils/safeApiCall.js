import { NetworkError, TimeoutError, AuthError, ServerError } from './errors';

/**
 * Utility bọc Promise/API call trả về { data, error, status }
 * Bọc bên ngoài, không làm thay đổi luồng throw error mặc định của Axios instance.
 *
 * @param {Promise|Function} promiseOrFn - Async function hoặc Promise cần thực thi
 * @returns {Promise<{ data: any, error: Error|null, status: number|null }>}
 */
export async function safeApiCall(promiseOrFn) {
  try {
    const response = typeof promiseOrFn === 'function' ? await promiseOrFn() : await promiseOrFn;

    // Trường hợp response là AxiosResponse đầy đủ (có .status và .data)
    if (response && typeof response === 'object' && 'data' in response && 'status' in response) {
      return {
        data: response.data,
        error: null,
        status: response.status,
      };
    }

    // Trường hợp response đã được unwrap data (ví dụ qua apiRequest helper)
    return {
      data: response,
      error: null,
      status: 200,
    };
  } catch (err) {
    let typedError = err;
    const status = err.response?.status || null;

    if (err.code === 'ECONNABORTED' || err.message?.toLowerCase().includes('timeout')) {
      typedError = new TimeoutError(err.message || 'Request timed out', err);
    } else if (err.isAxiosError && !err.response) {
      typedError = new NetworkError(err.message || 'Network unreachable', err);
    } else if (status === 401 || status === 403) {
      typedError = new AuthError(err.response?.data?.message || err.message || 'Unauthorized', status, err);
    } else if (status && status >= 500) {
      typedError = new ServerError(err.response?.data?.message || err.message || 'Server error', status, err);
    }

    return {
      data: null,
      error: typedError,
      status: status || (typedError.status ?? null),
    };
  }
}

export default safeApiCall;
