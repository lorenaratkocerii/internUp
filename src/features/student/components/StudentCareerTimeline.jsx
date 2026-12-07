import { Check, Circle, Clock3, X } from 'lucide-react';

function TimelineMark({ status }) {
  if (status === 'completed') return <span className="grid size-8 shrink-0 place-items-center rounded-full border border-olive/50 bg-olive/20 text-cream"><Check aria-hidden="true" className="size-4" /></span>;
  if (status === 'current') return <span className="grid size-8 shrink-0 place-items-center rounded-full border border-sky-300/60 bg-sky-300/15 text-sky-100 ring-4 ring-sky-300/5"><Clock3 aria-hidden="true" className="size-4" /></span>;
  if (status === 'rejected') return <span className="grid size-8 shrink-0 place-items-center rounded-full border border-terracotta/60 bg-terracotta/20 text-cream"><X aria-hidden="true" className="size-4" /></span>;
  return <span className="grid size-8 shrink-0 place-items-center rounded-full border border-cream/20 bg-charcoal text-cream/35"><Circle aria-hidden="true" className="size-3" /></span>;
}

export function StudentCareerTimeline({ id = 'career-timeline', data, internshipProgress, isLoading, error }) {
  return <section id={id} className="scroll-mt-24 rounded-2xl border border-cream/10 bg-gradient-to-br from-cream/[.055] to-cream/[.02] p-5 text-cream shadow-sm sm:p-7" aria-labelledby="career-timeline-title">
    <div className="flex flex-wrap items-start justify-between gap-4">
      <div>
        <p className="text-xs font-semibold uppercase tracking-[.16em] text-cream/45">Rrugëtimi yt profesional</p>
        <h2 id="career-timeline-title" className="mt-1 font-display text-2xl sm:text-3xl">Progresi drejt praktikës</h2>
      </div>
      {data && <span className="rounded-full border border-cream/10 bg-cream/[.04] px-3 py-1.5 text-sm font-semibold tabular-nums">{data.progressPercentage}%</span>}
    </div>

    {data && <div className="mt-5 h-2 overflow-hidden rounded-full bg-cream/10" role="progressbar" aria-label="Progresi drejt praktikës" aria-valuemin={0} aria-valuemax={100} aria-valuenow={data.progressPercentage}>
      <div className="h-full rounded-full bg-olive transition-[width] duration-500" style={{ width: `${data.progressPercentage}%` }} />
    </div>}

    {isLoading && <p role="status" className="mt-6 text-sm text-cream/55">Rrugëtimi po ngarkohet…</p>}
    {error && <p role="alert" className="mt-5 rounded-xl border border-terracotta/40 bg-terracotta/10 p-4 text-sm">{error}</p>}
    {data && <ol className="mt-7 space-y-1">
      {data.timeline.map((item, index) => {
        const active = item.status === 'current';
        const isLast = index === data.timeline.length - 1;
        return <li key={item.id} className={`relative flex min-h-11 items-center gap-3 rounded-xl px-3 py-1.5 transition-colors ${active ? 'bg-sky-300/[.08] ring-1 ring-sky-300/20' : 'hover:bg-cream/[.025]'}`}>
          {!isLast && <span aria-hidden="true" className="absolute top-1/2 bottom-0 left-[27px] w-px bg-cream/10" />}
          <TimelineMark status={item.status} />
          <span className={`min-w-0 flex-1 text-sm font-medium ${item.status === 'pending' ? 'text-cream/45' : 'text-cream/90'}`}>{item.title}</span>
          {active && <span className="rounded-full bg-sky-300/10 px-2 py-1 text-[10px] font-semibold uppercase tracking-wide text-sky-200">Aktual</span>}
          {item.status === 'rejected' && <span className="rounded-full bg-terracotta/10 px-2 py-1 text-[10px] font-semibold text-terracotta">Refuzuar</span>}
        </li>;
      })}
    </ol>}

    {internshipProgress && <div className="mt-5 flex flex-wrap items-center justify-between gap-x-4 gap-y-1 border-t border-cream/10 pt-4 text-sm">
      <p className="min-w-0 truncate"><span className="text-cream/50">Praktika aktuale</span><span className="mx-2 text-cream/25">·</span><span className="font-medium">{internshipProgress.internshipTitle}</span><span className="ml-2 text-cream/50">{internshipProgress.companyName}</span></p>
      <p className="shrink-0 text-cream/65">Java {internshipProgress.currentWeek}/{internshipProgress.durationWeeks}<span className="ml-2 font-semibold text-cream">{internshipProgress.percentage}%</span></p>
    </div>}
  </section>;
}
