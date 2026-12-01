import { createStory } from '../../../domain/blog/Story';
import { getJson, sendJson } from './httpClient';

const BASE_PATH = '/api/blog/stories';
const toStory = (record) => createStory(record);

export function createHttpStoryRepository() {
  return {
    findAll: async () => (await getJson(BASE_PATH)).map(toStory),
    findPopular: async () => (await getJson(`${BASE_PATH}/popular`)).map(toStory),
    listCategories: async () => getJson('/api/blog/categories'),
    listCompanyOptions: async () => getJson('/api/blog/companies'),
    findCompanyById: async (id) => {
      try { return await getJson(`/api/blog/companies/${encodeURIComponent(id)}`); }
      catch (error) {
        if (error.message.includes('statusin 404')) return null;
        throw error;
      }
    },
    findById: async (id) => {
      const url = `${(import.meta.env.VITE_API_URL ?? 'http://localhost:5084').replace(/\/$/, '')}${BASE_PATH}/${encodeURIComponent(id)}`;
      const token = window.sessionStorage.getItem('internup:jwt');
      const response = await fetch(url, { headers: { Accept: 'application/json', ...(token ? { Authorization: `Bearer ${token}` } : {}) } });
      if (response.status === 404) return null;
      if (!response.ok) throw new Error(`Historia nuk u ngarkua (HTTP ${response.status}).`);
      return toStory(await response.json());
    },
    save: async (story) => toStory(await sendJson('POST', BASE_PATH, story)),
    setVerification: async (storyId, verified) => toStory(await sendJson('PUT', `${BASE_PATH}/${encodeURIComponent(storyId)}/verification`, { verified })),
    recordView: async (storyId) => sendJson('POST', `${BASE_PATH}/${encodeURIComponent(storyId)}/view`),
  };
}
