export class ApiError extends Error {
  constructor(status, message, errors = null, problem = null) {
    super(message);
    this.name = 'ApiError';
    this.status = status;
    this.errors = errors;
    this.problem = problem;
  }
}

export async function apiRequest(url, options = {}) {
  const { method = 'GET', body = undefined, headers: extraHeaders = undefined, timeoutMs = 10000, signal = undefined } = options;
  const controller = new AbortController();
  const timer = setTimeout(() => controller.abort(), timeoutMs);

  const onExternalAbort = () => controller.abort();
  if (signal) {
    if (signal.aborted) controller.abort();
    else signal.addEventListener('abort', onExternalAbort, { once: true });
  }

  try {
    const headers = { Accept: 'application/json', ...(extraHeaders || {}) };
    const fetchOpts = {
      method,
      credentials: 'same-origin',
      headers,
      signal: controller.signal,
    };

    if (body !== undefined) {
      headers['Content-Type'] = 'application/json';
      fetchOpts.body = typeof body === 'string' ? body : JSON.stringify(body);
    }

    const res = await fetch(url, fetchOpts);

    if (res.status === 204) return null;

    const text = await res.text();
    let data = null;
    if (text) {
      try {
        data = JSON.parse(text);
      } catch {
        data = text;
      }
    }

    if (!res.ok) {
      const msg = (data && typeof data === 'object' && (data.detail || data.title))
        ? (data.detail || data.title)
        : `Yêu cầu thất bại (${res.status})`;
      const errors = data && typeof data === 'object' ? data.errors || null : null;
      throw new ApiError(res.status, msg, errors, data);
    }

    return data;
  } catch (err) {
    if (err instanceof ApiError) throw err;
    if (err && err.name === 'AbortError') {
      throw new ApiError(0, 'Yêu cầu đã hết thời gian chờ hoặc bị hủy.');
    }
    throw new ApiError(0, 'Không thể kết nối máy chủ. Vui lòng kiểm tra mạng và thử lại.');
  } finally {
    clearTimeout(timer);
    if (signal) signal.removeEventListener('abort', onExternalAbort);
  }
}

export const apiGet = (url, opts) => apiRequest(url, { ...opts, method: 'GET' });
export const apiPost = (url, body, opts) => apiRequest(url, { ...opts, method: 'POST', body });
export const apiPut = (url, body, opts) => apiRequest(url, { ...opts, method: 'PUT', body });
export const apiPatch = (url, body, opts) => apiRequest(url, { ...opts, method: 'PATCH', body });
export const apiDelete = (url, opts) => apiRequest(url, { ...opts, method: 'DELETE' });
