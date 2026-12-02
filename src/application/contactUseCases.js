import { asContactRepository } from './ports/ContactRepository';

export function createContactUseCases({ contactRepository }) {
  const contact = asContactRepository(contactRepository);

  return Object.freeze({
    sendMessage: (message) => contact.send(message),
    getMessages: (options) => contact.findAll(options),
    markAsRead: (id) => contact.markAsRead(id),
    deleteMessage: (id) => contact.remove(id),
  });
}
