import { getJson, sendJson } from './httpClient';

const BLOG_TABLE_PATHS = {
  blog_stories: '/api/admin/blog/stories',
  blog_categories: '/api/admin/blog/categories',
};
const tablePath = (tableId, rowId) => {
  const base = BLOG_TABLE_PATHS[tableId] ?? `/api/admin/home/${tableId}`;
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
