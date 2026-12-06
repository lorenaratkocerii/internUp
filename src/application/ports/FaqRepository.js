import { assertPort } from './assertPort';

export const asFaqRepository = (adapter) => assertPort(adapter, 'FaqRepository', ['findAll']);
