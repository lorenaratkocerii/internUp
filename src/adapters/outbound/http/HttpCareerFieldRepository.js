import { createStory } from '../../../domain/blog/Story';
import { createCompany } from '../../../domain/internship/Company';
import { getJson } from './httpClient';

const BASE_PATH = '/api/fields';

const toDetail = (detail) => ({
  field: detail.field,
  companies: detail.companies.map((company) => ({ ...createCompany(company), activePositions: company.activePositions })),
  stories: detail.stories.map(createStory),
  skillDemand: detail.skillDemand,
});

export function createHttpCareerFieldRepository() {
  return {
    findAll: async () => getJson(BASE_PATH),
    findById: async (id) => {
      try {
        return toDetail(await getJson(`${BASE_PATH}/${encodeURIComponent(id)}`));
      } catch (error) {
        if (error.message.includes('statusin 404')) return null;
        throw error;
      }
    },
  };
}
