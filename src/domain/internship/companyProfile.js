import { WorkMode } from './Internship';

export const COMPANY_SIZES = Object.freeze([
  '1–10 punonjës',
  '11–50 punonjës',
  '51–200 punonjës',
  '201–500 punonjës',
  '500+ punonjës',
]);

export function normalizeCompanySize(value) {
  const compact = String(value ?? '').replace(/\s*punonjës\s*/i, '').replace(/[-–]/g, '–').trim();
  return COMPANY_SIZES.find((size) => size.startsWith(`${compact} `)) ?? String(value ?? '');
}
export const COMPANY_INDUSTRIES = Object.freeze([
  'Software',
  'Dizajn',
  'Marketing',
  'Të dhëna',
  'Sisteme',
  'Cloud',
  'Fintech',
  'Energji',
  'Elektronikë',
  'Edukim',
  'Inteligjencë artificiale',
  'Siguri kibernetike',
  'E-commerce',
  'Konsulencë',
  'Logjistikë',
  'Tjetër',
]);

export const COMPANY_WORK_MODES = Object.freeze([
  { value: WorkMode.REMOTE, label: 'Në distancë' },
  { value: WorkMode.HYBRID, label: 'Hibrid' },
  { value: WorkMode.ON_SITE, label: 'Në zyrë' },
]);

const FIRST_YEAR = 1900;
const MAX_LIST_ITEMS = 20;
const MAX_TECHNOLOGY_LENGTH = 60;
const MAX_BENEFIT_LENGTH = 150;
const MAX_COVER_ALT_LENGTH = 300;

export function profileListItems(text) {
  const seen = new Set();
  return String(text ?? '')
    .split('\n')
    .map((item) => item.trim())
    .filter((item) => {
      const key = item.toLowerCase();
      if (!item || seen.has(key)) return false;
      seen.add(key);
      return true;
    });
}

export function companyProfileDraft(company) {
  return {
    name: company.name ?? '',
    shortDescription: company.shortDescription ?? '',
    description: company.description ?? '',
    location: company.location ?? '',
    website: company.website ?? '',
    industry: company.industry ?? '',
    foundedYear: company.foundedYear ? String(company.foundedYear) : '',
    size: normalizeCompanySize(company.size),
    logo: company.logo ?? '',
    history: company.history ?? '',
    culture: company.culture ?? '',
    workMode: company.workMode ?? '',
    coverImage: company.coverImage ?? '',
    coverAlt: company.coverAlt ?? '',
    technologies: (company.technologies ?? []).join('\n'),
    benefits: (company.benefits ?? []).join('\n'),
  };
}

export function validateCompanyProfile(draft, now = new Date()) {
  const errors = {};
  const text = (name) => String(draft[name] ?? '').trim();
  const required = [
    ['name', 'Emri i kompanisë'],
    ['shortDescription', 'Përshkrimi i shkurtër'],
    ['description', 'Përshkrimi'],
    ['location', 'Lokacioni'],
    ['industry', 'Industria'],
    ['foundedYear', 'Viti i themelimit'],
    ['size', 'Madhësia'],
  ];
  for (const [name, label] of required) {
    if (!text(name)) errors[name] = `Plotëso fushën "${label}".`;
  }
  if (!errors.name && text('name').length < 2) errors.name = 'Emri duhet të ketë të paktën 2 karaktere.';
  if (!errors.shortDescription && text('shortDescription').length > 160) {
    errors.shortDescription = 'Përshkrimi i shkurtër duhet të ketë deri në 160 karaktere.';
  }
  if (!errors.description && text('description').length < 30) errors.description = 'Shkruaj të paktën 30 karaktere.';
  if (text('website') && !/^https?:\/\/[^\s.]+(\.[^\s.]+)+/i.test(text('website'))) {
    errors.website = 'Website duhet të fillojë me https:// ose http://.';
  }
  const year = Number(text('foundedYear'));
  if (!errors.foundedYear && (!Number.isInteger(year) || year < FIRST_YEAR || year > now.getFullYear())) {
    errors.foundedYear = `Shkruaj një vit nga ${FIRST_YEAR} deri në ${now.getFullYear()}.`;
  }
  if (!errors.size && !COMPANY_SIZES.includes(text('size'))) errors.size = 'Zgjidh madhësinë nga lista.';
  if (!COMPANY_WORK_MODES.some((mode) => mode.value === text('workMode'))) errors.workMode = 'Zgjidh mënyrën e punës.';
  if (text('coverAlt').length > MAX_COVER_ALT_LENGTH) {
    errors.coverAlt = `Përshkrimi i kopertinës duhet të ketë deri në ${MAX_COVER_ALT_LENGTH} karaktere.`;
  }
  const lists = [
    ['technologies', 'teknologji', MAX_TECHNOLOGY_LENGTH],
    ['benefits', 'përfitime', MAX_BENEFIT_LENGTH],
  ];
  for (const [name, label, maxLength] of lists) {
    const items = profileListItems(draft[name]);
    if (items.length > MAX_LIST_ITEMS) errors[name] = `Shto deri në ${MAX_LIST_ITEMS} ${label}.`;
    else if (items.some((item) => item.length > maxLength)) errors[name] = `Çdo rresht duhet të ketë deri në ${maxLength} karaktere.`;
  }
  return errors;
}
