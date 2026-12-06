import { getJson } from './httpClient';

export function createHttpFaqRepository() {
  return {
    findAll: () => getJson('/api/faq'),
  };
}
