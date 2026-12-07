import { useEffect, useState } from 'react';
import {
  ArrowRight,
  ArrowUpRight,
  BadgeCheck,
  BriefcaseBusiness,
  Clock3,
  FileText,
  ListChecks,
  MapPin,
  Sparkles,
  UsersRound,
} from 'lucide-react';
import { Link } from 'react-router';
import { CANDIDATE_STATUS_LABELS } from '../../../domain/internship/candidateApplication';
import { useCurrentActor } from '../../auth/useCurrentActor';
import { getCurrentUser, setStudentApproval } from '../../login/authSession';
import { getJson, sendJson } from '../../../adapters/outbound/http/httpClient';
import { syncLegacyStudentApplications } from '../../../adapters/outbound/http/HttpStudentApplicationRepository';
import { useDocumentTitle } from '../../companies/hooks/useDocumentTitle';
import { ApplicationModal } from '../components/ApplicationModal';
import { StudentWorkspace } from '../components/StudentWorkspace';
import { StudentCareerTimeline } from '../components/StudentCareerTimeline';
import { UniversityVerificationCard } from '../components/UniversityVerificationCard';
import { readStudentProfile } from '../studentData';

const EMPTY_APPLICATIONS = [];
const WORK_MODE_LABELS = { Hybrid: 'Hibrid', Remote: 'Në distancë', 'On-site': 'Në zyrë' };

function StudentStatus({ label, ready, verified }) {
  const style = ready
    ? 'border-olive/40 bg-olive/15 text-cream'
    : verified
      ? 'border-olive/30 bg-olive/10 text-cream/85'
      : 'border-terracotta/35 bg-terracotta/10 text-cream/85';
  return <span className={`inline-flex items-center gap-2 rounded-full border px-3 py-1.5 text-xs font-semibold ${style}`}>
    <span className={`size-1.5 rounded-full ${ready ? 'bg-olive' : verified ? 'bg-cream/60' : 'bg-terracotta'}`} />{label}
  </span>;
}

function StatCard({ label, value, Icon, accent, edge }) {
  return <article className={`group rounded-2xl border border-cream/10 border-t-2 ${edge} bg-cream/[.035] p-4 shadow-sm transition-all hover:-translate-y-0.5 hover:border-cream/20 hover:bg-cream/[.055] hover:shadow-lg sm:p-5`}>
    <div className="flex items-center justify-between gap-3"><p className="text-sm text-cream/55">{label}</p><span className={`grid size-9 place-items-center rounded-xl ${accent}`}><Icon aria-hidden="true" className="size-4" /></span></div>
    <p className="mt-4 font-display text-3xl font-medium tabular-nums text-cream">{value}</p>
  </article>;
}

function NextStepCard({ step }) {
  const action = step.href.startsWith('#')
    ? <a href={step.href} className="mt-5 inline-flex min-h-10 items-center gap-2 rounded-lg bg-terracotta px-4 py-2 text-sm font-semibold text-cream transition-colors hover:bg-terracotta/85">{step.action}<ArrowRight aria-hidden="true" className="size-4" /></a>
    : <Link to={step.href} className="mt-5 inline-flex min-h-10 items-center gap-2 rounded-lg bg-terracotta px-4 py-2 text-sm font-semibold text-cream transition-colors hover:bg-terracotta/85">{step.action}<ArrowRight aria-hidden="true" className="size-4" /></Link>;
  return <aside className="flex flex-col rounded-2xl border border-terracotta/20 bg-gradient-to-br from-terracotta/[.12] via-[#292b35] to-charcoal p-5 text-cream shadow-sm sm:p-6" aria-labelledby="next-step-title">
    <span className="grid size-10 place-items-center rounded-xl border border-terracotta/20 bg-terracotta/15 text-cream"><Sparkles aria-hidden="true" className="size-5" /></span>
    <p className="mt-5 text-xs font-semibold uppercase tracking-[.14em] text-cream/45">Hapi yt i radhës</p>
    <h2 id="next-step-title" className="mt-1 font-display text-2xl">{step.title}</h2>
    <p className="mt-2 text-sm leading-6 text-cream/60">{step.description}</p>
    <div className="mt-auto">{action}</div>
  </aside>;
}

function Status({ status }) {
  const styles = {
    Pending: 'border-amber-200/20 bg-amber-200/10 text-amber-100',
    'Under Review': 'border-sky-200/20 bg-sky-200/10 text-sky-100',
    Shortlisted: 'border-terracotta/30 bg-terracotta/10 text-cream',
    Accepted: 'border-olive/35 bg-olive/15 text-cream',
    Rejected: 'border-rose-200/20 bg-rose-200/10 text-rose-100',
  };
  return <span className={`inline-flex shrink-0 rounded-full border px-2.5 py-1 text-xs font-semibold ${styles[status] ?? styles.Pending}`}>{CANDIDATE_STATUS_LABELS[status] ?? status}</span>;
}

