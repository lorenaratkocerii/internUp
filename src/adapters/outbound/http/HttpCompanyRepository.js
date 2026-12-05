import { createCompany } from '../../../domain/internship/Company';
import { getJson, sendJson } from './httpClient';

const PARTNERS_ON_HOME = 6;

const orNull = async (request) => {
  try {
    return await request();
  } catch (error) {
    if (error.message.includes('statusin 404')) return null;
    throw error;
  }
};

export function createHttpCompanyRepository() {
  const findAll = async () => (await getJson('/api/companies')).map(createCompany);

  return {
    findPartners: async () => (await findAll()).slice(0, PARTNERS_ON_HOME),
    findAll,
    findById: async (id) => {
      const record = await orNull(() => getJson(`/api/companies/${encodeURIComponent(id)}`));
      return record ? createCompany(record) : null;
    },
    findMine: async () => createCompany(await getJson('/api/company/profile')),
    save: async (company) =>
      createCompany(
        await sendJson('PUT', '/api/company/profile', {
          name: company.name,
          shortDescription: company.shortDescription,
          description: company.description,
          location: company.location,
          website: company.website,
          industry: company.industry,
          foundedYear: company.foundedYear,
          size: company.size,
          logo: company.logo,
          history: company.history,
          culture: company.culture,
          workMode: company.workMode,
          coverImage: company.coverImage,
          coverAlt: company.coverAlt,
          technologies: company.technologies,
          benefits: company.benefits,
        }),
      ),
  };
}
