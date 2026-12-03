import { assertPort } from './assertPort';

export const asCareerFieldRepository = (adapter) =>
  assertPort(adapter, 'CareerFieldRepository', ['findAll', 'findById']);