export function StudentDashboardPage({ verificationUseCases }) {
  useDocumentTitle('Paneli i studentit');
  const user = getCurrentUser();
  const actor = useCurrentActor();
  const [profile] = useState(() => readStudentProfile(user));
  const [dashboard, setDashboard] = useState(null);
  const [careerProgress, setCareerProgress] = useState(null);
  const [careerProgressError, setCareerProgressError] = useState('');
  const [dashboardError, setDashboardError] = useState('');
  const [isLoading, setIsLoading] = useState(true);
  const [selectedInternship, setSelectedInternship] = useState(null);

  const reloadDashboard = async () => {
    setIsLoading(true);
    try {
      await syncLegacyStudentApplications(user?.email);
      const [dashboardResult, progressResult] = await Promise.allSettled([
        getJson('/api/student/dashboard'),
        getJson('/api/student/progress'),
      ]);
      if (dashboardResult.status === 'fulfilled') {
        setDashboard(dashboardResult.value);
        setDashboardError('');
      } else {
        setDashboardError(dashboardResult.reason.message || 'Paneli nuk u ngarkua.');
      }
      if (progressResult.status === 'fulfilled') {
        setCareerProgress(progressResult.value);
        setCareerProgressError('');
      } else {
        setCareerProgressError(progressResult.reason.message || 'Rrugëtimi nuk u ngarkua.');
      }
    } catch (error) {
      setDashboardError(error.message || 'Paneli nuk u ngarkua.');
    } finally {
      setIsLoading(false);
    }
  };

  useEffect(() => { void reloadDashboard(); }, [user?.email]);
  useEffect(() => {
    if (actor?.role !== 'student' || !verificationUseCases) return undefined;
    let cancelled = false;
    verificationUseCases.getMyVerification(actor)
      .then((verification) => {
        if (cancelled) return;
        const approved = verification ? verification.status === 'verified' : actor.profile?.approved === true;
        if (actor.profile?.approved !== approved) setStudentApproval(actor.email, approved);
      })
      .catch(() => {});
    return () => { cancelled = true; };
  }, [actor, verificationUseCases]);

  const applications = dashboard?.applications ?? EMPTY_APPLICATIONS;
  const recommendations = dashboard?.recommendations ?? [];
  const internshipProgress = dashboard?.progress ?? null;
  const studentName = dashboard?.studentName || [profile.firstName, profile.lastName].filter(Boolean).join(' ') || 'Student';
  const timeline = careerProgress?.timeline ?? [];
  const isStepComplete = (id) => timeline.find((step) => step.id === id)?.status === 'completed';
  const isVerified = isStepComplete('university-verification') || actor?.profile?.approved === true;
  const profileComplete = isStepComplete('profile-completed');
  const cvUploaded = isStepComplete('cv-uploaded');
  const readyForApplications = isVerified && profileComplete && cvUploaded;
  const verificationRejected = timeline.find((step) => step.id === 'university-verification')?.status === 'rejected';
  const statusLabel = readyForApplications
    ? 'Gati për aplikime'
    : isVerified
      ? 'I verifikuar'
      : verificationRejected
        ? 'Verifikimi u refuzua'
        : 'Verifikimi në pritje';
  const isVerificationPending = actor?.profile?.approved === false;
  const appliedIds = new Set(applications.filter((application) => application.status !== 'Rejected').map((application) => application.internshipId));
  const stats = [
    { label: 'Aplikime', value: applications.length, Icon: FileText, accent: 'bg-sky-200/10 text-sky-100', edge: 'border-t-sky-200/50' },
    { label: 'Në shqyrtim', value: applications.filter((item) => item.status === 'Under Review').length, Icon: Clock3, accent: 'bg-terracotta/15 text-cream', edge: 'border-t-terracotta/55' },
    { label: 'Në listën e ngushtë', value: applications.filter((item) => item.status === 'Shortlisted').length, Icon: UsersRound, accent: 'bg-cream/10 text-cream/80', edge: 'border-t-cream/35' },
    { label: 'Pranime', value: applications.filter((item) => item.status === 'Accepted').length, Icon: BadgeCheck, accent: 'bg-olive/20 text-cream', edge: 'border-t-olive/55' },
  ];

  const nextStep = !isVerified
    ? { title: 'Verifiko statusin studentor', description: 'Dërgo kërkesën për verifikim te universiteti.', action: 'Shko te verifikimi', href: '#verifikimi' }
    : !profileComplete
      ? { title: 'Plotëso profilin', description: 'Shto të dhënat që kompanitë të të njohin më mirë.', action: 'Plotëso profilin', href: '/profili' }
      : !cvUploaded
        ? { title: 'Ngarko CV-në', description: 'Bashkëngjit CV-në për të aplikuar në praktika.', action: 'Përditëso profilin', href: '/profili' }
        : internshipProgress
          ? { title: 'Ndiq praktikën', description: 'Shiko ecurinë dhe javën aktuale të praktikës.', action: 'Shiko progresin', href: '#career-timeline' }
          : applications.length
            ? { title: 'Ndiq aplikimet', description: 'Kontrollo përditësimet për aplikimet e tua.', action: 'Shiko aplikimet', href: '/student/applications' }
            : { title: 'Gjej praktikën e radhës', description: 'Eksploro mundësitë që përshtaten me interesat e tua.', action: 'Kërko praktika', href: '/kompanite' };

  const addApplication = async (details) => {
    await sendJson('POST', '/api/student/applications', { internshipId: selectedInternship.id, ...details });
    setSelectedInternship(null);
    await reloadDashboard();
  };

  if (isVerificationPending) {
    return <StudentWorkspace title="Paneli i studentit" subtitle="Përmbledhje">
      <header className="flex flex-wrap items-center justify-between gap-4">
        <div><p className="text-xs font-semibold uppercase tracking-[.14em] text-cream/45">Paneli yt</p><h2 className="mt-1 font-display text-4xl font-medium text-cream sm:text-5xl">Mirë se u ktheve, {studentName}!</h2></div>
        <StudentStatus label={statusLabel} ready={readyForApplications} verified={isVerified} />
      </header>
      {dashboardError && <p role="alert" className="mt-5 rounded-xl bg-rose-200/10 p-4 text-sm text-rose-100">{dashboardError} <button type="button" onClick={() => void reloadDashboard()} className="ml-2 font-semibold underline">Provo përsëri</button></p>}
      <div className="mt-7 grid gap-5 xl:grid-cols-[minmax(0,1.5fr)_minmax(17rem,.7fr)]">
        <StudentCareerTimeline data={careerProgress} internshipProgress={internshipProgress} isLoading={isLoading} error={careerProgressError} />
        <NextStepCard step={nextStep} />
      </div>
      {verificationUseCases && <UniversityVerificationCard useCases={verificationUseCases} actor={actor} profile={profile} />}
    </StudentWorkspace>;
  }

  return <StudentWorkspace title="Paneli i studentit" subtitle="Përmbledhje">
    <header className="flex flex-wrap items-center justify-between gap-4">
      <div><p className="text-xs font-semibold uppercase tracking-[.14em] text-cream/45">Paneli yt</p><h2 className="mt-1 font-display text-4xl font-medium text-cream sm:text-5xl">Mirë se u ktheve, {studentName}!</h2></div>
      <StudentStatus label={statusLabel} ready={readyForApplications} verified={isVerified} />
    </header>

    {dashboardError && <p role="alert" className="mt-5 rounded-xl bg-rose-200/10 p-4 text-sm text-rose-100">{dashboardError} <button type="button" onClick={() => void reloadDashboard()} className="ml-2 font-semibold underline">Provo përsëri</button></p>}
    {isLoading && <p role="status" className="mt-4 text-sm text-cream/50">Duke ngarkuar…</p>}

    <div className="mt-7 grid gap-5 xl:grid-cols-[minmax(0,1.5fr)_minmax(17rem,.7fr)]">
      <StudentCareerTimeline id="career-timeline" data={careerProgress} internshipProgress={internshipProgress} isLoading={isLoading} error={careerProgressError} />
      <NextStepCard step={nextStep} />
    </div>

    <section className="mt-10" aria-label="Statistikat e aplikimeve">
      <div className="mb-4 flex items-end justify-between gap-3"><div><p className="text-xs font-semibold uppercase tracking-[.14em] text-cream/40">Aktiviteti yt</p><h2 className="mt-1 font-display text-2xl text-cream">Statistikat</h2></div></div>
      <div className="grid grid-cols-2 gap-3 xl:grid-cols-4">{stats.map((stat) => <StatCard key={stat.label} {...stat} />)}</div>
    </section>

    <section className="mt-12" aria-labelledby="recommended-title">
      <div className="flex flex-wrap items-end justify-between gap-3"><div><p className="text-xs font-semibold uppercase tracking-[.14em] text-cream/40">Mundësi të reja</p><h2 id="recommended-title" className="mt-1 font-display text-3xl text-cream">Praktika të rekomanduara</h2></div><Link to="/kompanite" className="inline-flex items-center gap-2 text-sm font-semibold text-cream/65 transition-colors hover:text-cream">Shiko të gjitha <ArrowRight aria-hidden="true" className="size-4" /></Link></div>
      {!isLoading && recommendations.length === 0 && <p className="mt-5 rounded-2xl border border-cream/10 bg-cream/[.025] p-5 text-sm text-cream/55">Nuk ka praktika të hapura për momentin.</p>}
      <div className="mt-5 grid gap-4 xl:grid-cols-3">{recommendations.map((internship) => <article key={internship.id} className="group flex flex-col rounded-2xl border border-cream/10 bg-cream/[.035] p-5 text-cream shadow-sm transition-all hover:-translate-y-0.5 hover:border-cream/20 hover:bg-cream/[.055] hover:shadow-lg">
        <div className="flex items-center justify-between gap-3"><span className="grid size-10 place-items-center rounded-xl bg-cream/10 text-cream/80"><BriefcaseBusiness aria-hidden="true" className="size-5" /></span><span className="rounded-full border border-cream/10 px-2.5 py-1 text-xs text-cream/55">{internship.paid ? 'Me pagesë' : 'Pa pagesë'}</span></div>
        <h3 className="mt-4 font-display text-2xl leading-tight">{internship.title}</h3>
        <p className="mt-1 text-sm font-medium text-cream/55">{internship.company}</p>
        <div className="mt-4 flex flex-wrap gap-x-4 gap-y-2 text-xs text-cream/55"><span className="inline-flex items-center gap-1.5"><MapPin aria-hidden="true" className="size-3.5" />{internship.location}</span><span>{WORK_MODE_LABELS[internship.workMode] ?? internship.workMode}</span><span>{internship.durationMonths} muaj</span></div>
        {internship.matchPercentage != null && <p className="mt-3 text-xs font-semibold text-olive">Përputhshmëria {internship.matchPercentage}%</p>}
        {internship.skills?.length > 0 && <div className="mt-4 flex flex-wrap gap-1.5">{internship.skills.slice(0, 5).map((skill) => <span key={skill} className="rounded-full border border-olive/15 bg-olive/[.07] px-2.5 py-1 text-xs text-cream/70">{skill}</span>)}</div>}
        <div className="mt-auto flex items-center justify-end pt-5">{appliedIds.has(internship.id)
          ? <Link to="/student/applications" className="inline-flex min-h-10 items-center gap-2 rounded-lg border border-cream/15 px-4 py-2 text-sm font-semibold text-cream/75 transition-colors hover:bg-cream/10">Aplikuar <ArrowRight aria-hidden="true" className="size-4" /></Link>
          : <button type="button" disabled={!internship.canApply} onClick={() => setSelectedInternship(internship)} className="inline-flex min-h-10 items-center gap-2 rounded-lg bg-cream px-4 py-2 text-sm font-semibold text-charcoal transition-colors hover:bg-cream/85 disabled:cursor-not-allowed disabled:opacity-45">Apliko <ArrowUpRight aria-hidden="true" className="size-4" /></button>}
        </div>
      </article>)}</div>
    </section>

    <section className="mt-12" aria-labelledby="recent-applications-title">
      <div className="flex flex-wrap items-end justify-between gap-3"><div><p className="text-xs font-semibold uppercase tracking-[.14em] text-cream/40">Përditësimet</p><h2 id="recent-applications-title" className="mt-1 font-display text-3xl text-cream">Aplikimet e fundit</h2></div><Link to="/student/applications" className="inline-flex items-center gap-2 text-sm font-semibold text-cream/65 transition-colors hover:text-cream">Shiko të gjitha <ArrowRight aria-hidden="true" className="size-4" /></Link></div>
      <div className="mt-5 overflow-hidden rounded-2xl border border-cream/10 bg-cream/[.025]">
        {applications.slice(0, 4).map((application, index) => <article key={application.id} className={`flex flex-wrap items-center justify-between gap-3 p-4 transition-colors hover:bg-cream/[.035] sm:px-5 ${index ? 'border-t border-cream/[.07]' : ''}`}>
          <div className="flex min-w-0 items-center gap-3"><span className="grid size-10 shrink-0 place-items-center rounded-xl bg-cream/[.06] text-cream/65"><FileText aria-hidden="true" className="size-4" /></span><div className="min-w-0"><h3 className="truncate text-sm font-semibold text-cream">{application.positionTitle}</h3><p className="mt-0.5 text-sm text-cream/50">{application.companyName}</p></div></div>
          <Status status={application.status} />
        </article>)}
        {!isLoading && applications.length === 0 && <div className="flex items-center justify-between gap-4 p-5"><p className="text-sm text-cream/55">Ende nuk ke aplikuar në ndonjë praktikë.</p><Link to="/kompanite" className="shrink-0 text-sm font-semibold text-cream hover:underline">Gjej praktikë</Link></div>}
      </div>
    </section>
    {selectedInternship && <ApplicationModal internship={selectedInternship} studentName={studentName} cvName={profile.documents.cv} onClose={() => setSelectedInternship(null)} onSubmit={addApplication} />}
  </StudentWorkspace>;
}
