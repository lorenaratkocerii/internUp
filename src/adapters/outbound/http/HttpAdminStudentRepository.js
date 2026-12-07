import { getJson, sendJson } from './httpClient';

export const createHttpAdminStudentRepository = () => ({
  findAll: () => getJson('/api/admin/students'),
  getAnalytics: () => getJson('/api/admin/student-analytics'),
  setActive: (id, isActive) => sendJson('PUT', `/api/admin/students/${id}/status`, { isActive }),
  delete: (id) => sendJson('DELETE', `/api/admin/students/${id}`),
});
