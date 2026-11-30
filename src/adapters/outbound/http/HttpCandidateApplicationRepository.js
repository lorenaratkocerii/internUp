import { createCandidateApplication } from '../../../domain/internship/candidateApplication';
import { getJson, sendJson } from './httpClient';

export function createHttpCandidateApplicationRepository() {
  const findReceived = async () => (await getJson('/api/company/applications')).map(createCandidateApplication);

  return {
    findById: async (id) => (await findReceived()).find((application) => application.id === id) ?? null,
    findByCompany: async (companyId) => (await findReceived()).filter((application) => application.companyId === companyId),
    findByStudent: async (email) => {
      const normalized = String(email ?? '').trim().toLowerCase();
      return (await findReceived()).filter((application) => application.student.email === normalized);
    },
    save: async (application) =>
      createCandidateApplication(
        await sendJson('PUT', `/api/company/applications/${encodeURIComponent(application.id)}/decision`, {
          status: application.status,
        }),
      ),
  };
}
