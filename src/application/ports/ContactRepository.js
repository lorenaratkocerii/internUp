import { assertPort } from './assertPort';

export const asContactRepository = (adapter) =>
  assertPort(adapter, 'ContactRepository', ['send', 'findAll', 'markAsRead', 'remove']);
