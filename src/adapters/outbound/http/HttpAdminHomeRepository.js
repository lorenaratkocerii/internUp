import { getJson, sendJson } from './httpClient';

const TABLE_PATHS = {
  blog_stories: '/api/admin/blog/stories',
  blog_categories: '/api/admin/blog/categories',
  teknologjite_kompanive: '/api/admin/company/technologies',
  perfitimet_kompanive: '/api/admin/company/benefits',
  kerkesat_praktikave: '/api/admin/company/requirements',
  pergjegjesite_praktikave: '/api/admin/company/responsibilities',
  aplikimet: '/api/admin/company/applications',
  fushat: '/api/admin/fields',
  faq: '/api/admin/faq',
  universitetet: '/api/admin/universities',
  verifikimet: '/api/admin/verifications',
};
const tablePath = (tableId, rowId) => {
  const base = TABLE_PATHS[tableId] ?? `/api/admin/home/${tableId}`;
  return rowId === undefined ? base : `${base}/${encodeURIComponent(rowId)}`;
};

export function createHttpAdminHomeRepository() {
  return {
    getTableRows: async (tableId) => (await getJson(tablePath(tableId))).map((row) => Object.freeze(row)),
    createRow: (tableId, values) => sendJson('POST', tablePath(tableId), values),
    updateRow: (tableId, rowId, values) => sendJson('PUT', tablePath(tableId, rowId), values),
    deleteRow: (tableId, rowId) => sendJson('DELETE', tablePath(tableId, rowId)),
  };
}
