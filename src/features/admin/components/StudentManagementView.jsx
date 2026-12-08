import { useEffect, useMemo, useState } from 'react';
import { Activity, ArrowDown, ArrowUp, Ban, Check, ChevronLeft, ChevronRight, Download, Eye, Search, ShieldCheck, Trash2, Users, X } from 'lucide-react';
import { AdminToast } from './AdminToast';

const PAGE_SIZE = 8;
const statusLabel = { verified: 'Verified', pending: 'Pending', rejected: 'Rejected' };
const statusStyle = { verified: 'border-olive/40 bg-olive/15 text-cream', pending: 'border-cream/25 bg-cream/10 text-cream/80', rejected: 'border-terracotta/50 bg-terracotta/15 text-cream' };
const dateLabel = (value) => value ? new Intl.DateTimeFormat('sq-AL', { day: 'numeric', month: 'short', year: 'numeric' }).format(new Date(value)) : '—';

function Metric({ label, value, icon: Icon, tone = 'cream' }) {
  return <article className="rounded-2xl border border-cream/10 bg-cream/[0.04] p-4 sm:p-5"><div className="flex items-center justify-between"><span className="text-sm text-cream/60">{label}</span><span className={`grid size-9 place-items-center rounded-xl ${tone === 'olive' ? 'bg-olive/25 text-cream' : tone === 'terra' ? 'bg-terracotta/25 text-cream' : 'bg-cream/10 text-cream/80'}`}><Icon className="size-4" aria-hidden="true" /></span></div><p className="mt-4 font-display text-3xl tabular-nums">{value}</p></article>;
}

function Verification({ status }) {
  const value = statusLabel[String(status ?? 'pending').toLowerCase()] ?? 'Pending';
  return <span className={`inline-flex items-center gap-1.5 rounded-full border px-2.5 py-1 text-xs font-medium ${statusStyle[value.toLowerCase()]}`}><span className="size-1.5 rounded-full bg-current" />{value}</span>;
}

function StudentProfileDialog({ student, onClose }) {
  if (!student) return null;
  const fields = [['Email', student.email], ['Telefon', student.phone], ['Qyteti', student.city], ['Shteti', student.country], ['Universiteti', student.university], ['Fakulteti', student.faculty], ['Drejtimi', student.major]];
  return <div className="fixed inset-0 z-[70] grid place-items-center bg-charcoal/80 p-3 backdrop-blur-sm sm:p-6" onMouseDown={(event) => { if (event.target === event.currentTarget) onClose(); }}>
    <section role="dialog" aria-modal="true" aria-labelledby="student-dialog-title" className="max-h-[92svh] w-full max-w-3xl overflow-y-auto rounded-2xl border border-cream/15 bg-[#292a34] shadow-2xl">
      <header className="sticky top-0 z-10 flex items-center justify-between border-b border-cream/10 bg-[#292a34]/95 px-5 py-4 backdrop-blur sm:px-7"><div><p className="text-xs uppercase tracking-[.16em] text-cream/45">Profili i studentit</p><h2 id="student-dialog-title" className="mt-1 font-display text-2xl">{student.name || 'Student'}</h2></div><button type="button" onClick={onClose} aria-label="Mbyll profilin" className="grid size-9 place-items-center rounded-lg text-cream/65 hover:bg-cream/10 hover:text-cream"><X className="size-5" /></button></header>
      <div className="p-5 sm:p-7"><div className="flex flex-wrap items-center gap-4 rounded-xl border border-cream/10 bg-cream/[.03] p-4"><Avatar student={student} large /><div className="min-w-0"><p className="font-semibold">{student.name || 'Student pa emër'}</p><p className="mt-1 break-all text-sm text-cream/55">{student.email}</p><div className="mt-2 flex flex-wrap gap-2"><Verification status={student.verificationStatus} /><span className={`rounded-full border px-2.5 py-1 text-xs ${student.isActive ? 'border-olive/40 text-cream/80' : 'border-terracotta/50 text-cream/80'}`}>{student.isActive ? 'Llogaria aktive' : 'Llogaria pezulluar'}</span></div></div></div>
        <dl className="mt-6 grid gap-x-8 gap-y-5 sm:grid-cols-2">{fields.map(([label, value]) => <div key={label}><dt className="text-xs font-medium uppercase tracking-wider text-cream/40">{label}</dt><dd className="mt-1.5 break-words text-sm">{value || '—'}</dd></div>)}<div><dt className="text-xs font-medium uppercase tracking-wider text-cream/40">Regjistruar</dt><dd className="mt-1.5 text-sm">{dateLabel(student.createdAt)}</dd></div></dl>
        <section className="mt-7 border-t border-cream/10 pt-5"><h3 className="font-semibold">Aftësitë</h3><div className="mt-3 flex flex-wrap gap-2">{student.skills?.length ? student.skills.map((skill) => <span key={skill} className="rounded-lg border border-cream/10 bg-cream/[.04] px-3 py-1.5 text-sm text-cream/75">{skill}</span>) : <p className="text-sm text-cream/45">Nuk janë shtuar aftësi.</p>}</div></section>
        <section className="mt-7 border-t border-cream/10 pt-5"><h3 className="font-semibold">CV</h3>{student.cv ? <a href={student.cv} download className="mt-3 inline-flex min-h-10 items-center gap-2 rounded-lg border border-cream/15 px-3 text-sm hover:bg-cream/10"><Download className="size-4" />Shkarko CV</a> : <p className="mt-2 text-sm text-cream/45">Nuk ka CV të bashkëngjitur.</p>}</section>
        <section className="mt-7 border-t border-cream/10 pt-5"><h3 className="font-semibold">Aplikimet për praktika <span className="ml-1 text-sm font-normal text-cream/45">({student.applications?.length ?? 0})</span></h3>{student.applications?.length ? <ul className="mt-3 divide-y divide-cream/10">{student.applications.map((app) => <li key={app.id} className="flex flex-wrap items-center justify-between gap-2 py-3 text-sm"><span>{app.positionTitle}</span><span className="text-cream/50">{app.status} · {dateLabel(app.submittedAt)}</span></li>)}</ul> : <p className="mt-2 text-sm text-cream/45">Nuk ka aplikime.</p>}</section>
      </div>
    </section>
  </div>;
}

