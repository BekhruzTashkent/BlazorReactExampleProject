// Handwritten HTTP client — consumed by generated api files.
// PoC: plain fetch. Transport abstraction is deferred.

async function request<T>(url: string, options?: RequestInit): Promise<T> {
  const res = await fetch(url, {
    headers: { 'Content-Type': 'application/json' },
    ...options,
  });
  if (!res.ok) {
    const text = await res.text().catch(() => '');
    throw new Error(`${res.status} ${res.statusText}: ${text}`);
  }
  if (res.status === 204 || res.headers.get('content-length') === '0') {
    return undefined as T;
  }
  return res.json();
}

export const apiClient = {
  get: <T>(url: string, params?: object): Promise<T> => {
    // eslint-disable-next-line @typescript-eslint/no-explicit-any
    const query = params ? '?' + new URLSearchParams(
      Object.entries(params as Record<string, unknown>)
        .filter(([, v]) => v !== undefined && v !== null)
        .map(([k, v]) => [k, String(v)])
    ).toString() : '';
    return request<T>(url + query);
  },

  post: <T>(url: string, body: unknown): Promise<T> =>
    request<T>(url, { method: 'POST', body: JSON.stringify(body) }),

  put: <T>(url: string, body: unknown): Promise<T> =>
    request<T>(url, { method: 'PUT', body: JSON.stringify(body) }),

  del: <T>(url: string): Promise<T> =>
    request<T>(url, { method: 'DELETE' }),
};
