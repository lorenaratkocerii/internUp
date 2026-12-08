import { ImageOff, Pencil, Trash2, X } from 'lucide-react';
import { useEffect, useState } from 'react';

const formatValue = (value) => {
  if (value === null || value === undefined || value === '') return '—';
  if (typeof value === 'boolean') return value ? 'Po' : 'Jo';
  return String(value);
};

function ImagePreview({ src, kind, alt }) {
  const [broken, setBroken] = useState(false);

  if (!src) return <span className="text-sm text-cream/90">—</span>;

  return (
    <div>
      <div className={`flex h-28 items-center justify-center overflow-hidden rounded-[10px] border border-cream/10 ${kind === 'logo' ? 'bg-cream p-3' : 'bg-cream/[0.04]'}`}>
        {broken ? (
          <span className="flex flex-col items-center gap-1.5 text-xs text-cream/50">
            <ImageOff aria-hidden="true" className="size-5" />
            Imazhi nuk u gjet
          </span>
        ) : (
          <img
            src={src}
            alt={alt}
            onError={() => setBroken(true)}
            className={`h-full w-full ${kind === 'logo' ? 'object-contain' : 'object-cover'}`}
          />
        )}
      </div>
      <p className="mt-1.5 text-xs [overflow-wrap:anywhere] text-cream/45" title={src}>{src}</p>
    </div>
  );
}

export function AdminRowDetails({ table, row, onClose, onEdit, onDelete }) {
  useEffect(() => {
    const handleKey = (event) => {
      if (event.key === 'Escape') onClose();
    };
    window.addEventListener('keydown', handleKey);
    return () => window.removeEventListener('keydown', handleKey);
  }, [onClose]);

  return (
    <div className="fixed inset-0 z-50 flex items-end justify-center sm:items-center sm:p-4">
      <button type="button" className="fixed inset-0 bg-charcoal/75 backdrop-blur-sm" onClick={onClose} aria-label="Mbyll detajet" />
      <div
        role="dialog"
        aria-modal="true"
        aria-labelledby="admin-detajet-titulli"
        className="relative flex max-h-[90svh] w-full max-w-2xl flex-col rounded-t-[16px] border border-cream/15 bg-charcoal shadow-2xl sm:rounded-[16px]"
      >
        <div className="flex items-start justify-between gap-3 border-b border-cream/10 p-5 sm:p-6">
          <div className="min-w-0">
            <p className="text-xs font-semibold tracking-[0.14em] text-cream/45 uppercase">{table.label}</p>
            <h2 id="admin-detajet-titulli" className="mt-1 font-display text-2xl break-words">
              {formatValue(row[table.details.titleKey ?? 'id'])}
            </h2>
          </div>
          <button type="button" onClick={onClose} className="grid size-9 shrink-0 place-items-center rounded-[10px] text-cream/70 hover:bg-cream/[0.07]" aria-label="Mbyll">
            <X aria-hidden="true" className="size-5" />
          </button>
        </div>

        <dl className="grid grid-cols-1 gap-x-6 gap-y-4 overflow-x-hidden overflow-y-auto p-5 sm:grid-cols-2 sm:p-6">
          {table.details.fields.map((field) => (
            <div key={field.key} className={`min-w-0 ${field.wide ? 'sm:col-span-2' : ''}`}>
              <dt className="text-xs font-semibold tracking-wide text-cream/50 uppercase">{field.label}</dt>
              {field.image ? (
                <dd className="mt-1.5">
                  <ImagePreview src={row[field.key]} kind={field.image} alt={`${field.label} – ${row[table.details.titleKey ?? 'id'] ?? ''}`} />
                </dd>
              ) : (
                <dd className="mt-1 text-sm [overflow-wrap:anywhere] whitespace-pre-line text-cream/90">
                  {formatValue(field.format ? field.format(row[field.key]) : row[field.key])}
                </dd>
              )}
            </div>
          ))}
        </dl>

        <div className="flex items-center gap-2 border-t border-cream/10 p-4 sm:px-6">
          {!table.editOnly && onDelete && (
            <button
              type="button"
              onClick={onDelete}
              className="inline-flex min-h-10 items-center gap-2 rounded-[10px] px-3 text-sm text-terracotta hover:bg-terracotta/15"
            >
              <Trash2 aria-hidden="true" className="size-4" />
              Fshi
            </button>
          )}
          <button type="button" onClick={onClose} className="ml-auto min-h-10 rounded-[10px] px-4 text-sm text-cream/75 hover:bg-cream/[0.07]">
            Mbyll
          </button>
          {!table.deleteOnly && (
            <button
              type="button"
              onClick={onEdit}
              className="inline-flex min-h-10 items-center gap-2 rounded-[10px] bg-cream px-4 text-sm font-semibold text-charcoal hover:bg-cream/90"
            >
              <Pencil aria-hidden="true" className="size-4" />
              Ndrysho
            </button>
          )}
        </div>
      </div>
    </div>
  );
}
