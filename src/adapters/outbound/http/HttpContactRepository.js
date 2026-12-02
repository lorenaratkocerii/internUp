import { getJson, sendJson } from './httpClient';

const API_URL = (import.meta.env.VITE_API_URL ?? 'http://localhost:5084').replace(/\/$/, '');
const ADMIN_PATH = '/api/admin/contact';

export function createHttpContactRepository() {
  return {
    findAll: ({ unreadOnly = false } = {}) => getJson(ADMIN_PATH, { unreadOnly: unreadOnly ? 'true' : '' }),
    markAsRead: (id) => sendJson('PUT', `${ADMIN_PATH}/${encodeURIComponent(id)}/read`),
    remove: (id) => sendJson('DELETE', `${ADMIN_PATH}/${encodeURIComponent(id)}`),
    send: async (message) => {
      let response;
      try {
        response = await fetch(`${API_URL}/api/contact`, {
          method: 'POST',
          headers: { Accept: 'application/json', 'Content-Type': 'application/json' },
          body: JSON.stringify({
            name: message.name.trim(),
            email: message.email.trim(),
            audience: message.audience,
            subject: message.subject.trim(),
            message: message.message.trim(),
          }),
        });
      } catch {
        throw new Error('Nuk u lidhëm me serverin. Kontrollo internetin dhe provo përsëri.');
      }

      if (response.status === 400) {
        const problem = await response.json().catch(() => null);
        throw new Error(problem?.title || 'Disa të dhëna nuk janë të sakta.');
      }
      if (!response.ok) throw new Error('Mesazhi nuk u dërgua për shkak të një problemi në server. Provo përsëri më vonë.');
      return response.json();
    },
  };
}
