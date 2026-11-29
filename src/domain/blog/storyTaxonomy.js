export const StoryCategory = Object.freeze({
  FIRST_INTERNSHIP: 'first-internship',
  DAY_AT_WORK: 'day-at-work',
  SKILLS_LEARNED: 'skills-learned',
  APPLICATION_DIARIES: 'application-diaries',
  LESSONS: 'lessons-i-wish-i-knew',
  INTERN_TO_EMPLOYEE: 'intern-to-employee',
  VS_EXPECTATIONS: 'internship-vs-expectations',
});

export const STORY_FIELDS = Object.freeze([
  'Zhvillim softuerësh',
  'Dizajn',
  'Të dhëna dhe AI',
  'Marketing',
  'Financa',
  'Siguri kibernetike',
  'Inxhinieri',
  'Logjistikë',
  'Edukim',
]);

export const StoryWorkMode = Object.freeze({
  REMOTE: 'Remote',
  HYBRID: 'Hybrid',
  ON_SITE: 'On-site',
});

export const WORK_MODE_LABELS = Object.freeze({
  [StoryWorkMode.REMOTE]: 'Në distancë',
  [StoryWorkMode.HYBRID]: 'Hibrid',
  [StoryWorkMode.ON_SITE]: 'Në zyrë',
});
