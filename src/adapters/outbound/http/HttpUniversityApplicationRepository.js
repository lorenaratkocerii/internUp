import { getJson } from './httpClient';

export function createHttpUniversityApplicationRepository() {
  let pending = null;
  const load = () => {
    pending ??= getJson('/api/universities/me/applications').finally(() => {
      setTimeout(() => {
        pending = null;
      }, 1000);
    });
    return pending;
  };

  return {
    findById: async (id) => (await load()).find((application) => application.id === id) ?? null,
    findByCompany: async () => [],
    findByStudent: async (email) => {
      const normalized = String(email ?? '').trim().toLowerCase();
      return (await load()).filter((application) => application.studentEmail.toLowerCase() === normalized);
    },
    save: async () => {
      throw new Error('Universiteti nuk mund të ndryshojë aplikimet.');
    },
  };
}
