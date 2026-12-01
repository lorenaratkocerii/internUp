const API_URL = (import.meta.env.VITE_API_URL ?? 'http://localhost:5084').replace(/\/$/, '');

const recheckSessionOnAuthError = (response) => {
  if (response.status === 401 || response.status === 403) window.dispatchEvent(new Event('internup:auth-change'));
};

export async function getJson(path, params = {}) {
  const url = new URL(`${API_URL}${path}`);
  for (const [key, value] of Object.entries(params)) {
    if (value) url.searchParams.set(key, value);
  }

  const token = window.sessionStorage.getItem('internup:jwt');
  const response = await fetch(url, { headers: { Accept: 'application/json', ...(token ? { Authorization: `Bearer ${token}` } : {}) } });
  if (!response.ok) {
    recheckSessionOnAuthError(response);
    throw new Error(`Kërkesa ${path} dështoi me statusin ${response.status}.`);
  }
  return response.json();
}

export async function sendJson(method, path, body) {
  const token = window.sessionStorage.getItem('internup:jwt');
  const response = await fetch(`${API_URL}${path}`, {
    method,
    headers: { Accept: 'application/json', ...(body === undefined ? {} : { 'Content-Type': 'application/json' }), ...(token ? { Authorization: `Bearer ${token}` } : {}) },
    body: body === undefined ? undefined : JSON.stringify(body),
  });

  if (!response.ok) {
    recheckSessionOnAuthError(response);
    const problem = await response.json().catch(() => null);
    const firstError = problem?.errors ? Object.values(problem.errors).flat()[0] : null;
    throw new Error(firstError || problem?.title || `Kërkesa ${path} dështoi me statusin ${response.status}.`);
  }
  return response.status === 204 ? null : response.json();
}
