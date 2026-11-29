import { getJson, sendJson } from './httpClient';

export async function syncLegacyStudentApplications(email) {
  let saved;
  try {
    saved = JSON.parse(window.localStorage.getItem('internup:candidate-applications') ?? '{}');
  } catch {
    return;
  }
  const legacy = Object.values(saved).filter((application) =>
    application?.student?.email?.trim().toLowerCase() === String(email ?? '').trim().toLowerCase());
  for (const application of legacy) {
    try {
      await sendJson('POST', '/api/student/applications', {
        internshipId: application.internshipId,
        cv: application.cv,
        coverLetter: application.coverLetter,
        message: application.message,
      });
    } catch (error) {
      if (!/tashmë|ekziston/i.test(error.message)) continue;
    }
  }
}

export function createHttpStudentApplicationRepository() {
  return {
    findByStudent: async () => getJson('/api/student/applications'),
    save: async (application) => sendJson('POST', '/api/student/applications', {
      internshipId: application.internshipId,
      cv: application.cv,
      coverLetter: application.coverLetter,
      message: application.message,
    }),
  };
}