function Avatar({ student, large = false }) {
  const initials = (student.name || student.email || 'S').split(/[\s@]+/).slice(0, 2).map((part) => part[0]).join('').toUpperCase();
  return student.photo ? <img src={student.photo} alt="" loading="lazy" className={`${large ? 'size-16' : 'size-10'} shrink-0 rounded-full border border-cream/15 object-cover`} /> : <span className={`${large ? 'size-16 text-xl' : 'size-10 text-xs'} grid shrink-0 place-items-center rounded-full border border-cream/15 bg-terracotta/25 font-semibold text-cream`}>{initials}</span>;
}

export function StudentManagementView({ repository }) {
  const [students, setStudents] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');
  const [query, setQuery] = useState('');
  const [university, setUniversity] = useState('');
  const [status, setStatus] = useState('');
  const [city, setCity] = useState('');
  const [page, setPage] = useState(1);
  const [sort, setSort] = useState({ key: 'createdAt', direction: 'desc' });
  const [viewing, setViewing] = useState(null);
  const [busy, setBusy] = useState('');
  const [notice, setNotice] = useState('');

  const refresh = async () => { setLoading(true); setError(''); try { setStudents(await repository.findAll()); } catch (loadError) { setError(loadError.message); } finally { setLoading(false); } };
  useEffect(() => { refresh(); }, [repository]);

  const universities = useMemo(() => [...new Set(students.map((student) => student.university).filter(Boolean))].sort(), [students]);
  const cities = useMemo(() => [...new Set(students.map((student) => student.city).filter(Boolean))].sort(), [students]);
  const metrics = useMemo(() => ({ total: students.length, verified: students.filter((item) => item.verificationStatus === 'verified').length, pending: students.filter((item) => item.verificationStatus === 'pending').length, rejected: students.filter((item) => item.verificationStatus === 'rejected').length }), [students]);
  const filtered = useMemo(() => students.filter((student) => {
    const q = query.trim().toLowerCase();
    return (!q || student.name?.toLowerCase().includes(q) || student.email?.toLowerCase().includes(q)) && (!university || student.university === university) && (!status || student.verificationStatus === status) && (!city || student.city === city);
  }).sort((a, b) => { const left = a[sort.key] ?? ''; const right = b[sort.key] ?? ''; const order = typeof left === 'string' ? String(left).localeCompare(String(right)) : new Date(left) - new Date(right); return sort.direction === 'asc' ? order : -order; }), [students, query, university, status, city, sort]);
  const pageCount = Math.max(1, Math.ceil(filtered.length / PAGE_SIZE));
  const pageItems = filtered.slice((page - 1) * PAGE_SIZE, page * PAGE_SIZE);
  const changeFilter = (setter) => (value) => { setter(value); setPage(1); };
  const toggleSort = (key) => setSort((current) => current.key === key ? { key, direction: current.direction === 'asc' ? 'desc' : 'asc' } : { key, direction: 'asc' });

  const setAccountStatus = async (student, isActive) => {
    if (!isActive && !window.confirm(`A dëshiron ta pezullosh llogarinë e ${student.name || student.email}? Studenti nuk do të mund të kyçet.`)) return;
    setBusy(student.id); setNotice('');
    try { const updated = await repository.setActive(student.id, isActive); setStudents((current) => current.map((item) => item.id === student.id ? { ...item, ...updated, applications: updated.applications?.length ? updated.applications : item.applications } : item)); if (viewing?.id === student.id) setViewing((current) => ({ ...current, ...updated, applications: updated.applications?.length ? updated.applications : current.applications })); setNotice({ type: 'success', text: `Llogaria u ${isActive ? 'aktivizua' : 'pezullua'}.` }); }
    catch (actionError) { setNotice({ type: 'error', text: actionError.message }); }
    finally { setBusy(''); }
  };
  const deleteStudent = async (student) => {
    if (!window.confirm(`Fshirja e llogarisë së ${student.name || student.email} është e përhershme dhe heq profilin dhe aplikimet e tij. Të vazhdohet?`)) return;
    setBusy(student.id); setNotice('');
    try { await repository.delete(student.id); setStudents((current) => current.filter((item) => item.id !== student.id)); if (viewing?.id === student.id) setViewing(null); setNotice({ type: 'success', text: 'Llogaria dhe profili i studentit u fshinë.' }); }
    catch (actionError) { setNotice({ type: 'error', text: actionError.message }); }
    finally { setBusy(''); }
  };

  return <section aria-labelledby="students-title" className="text-cream"><div className="flex flex-wrap items-end justify-between gap-4"><div><p className="text-xs font-semibold uppercase tracking-[.14em] text-cream/45">Administrimi · Përdoruesit</p><h1 id="students-title" className="mt-1 font-display text-3xl font-medium tracking-tight sm:text-4xl">Studentët</h1><p className="mt-2 max-w-2xl text-sm text-cream/55">Monitoro studentët dhe menaxho qasjen në llogari. Verifikimin akademik e kryen universiteti.</p></div></div>
    <div className="mt-7 grid grid-cols-2 gap-3 xl:grid-cols-4"><Metric label="Total Students" value={metrics.total} icon={Users} /><Metric label="Verified Students" value={metrics.verified} icon={ShieldCheck} tone="olive" /><Metric label="Pending Verification" value={metrics.pending} icon={Activity} /><Metric label="Rejected Students" value={metrics.rejected} icon={Ban} tone="terra" /></div>
    <div className="mt-7 rounded-2xl border border-cream/10 bg-cream/[.025] p-3 sm:p-4"><div className="grid gap-3 sm:grid-cols-2 xl:grid-cols-[minmax(220px,1.4fr)_repeat(3,minmax(150px,1fr))]"><label className="relative block"><span className="sr-only">Kërko sipas emrit ose email-it</span><Search className="pointer-events-none absolute top-1/2 left-3 size-4 -translate-y-1/2 text-cream/40" /><input value={query} onChange={(event) => changeFilter(setQuery)(event.target.value)} placeholder="Kërko emër ose email…" className="min-h-11 w-full rounded-xl border border-cream/10 bg-charcoal pl-10 pr-3 text-sm outline-none placeholder:text-cream/35 focus:border-cream/30" /></label>
      <select aria-label="Filtro sipas universitetit" value={university} onChange={(event) => changeFilter(setUniversity)(event.target.value)} className="min-h-11 rounded-xl border border-cream/10 bg-charcoal px-3 text-sm text-cream/75"><option value="">Të gjitha universitetet</option>{universities.map((item) => <option key={item}>{item}</option>)}</select>
      <select aria-label="Filtro sipas statusit të verifikimit" value={status} onChange={(event) => changeFilter(setStatus)(event.target.value)} className="min-h-11 rounded-xl border border-cream/10 bg-charcoal px-3 text-sm text-cream/75"><option value="">Të gjitha statuset</option><option value="verified">Verified</option><option value="pending">Pending</option><option value="rejected">Rejected</option></select>
      <select aria-label="Filtro sipas qytetit" value={city} onChange={(event) => changeFilter(setCity)(event.target.value)} className="min-h-11 rounded-xl border border-cream/10 bg-charcoal px-3 text-sm text-cream/75"><option value="">Të gjitha qytetet</option>{cities.map((item) => <option key={item}>{item}</option>)}</select></div>
    <AdminToast notice={notice} onClose={() => setNotice('')} />{error && <p role="alert" className="mt-3 rounded-lg border border-terracotta/40 bg-terracotta/10 p-3 text-sm">{error}</p>}
    <div className="mt-4 overflow-hidden rounded-xl border border-cream/10"><div className="flex items-center justify-between border-b border-cream/10 bg-cream/[.03] px-4 py-3"><p className="text-sm text-cream/65">{loading ? 'Duke ngarkuar…' : `${filtered.length} studentë`}</p><p className="hidden text-xs text-cream/40 sm:block">Zgjidh kolonën e emrit ose datës për renditje</p></div>
      <div className="overflow-x-auto"><table className="w-full min-w-[1000px] border-collapse text-left text-sm"><thead className="bg-charcoal/60 text-xs uppercase tracking-wider text-cream/40"><tr><th className="px-4 py-3 font-medium">Studenti</th><th className="px-4 py-3 font-medium">Email</th><th className="px-4 py-3 font-medium">Universiteti</th><th className="px-4 py-3 font-medium">Fakulteti</th><th className="px-4 py-3 font-medium">Drejtimi</th><th className="px-4 py-3 font-medium">Verifikimi</th><th className="px-4 py-3 font-medium"><button type="button" onClick={() => toggleSort('createdAt')} className="inline-flex items-center gap-1 hover:text-cream">Regjistruar{sort.key === 'createdAt' && (sort.direction === 'asc' ? <ArrowUp className="size-3" /> : <ArrowDown className="size-3" />)}</button></th><th className="px-4 py-3 text-right font-medium">Veprimet</th></tr></thead>
      <tbody className="divide-y divide-cream/[.07]">{!loading && pageItems.map((student) => <tr key={student.id} className="transition-colors hover:bg-cream/[.025]"><td className="px-4 py-3"><button type="button" onClick={() => toggleSort('name')} className="group flex items-center gap-3 text-left"><Avatar student={student} /><span className="max-w-40 truncate font-medium group-hover:underline">{student.name || 'Student pa emër'}</span></button></td><td className="max-w-56 truncate px-4 py-3 text-cream/60">{student.email}</td><td className="max-w-40 truncate px-4 py-3 text-cream/70">{student.university || '—'}</td><td className="max-w-40 truncate px-4 py-3 text-cream/60">{student.faculty || '—'}</td><td className="max-w-40 truncate px-4 py-3 text-cream/60">{student.major || '—'}</td><td className="px-4 py-3"><Verification status={student.verificationStatus} /></td><td className="px-4 py-3 text-cream/55">{dateLabel(student.createdAt)}</td><td className="px-4 py-3"><div className="flex justify-end gap-1"><button type="button" title="Shiko profilin" aria-label={`Shiko profilin e ${student.name || student.email}`} onClick={() => setViewing(student)} className="grid size-9 place-items-center rounded-lg text-cream/55 hover:bg-cream/10 hover:text-cream"><Eye className="size-4" /></button><button type="button" title={student.isActive ? 'Pezullo llogarinë' : 'Aktivizo llogarinë'} disabled={busy === student.id} onClick={() => setAccountStatus(student, !student.isActive)} className="grid size-9 place-items-center rounded-lg text-cream/55 hover:bg-cream/10 hover:text-cream disabled:opacity-40">{student.isActive ? <Ban className="size-4" /> : <Check className="size-4" />}</button><button type="button" title="Fshi llogarinë" disabled={busy === student.id} onClick={() => deleteStudent(student)} className="grid size-9 place-items-center rounded-lg text-terracotta/80 hover:bg-terracotta/15 hover:text-cream disabled:opacity-40"><Trash2 className="size-4" /></button></div></td></tr>)}
      {!loading && filtered.length === 0 && <tr><td colSpan="8" className="px-5 py-16 text-center"><span className="mx-auto grid size-12 place-items-center rounded-2xl bg-cream/[.06]"><Users className="size-5 text-cream/50" /></span><p className="mt-4 font-medium">{students.length ? 'Nuk u gjetën studentë' : 'Ende nuk ka studentë'}</p><p className="mt-1 text-sm text-cream/45">{students.length ? 'Ndrysho kërkimin ose filtrat dhe provo përsëri.' : 'Studentët e regjistruar do të shfaqen këtu.'}</p></td></tr>}</tbody></table></div>
      <footer className="flex flex-wrap items-center justify-between gap-3 border-t border-cream/10 px-4 py-3"><span className="text-xs text-cream/45">{filtered.length ? `${(page - 1) * PAGE_SIZE + 1}–${Math.min(page * PAGE_SIZE, filtered.length)} nga ${filtered.length}` : '0 rezultate'}</span><div className="flex items-center gap-2"><button type="button" aria-label="Faqja e mëparshme" disabled={page <= 1} onClick={() => setPage((current) => current - 1)} className="grid size-9 place-items-center rounded-lg border border-cream/10 text-cream/65 hover:bg-cream/10 disabled:opacity-30"><ChevronLeft className="size-4" /></button><span className="min-w-16 text-center text-xs text-cream/55">{page} / {pageCount}</span><button type="button" aria-label="Faqja tjetër" disabled={page >= pageCount} onClick={() => setPage((current) => current + 1)} className="grid size-9 place-items-center rounded-lg border border-cream/10 text-cream/65 hover:bg-cream/10 disabled:opacity-30"><ChevronRight className="size-4" /></button></div></footer>
    </div></div><StudentProfileDialog student={viewing} onClose={() => setViewing(null)} /></section>;
}
