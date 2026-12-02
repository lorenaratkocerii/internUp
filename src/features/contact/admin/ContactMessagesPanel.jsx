import { Mail, Reply, Trash2 } from 'lucide-react';
import { useCallback, useEffect, useState } from 'react';
import { useAsyncData } from '../../home/hooks/useAsyncData';
import { audiences } from '../content';

export const CONTACT_ADMIN_VIEW = 'mesazhet_kontaktit';

const audienceLabels = Object.fromEntries(audiences.map((audience) => [audience.value, audience.label]));

const dateFormat = new Intl.DateTimeFormat('sq', { dateStyle: 'medium', timeStyle: 'short' });
const formatDate = (value) => {
  const date = new Date(value);
  return Number.isNaN(date.getTime()) ? '—' : dateFormat.format(date);
};

const filters = [
  { id: 'all', label: 'Të gjitha' },
  { id: 'unread', label: 'Të palexuara' },
];

export function ContactMessagesPanel({ useCases }) {
  const [filter, setFilter] = useState('all');
  const [version, setVersion] = useState(0);
  const load = useCallback(
    () => useCases.getMessages({ unreadOnly: filter === 'unread' }),
    [useCases, filter, version],
  );
  const { status, data } = useAsyncData(load);
  const [readIds, setReadIds] = useState(() => new Set());
  const [removedIds, setRemovedIds] = useState(() => new Set());
  const [selectedId, setSelectedId] = useState(null);
  const [notice, setNotice] = useState(null);

  useEffect(() => {
    setReadIds(new Set());
    setRemovedIds(new Set());
  }, [data]);

  const messages = (data ?? [])
    .filter((message) => !removedIds.has(message.id))
    .map((message) => (readIds.has(message.id) ? { ...message, isRead: true } : message));
  const selected = messages.find((message) => message.id === selectedId) ?? null;
  const unreadCount = messages.filter((message) => !message.isRead).length;

  const openMessage = async (message) => {
    setSelectedId(message.id);
    setNotice(null);
    if (message.isRead) return;
    try {
      await useCases.markAsRead(message.id);
      setReadIds((current) => new Set(current).add(message.id));
    } catch (error) {
      setNotice({ type: 'error', text: error.message });
    }
  };

  const deleteMessage = async (message) => {
    if (!window.confirm(`A je i sigurt që do ta fshish mesazhin nga "${message.name}"?\n\nKy veprim nuk mund të zhbëhet.`)) return;
    try {
      await useCases.deleteMessage(message.id);
      setRemovedIds((current) => new Set(current).add(message.id));
      setSelectedId(null);
      setNotice({ type: 'success', text: 'Mesazhi u fshi.' });
    } catch (error) {
      setNotice({ type: 'error', text: error.message });
    }
  };

  const changeFilter = (nextFilter) => {
    setFilter(nextFilter);
    setSelectedId(null);
    setNotice(null);
  };

  return (
    <section aria-labelledby="kontakt-admin-titulli">
      <div className="mb-5 flex flex-wrap items-end justify-between gap-3">
        <div>
          <p className="text-xs font-semibold tracking-[0.14em] text-cream/45 uppercase">Kontakti · {CONTACT_ADMIN_VIEW}</p>
          <h1 id="kontakt-admin-titulli" className="font-display text-3xl font-medium tracking-tight">
            Mesazhet e kontaktit
          </h1>
        </div>
        <div className="flex items-center gap-3">
          {status === 'success' && (
            <span className="text-sm text-cream/55">
              {messages.length} mesazhe{filter === 'all' && ` · ${unreadCount} të palexuara`}
            </span>
          )}
          <div role="group" aria-label="Filtro mesazhet" className="flex rounded-[10px] border border-cream/10 p-0.5">
            {filters.map((item) => (
              <button
                key={item.id}
                type="button"
                onClick={() => changeFilter(item.id)}
                aria-pressed={filter === item.id}
                className={`min-h-9 rounded-[8px] px-3 text-sm transition-colors ${
                  filter === item.id ? 'bg-cream font-semibold text-charcoal' : 'text-cream/70 hover:text-cream'
                }`}
              >
                {item.label}
              </button>
            ))}
          </div>
        </div>
      </div>

      {notice && (
        <p
          role={notice.type === 'error' ? 'alert' : 'status'}
          className={`mb-4 rounded-[10px] border p-3 text-sm ${
            notice.type === 'error' ? 'border-terracotta/40 bg-terracotta/10' : 'border-cream/15 bg-cream/[0.05]'
          }`}
        >
          {notice.text}
        </p>
      )}

      {status === 'loading' && !data && <p className="text-sm text-cream/60">Duke u ngarkuar…</p>}
      {status === 'error' && (
        <div role="alert" className="rounded-[10px] border border-terracotta/40 bg-terracotta/10 p-4 text-sm">
          Mesazhet nuk u ngarkuan. Sigurohu që API është duke punuar.
          <button type="button" onClick={() => setVersion((current) => current + 1)} className="ml-2 font-semibold underline underline-offset-4">
            Provo përsëri
          </button>
        </div>
      )}

      {data && status !== 'error' && messages.length === 0 && (
        <p className="rounded-[14px] border border-cream/10 px-4 py-10 text-center text-sm text-cream/55">
          {filter === 'unread' ? 'Nuk ka mesazhe të palexuara.' : 'Ende nuk ka mesazhe nga faqja e kontaktit.'}
        </p>
      )}

      {data && status !== 'error' && messages.length > 0 && (
        <div className="grid gap-4 xl:grid-cols-[minmax(0,26rem)_minmax(0,1fr)]">
          <ul className="divide-y divide-cream/10 self-start overflow-hidden rounded-[14px] border border-cream/10">
            {messages.map((message) => {
              const isActive = message.id === selectedId;
              return (
                <li key={message.id}>
                  <button
                    type="button"
                    onClick={() => openMessage(message)}
                    aria-current={isActive ? 'true' : undefined}
                    className={`flex w-full gap-3 px-4 py-3.5 text-left transition-colors ${
                      isActive ? 'bg-cream/[0.08]' : 'hover:bg-cream/[0.03]'
                    }`}
                  >
                    <span
                      aria-hidden="true"
                      className={`mt-2 size-2 shrink-0 rounded-full ${message.isRead ? 'bg-transparent' : 'bg-terracotta'}`}
                    />
                    <span className="min-w-0 flex-1">
                      <span className="flex items-baseline justify-between gap-3">
                        <span className={`truncate text-sm ${message.isRead ? 'text-cream/80' : 'font-semibold text-cream'}`}>
                          {message.name}
                          {!message.isRead && <span className="sr-only"> (i palexuar)</span>}
                        </span>
                        <span className="shrink-0 text-xs text-cream/45 tabular-nums">{formatDate(message.createdAt)}</span>
                      </span>
                      <span className="mt-0.5 block truncate text-sm text-cream/85">{message.subject}</span>
                      <span className="mt-0.5 block truncate text-xs text-cream/50">{message.message}</span>
                    </span>
                  </button>
                </li>
              );
            })}
          </ul>

          <div className="rounded-[14px] border border-cream/10 bg-cream/[0.03] p-5 sm:p-6">
            {selected ? (
              <article aria-labelledby="kontakt-admin-tema">
                <h2 id="kontakt-admin-tema" className="font-display text-2xl font-medium">
                  {selected.subject}
                </h2>
                <dl className="mt-4 grid gap-x-6 gap-y-2 text-sm sm:grid-cols-[auto_1fr]">
                  <dt className="text-cream/50">Nga</dt>
                  <dd>
                    {selected.name} ·{' '}
                    <a href={`mailto:${selected.email}`} className="text-cream/80 underline underline-offset-4 hover:text-cream">
                      {selected.email}
                    </a>
                  </dd>
                  <dt className="text-cream/50">Shkruan si</dt>
                  <dd>{audienceLabels[selected.audience] ?? selected.audience}</dd>
                  <dt className="text-cream/50">Dërguar</dt>
                  <dd className="tabular-nums">{formatDate(selected.createdAt)}</dd>
                </dl>
                <p className="mt-5 border-t border-cream/10 pt-5 leading-relaxed whitespace-pre-line text-cream/90">
                  {selected.message}
                </p>
                <div className="mt-6 flex flex-wrap gap-2">
                  <a
                    href={`mailto:${selected.email}?subject=${encodeURIComponent(`Re: ${selected.subject}`)}`}
                    className="inline-flex min-h-10 items-center gap-2 rounded-[10px] bg-cream px-4 text-sm font-semibold text-charcoal hover:bg-cream/90"
                  >
                    <Reply aria-hidden="true" className="size-4" />
                    Përgjigju me email
                  </a>
                  <button
                    type="button"
                    onClick={() => deleteMessage(selected)}
                    className="inline-flex min-h-10 items-center gap-2 rounded-[10px] border border-cream/15 px-4 text-sm text-cream/80 hover:border-terracotta/50 hover:bg-terracotta/20 hover:text-cream"
                  >
                    <Trash2 aria-hidden="true" className="size-4" />
                    Fshi
                  </button>
                </div>
              </article>
            ) : (
              <div className="grid min-h-48 place-items-center text-center text-sm text-cream/55">
                <div>
                  <Mail aria-hidden="true" className="mx-auto size-6 text-cream/35" />
                  <p className="mt-3">Zgjidh një mesazh për ta lexuar.</p>
                </div>
              </div>
            )}
          </div>
        </div>
      )}
    </section>
  );
}
