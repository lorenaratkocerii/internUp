import { Check, Circle } from 'lucide-react';

export function StudentProfileCompletionCard({ data, isLoading, error }) {
  return <section className="rounded-2xl border border-cream/10 bg-charcoal/55 p-5 text-cream sm:p-6" aria-labelledby="profile-completion-title">
    <div className="flex flex-wrap items-start justify-between gap-3">
      <div><p className="text-xs font-semibold uppercase tracking-[.12em] text-cream/45">Profili im</p><h3 id="profile-completion-title" className="mt-1 font-display text-2xl">Plotësimi i profilit</h3></div>
      {data && <p className="font-display text-3xl font-medium tabular-nums">{data.completionPercentage}%</p>}
    </div>

    {isLoading && <p role="status" className="mt-5 text-sm text-cream/50">Duke llogaritur plotësimin…</p>}
    {error && <p role="alert" className="mt-4 text-sm text-terracotta">{error}</p>}
    {data && <>
      <div className="mt-4 h-2 overflow-hidden rounded-full bg-cream/10" role="progressbar" aria-label="Plotësimi i profilit" aria-valuemin={0} aria-valuemax={100} aria-valuenow={data.completionPercentage}>
        <div className="h-full rounded-full bg-olive transition-[width] duration-300" style={{ width: `${data.completionPercentage}%` }} />
      </div>
      <p className="mt-2 text-sm text-cream/55">{data.completionPercentage === 100 ? 'Të gjitha pjesët e profilit janë plotësuar.' : 'Plotëso të dhënat që mungojnë për ta bërë profilin më të plotë.'}</p>

      <ul className="mt-5 grid gap-x-6 gap-y-1 sm:grid-cols-2">
        {data.checklist.map((section) => {
          const complete = section.completedFields === section.totalFields;
          return <li key={section.id} className="flex min-h-10 items-center gap-2.5 border-b border-cream/[.06] py-2 text-sm">
            {complete
              ? <span className="grid size-5 shrink-0 place-items-center rounded-full bg-olive/15 text-olive"><Check aria-hidden="true" className="size-3.5" /></span>
              : <span className="grid size-5 shrink-0 place-items-center rounded-full border border-cream/20 text-cream/35"><Circle aria-hidden="true" className="size-2.5" /></span>}
            <span className={complete ? 'text-cream/80' : 'text-cream/55'}>{section.label}</span>
            <span className="ml-auto text-xs tabular-nums text-cream/35">{section.completedFields}/{section.totalFields}</span>
          </li>;
        })}
      </ul>

    </>}
  </section>;
}
