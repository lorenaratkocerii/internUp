import { useEffect, useState } from 'react';
import { GraduationCap, MapPin } from 'lucide-react';

const statusColors = ['#a9b984', '#d9d2c5', '#d7836f'];

function BarChart({ title, items, Icon }) {
  const max = Math.max(1, ...items.map((item) => item.count));
  return <section className="rounded-2xl border border-cream/10 bg-cream/[.03] p-5 sm:p-6" aria-label={title}>
    <h2 className="flex items-center gap-2 font-display text-xl"><Icon aria-hidden="true" className="size-5 text-cream/55" />{title}</h2>
    {items.length ? <ul className="mt-6 space-y-4">
      {items.map((item, index) => <li key={item.name}>
        <div className="mb-1.5 flex items-center justify-between gap-3 text-sm"><span className="truncate text-cream/80">{item.name}</span><span className="shrink-0 font-semibold tabular-nums">{item.count.toLocaleString()}</span></div>
        <div className="h-2.5 overflow-hidden rounded-full bg-cream/10" role="img" aria-label={`${item.name}: ${item.count} studentë`}><div className={`h-full rounded-full ${index === 0 ? 'bg-terracotta' : 'bg-cream/65'}`} style={{ width: `${(item.count / max) * 100}%` }} /></div>
      </li>)}
    </ul> : <p className="mt-6 text-sm text-cream/45">Nuk ka të dhëna për t’u shfaqur.</p>}
  </section>;
}

function VerificationChart({ data }) {
  const values = [data.verifiedStudents, data.pendingStudents, data.rejectedStudents];
  const total = values.reduce((sum, count) => sum + count, 0);
  let cursor = 0;
  const gradient = total ? values.map((value, index) => {
    const start = cursor;
    cursor += (value / total) * 100;
    return `${statusColors[index]} ${start}% ${cursor}%`;
  }).join(', ') : '#ffffff18 0% 100%';
  const rows = [['Të verifikuar', values[0]], ['Në pritje', values[1]], ['Të refuzuar', values[2]]];
  return <section className="rounded-2xl border border-cream/10 bg-cream/[.03] p-5 sm:p-6">
    <h2 className="font-display text-xl">Statusi i verifikimit</h2>
    <div className="mt-6 flex flex-col items-center gap-6 sm:flex-row sm:justify-center">
      <div className="grid size-40 shrink-0 place-items-center rounded-full" style={{ background: `conic-gradient(${gradient})` }} role="img" aria-label={`Statusi i verifikimit për ${total} studentë`}>
        <div className="grid size-24 place-items-center rounded-full bg-[#282932] text-center"><span><strong className="block font-display text-2xl tabular-nums">{total.toLocaleString()}</strong><span className="text-xs text-cream/50">studentë</span></span></div>
      </div>
      <ul className="w-full space-y-3 sm:max-w-48">{rows.map(([label, count], index) => <li key={label} className="flex items-center justify-between gap-3 text-sm"><span className="flex items-center gap-2 text-cream/70"><span className="size-2.5 rounded-full" style={{ backgroundColor: statusColors[index] }} />{label}</span><span className="font-semibold tabular-nums">{count.toLocaleString()}</span></li>)}</ul>
    </div>
  </section>;
}

export function StudentAnalyticsView({ repository }) {
  const [analytics, setAnalytics] = useState(null);
  const [error, setError] = useState('');
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    let current = true;
    repository.getAnalytics().then((result) => { if (current) setAnalytics(result); })
      .catch((requestError) => { if (current) setError(requestError.message || 'Statistikat nuk mund të ngarkoheshin.'); })
      .finally(() => { if (current) setLoading(false); });
    return () => { current = false; };
  }, [repository]);

  return <section className="text-cream" aria-labelledby="student-analytics-title">
    <p className="text-xs font-semibold uppercase tracking-[.14em] text-cream/45">Studentët · Analitika</p>
    <h1 id="student-analytics-title" className="mt-1 font-display text-3xl font-medium tracking-tight sm:text-4xl">Analitika e studentëve</h1>
    {error && <p role="alert" className="mt-6 rounded-xl border border-terracotta/40 bg-terracotta/10 p-4 text-sm">{error}</p>}
    {loading ? <p role="status" className="mt-8 text-sm text-cream/55">Duke ngarkuar statistikat…</p> : analytics && <div className="mt-7 grid gap-6 xl:grid-cols-2">
      <BarChart title="Studentët sipas universitetit" items={analytics.studentsByUniversity} Icon={GraduationCap} />
      <VerificationChart data={analytics} />
      <div className="xl:col-span-2"><BarChart title="Studentët sipas qytetit" items={analytics.studentsByCity} Icon={MapPin} /></div>
    </div>}
  </section>;
}
