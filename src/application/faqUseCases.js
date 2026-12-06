import { asFaqRepository } from './ports/FaqRepository';

export function createFaqUseCases({ faqRepository }) {
  const faq = asFaqRepository(faqRepository);

  return Object.freeze({
    listQuestions: () => faq.findAll(),
  });
}
