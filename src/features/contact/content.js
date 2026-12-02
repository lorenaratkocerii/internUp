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
  if (values.name.trim().length < 2) errors.name = 'Shkruaj emrin tënd.';
  if (!EMAIL_PATTERN.test(values.email.trim())) errors.email = 'Shkruaj një email të vlefshëm.';
  if (values.subject.trim().length < 3) errors.subject = 'Shkruaj temën e mesazhit.';

  const messageLength = values.message.trim().length;
  if (messageLength < MESSAGE_MIN) errors.message = `Mesazhi duhet të ketë të paktën ${MESSAGE_MIN} karaktere.`;
  else if (messageLength > MESSAGE_MAX) errors.message = `Mesazhi mund të ketë deri në ${MESSAGE_MAX} karaktere.`;

  return errors;
}
