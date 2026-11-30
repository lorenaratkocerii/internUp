import { createInternship } from '../../../domain/internship/Internship';
import { findMatchingInternships } from '../../../domain/internship/internshipSearch';
import { getJson, sendJson } from './httpClient';

const toInternship = (record) => createInternship(record);

const orNull = async (request) => {
  try {
    return await request();
  } catch (error) {
    if (error.message.includes('statusin 404')) return null;
    throw error;
  }
};

export function createHttpInternshipRepository() {
  const findAll = async () => (await getJson('/api/internships')).map(toInternship);

  return {
    findFeatured: async () => (await findAll()).filter((internship) => internship.featured),
    search: async (criteria) => findMatchingInternships(await findAll(), criteria),
    findAll,
    findById: async (id) => {
      const record = await orNull(() => getJson(`/api/internships/${encodeURIComponent(id)}`));
      return record ? toInternship(record) : null;
    },
    findByCompany: async (companyId) =>
      ((await orNull(() => getJson(`/api/companies/${encodeURIComponent(companyId)}/internships`))) ?? []).map(toInternship),
    save: async (internship) =>
      toInternship(
        await sendJson('PUT', `/api/company/internships/${encodeURIComponent(internship.id)}`, {
          title: internship.title,
          description: internship.description,
          responsibilities: internship.responsibilities,
          requirements: internship.requirements,
          skills: internship.skills,
          location: internship.location,
          workMode: internship.workMode,
          durationMonths: internship.durationMonths,
          schedule: internship.schedule,
          seats: internship.seats,
          paid: internship.paid,
          stipend: internship.stipend,
          opensAt: internship.opensAt,
          closesAt: internship.closesAt,
        }),
      ),
    remove: async (id) => sendJson('DELETE', `/api/company/internships/${encodeURIComponent(id)}`),
  };
}
