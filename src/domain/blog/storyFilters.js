export const DateOrder = Object.freeze({
  NEWEST: 'newest',
  OLDEST: 'oldest',
});

export const DATE_ORDER_OPTIONS = Object.freeze([
  { value: DateOrder.NEWEST, label: 'Nga më e reja te më e vjetra' },
  { value: DateOrder.OLDEST, label: 'Nga më e vjetra te më e reja' },
]);

export function sortByDate(stories, order = DateOrder.NEWEST) {
  const direction = order === DateOrder.OLDEST ? 1 : -1;
  return [...stories].sort((a, b) => direction * (Date.parse(a.publishedAt) - Date.parse(b.publishedAt)));
}

export const sortByNewest = (stories) => sortByDate(stories, DateOrder.NEWEST);

export function browseStories(stories, { category = '', order = DateOrder.NEWEST, query = '' } = {}) {
  const normalizedQuery = query.trim().toLocaleLowerCase('sq');
  const matching = stories.filter((story) => {
    if (category && story.category !== category) return false;
    if (!normalizedQuery) return true;
    const searchable = [story.title, story.excerpt, story.field, story.companyName, story.position,
      story.author?.university, ...(story.skills ?? [])].filter(Boolean).join(' ').toLocaleLowerCase('sq');
    return searchable.includes(normalizedQuery);
  });
  return sortByDate(matching, order);
}
