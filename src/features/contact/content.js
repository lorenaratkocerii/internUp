export const NAME_MAX = 120;
export const EMAIL_MAX = 150;
export const SUBJECT_MAX = 150;
export const MESSAGE_MIN = 20;
export const MESSAGE_MAX = 1000;

export const audiences = [
  { value: 'student', label: 'Student' },
  { value: 'kompani', label: 'Kompani' },
  { value: 'universitet', label: 'Universitet' },
  { value: 'tjeter', label: 'Tjetër' },
];

export const officeHours = 'E hënë – e premte, 09:00 – 17:00';

export const emptyContactForm = {
  name: '',
  email: '',
  audience: 'student',
  subject: '',
  message: '',
};

const EMAIL_PATTERN = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;

export function validateContactForm(values) {
  const errors = {};
  const name = values.name.trim();
  const email = values.email.trim();
  const subject = values.subject.trim();

  if (name.length < 2) errors.name = 'Shkruaj emrin tënd.';
  else if (name.length > NAME_MAX) errors.name = `Emri mund të ketë deri në ${NAME_MAX} karaktere.`;
  if (email.length > EMAIL_MAX || !EMAIL_PATTERN.test(email)) errors.email = 'Shkruaj një email të vlefshëm.';
  if (subject.length < 3) errors.subject = 'Shkruaj temën e mesazhit.';
  else if (subject.length > SUBJECT_MAX) errors.subject = `Tema mund të ketë deri në ${SUBJECT_MAX} karaktere.`;

  const messageLength = values.message.trim().length;
  if (messageLength < MESSAGE_MIN) errors.message = `Mesazhi duhet të ketë të paktën ${MESSAGE_MIN} karaktere.`;
  else if (messageLength > MESSAGE_MAX) errors.message = `Mesazhi mund të ketë deri në ${MESSAGE_MAX} karaktere.`;

  return errors;
}
