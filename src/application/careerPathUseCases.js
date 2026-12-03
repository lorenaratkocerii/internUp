import { asCareerFieldRepository } from './ports/CareerFieldRepository';

export function createCareerPathUseCases({ careerFieldRepository }) {
  const fields = asCareerFieldRepository(careerFieldRepository);

  return Object.freeze({
    listFields: () => fields.findAll(),
    getField: (fieldId) => fields.findById(fieldId),
  });
}
