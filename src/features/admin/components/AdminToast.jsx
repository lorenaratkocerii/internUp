import { Check, CircleAlert, X } from 'lucide-react';
import { useEffect, useRef, useState } from 'react';

const noticeIds = new WeakMap();
let lastNoticeId = 0;

const keyOf = (notice) => {
  if (!noticeIds.has(notice)) {
    lastNoticeId += 1;
    noticeIds.set(notice, lastNoticeId);
  }
  return noticeIds.get(notice);
};

function ToastCard({ notice, duration, onClose }) {
  const [shown, setShown] = useState(false);
  const isError = notice.type === 'error';
  const Icon = isError ? CircleAlert : Check;

  useEffect(() => {
    const frame = window.requestAnimationFrame(() => setShown(true));
    const timer = window.setTimeout(onClose, duration);
    return () => {
      window.cancelAnimationFrame(frame);
      window.clearTimeout(timer);
    };
  }, [duration, onClose]);

  return (
    <div
      role={isError ? 'alert' : 'status'}
      aria-live={isError ? 'assertive' : 'polite'}
      className={`pointer-events-auto relative w-full max-w-sm overflow-hidden rounded-2xl border bg-charcoal/95 shadow-[0_18px_50px_-12px_rgba(0,0,0,0.7)] backdrop-blur-md transition-all duration-300 ease-out ${
        shown ? 'translate-y-0 opacity-100' : '-translate-y-3 opacity-0'
      } ${isError ? 'border-terracotta/45' : 'border-cream/15'}`}
    >
      <div className="flex items-start gap-3 p-3.5 pr-3">
        <span
          className={`grid size-8 shrink-0 place-items-center rounded-full ${
            isError ? 'bg-terracotta/20 text-terracotta' : 'bg-olive/25 text-cream'
          }`}
        >
          <Icon aria-hidden="true" className="size-4" strokeWidth={2.5} />
        </span>
        <div className="min-w-0 flex-1 pt-0.5">
          <p className="text-sm font-semibold text-cream">{isError ? 'Gabim' : 'Sukses'}</p>
          <p className="mt-0.5 text-sm leading-snug [overflow-wrap:anywhere] text-cream/70">{notice.text}</p>
        </div>
        <button
          type="button"
          onClick={onClose}
          className="grid size-7 shrink-0 place-items-center rounded-lg text-cream/45 transition-colors hover:bg-cream/10 hover:text-cream"
          aria-label="Mbyll njoftimin"
        >
          <X aria-hidden="true" className="size-4" />
        </button>
      </div>
      <div className="h-0.5 w-full bg-cream/[0.06]">
        <div
          className={`h-full ${isError ? 'bg-terracotta/80' : 'bg-cream/40'}`}
          style={{ width: shown ? '0%' : '100%', transition: `width ${duration}ms linear` }}
        />
      </div>
    </div>
  );
}

export function AdminToast({ notice, onClose, duration = 5000 }) {
  const closeRef = useRef(onClose);
  closeRef.current = onClose;
  const close = useRef(() => closeRef.current()).current;

  if (!notice) return null;

  return (
    <div className="pointer-events-none fixed inset-x-0 top-4 z-[60] flex justify-center px-4">
      <ToastCard key={keyOf(notice)} notice={notice} duration={duration} onClose={close} />
    </div>
  );
}
