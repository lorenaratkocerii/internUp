import {BadgeCheck,BookOpen,BriefcaseBusiness,Building2,
  ChartColumn,
  ChevronDown,
  ChevronRight,
  CircleHelp,
  Compass,
  Cpu,
  ExternalLink,
  FileText,Gift,
  GraduationCap,
LayoutDashboard,
  ListChecks,
  LogOut,
  MapPin,
  Menu,Send,Sparkles,Tags,X,
} from 'lucide-react';
import { Inbox } from 'lucide-react';
import { useEffect, useState } from 'react';
import { Link, useNavigate, useSearchParams } from 'react-router';
import { useDocumentTitle } from '../../companies/hooks/useDocumentTitle';
import { useCurrentActor } from '../../auth/useCurrentActor';
import { Logo } from '../../home/components/ui/Logo';
import { logoutUser } from '../../login/authSession';
import { AdminTableView } from '../components/AdminTableView';
import { findHomeTable } from '../homeTables';
import { CONTACT_ADMIN_VIEW, ContactMessagesPanel } from '../../contact/admin/ContactMessagesPanel';
import { StudentManagementView } from '../components/StudentManagementView';
import { StudentAnalyticsView } from '../components/StudentAnalyticsView';

const tableIcons = {
  kompanite: Building2,
  teknologjite_kompanive: Cpu,
  perfitimet_kompanive: Gift,
  praktikat: BriefcaseBusiness,
  aftesite_praktikave: Sparkles,
  kerkesat_praktikave: ListChecks,
  pergjegjesite_praktikave: FileText,
  aplikimet: Send,
  blog_stories: BookOpen,
  blog_categories: Tags,
  fushat: Compass,
  faq: CircleHelp,
  universitetet: GraduationCap,
  verifikimet: BadgeCheck,
  qytetet: MapPin,
  statistikat: ChartColumn,
};

const sections = [
  { id: 'students', label: 'Studentët', tableIds: [], customItems: [{ id: 'studentet', label: 'Studentët', icon: GraduationCap }, { id: 'student-analytics', label: 'Analitika', icon: ChartColumn }] },
  { id: 'company', label: 'Kompanitë', tableIds: ['kompanite', 'teknologjite_kompanive', 'perfitimet_kompanive'] },
  {
    id: 'internship',
    label: 'Praktikat',
    tableIds: ['praktikat', 'aplikimet', 'aftesite_praktikave', 'kerkesat_praktikave', 'pergjegjesite_praktikave'],
  },
  { id: 'blog', label: 'Blogu', tableIds: ['blog_stories', 'blog_categories'] },
  { id: 'fields', label: 'Fushat', tableIds: ['fushat'] },
  { id: 'faq', label: 'FAQ', tableIds: ['faq'] },
  { id: 'universities', label: 'Universitetet', tableIds: ['universitetet', 'verifikimet'] },
  { id: 'home', label: 'Homepage', tableIds: ['statistikat', 'qytetet'] },
].map((section) => ({ ...section, tables: section.customItems ?? section.tableIds.map(findHomeTable).filter(Boolean) }));

const summaryTableIds = ['kompanite', 'praktikat', 'aplikimet', 'blog_stories'];

const navItemClass = (isActive) =>
  `flex min-h-10 w-full items-center gap-3 rounded-[10px] px-3 text-sm transition-colors ${
    isActive ? 'bg-cream font-semibold text-charcoal' : 'text-cream/70 hover:bg-cream/[0.07] hover:text-cream'
  }`;

function useTableCounts(useCases, enabled) {
  const [counts, setCounts] = useState({});

  useEffect(() => {
    if (!enabled) return undefined;
    let isCurrent = true;
    const tableIds = sections.flatMap((section) => section.tableIds);
    Promise.allSettled(tableIds.map((tableId) => useCases.getTableRows(tableId))).then((results) => {
      if (!isCurrent) return;
      setCounts(
        Object.fromEntries(
          results.map((result, index) => [tableIds[index], result.status === 'fulfilled' ? result.value.length : null]),
        ),
      );
    });
    return () => {
      isCurrent = false;
    };
  }, [useCases, enabled]);

  return counts;
}

export function AdminDashboardPage({ useCases, contactUseCases, studentRepository }) {
  const [searchParams, setSearchParams] = useSearchParams();
  const activeTable = findHomeTable(searchParams.get('tabela'));
  const isContactView = searchParams.get('tabela') === CONTACT_ADMIN_VIEW;
  const isStudentsView = searchParams.get('tabela') === 'studentet';
  const isStudentAnalyticsView = searchParams.get('tabela') === 'student-analytics';
  const activeSection = sections.find((section) => section.tableIds.includes(activeTable?.id));
  useDocumentTitle(isStudentAnalyticsView ? 'Analitika e studentëve · Admin' : isStudentsView ? 'Studentët · Admin' : activeTable ? `${activeTable.label} · Admin` : 'Paneli i adminit');
  const actor = useCurrentActor();
  const navigate = useNavigate();
  const [menuOpen, setMenuOpen] = useState(false);
  const [openSections, setOpenSections] = useState(() => new Set(sections.map((section) => section.id)));
  const counts = useTableCounts(useCases, !activeTable && !isContactView && !isStudentsView && !isStudentAnalyticsView);

  const toggleSection = (sectionId) =>
    setOpenSections((current) => {
      const next = new Set(current);
      if (next.has(sectionId)) next.delete(sectionId);
      else next.add(sectionId);
      return next;
    });

  const selectTable = (tableId) => {
    setSearchParams(tableId ? { tabela: tableId } : {});
    setMenuOpen(false);
  };

  const handleLogout = () => {
    logoutUser();
    navigate('/');
  };

  const displayName = actor?.name || 'Administratori';
  const initial = displayName.charAt(0).toUpperCase();
  const formatCount = (tableId) => (counts[tableId] === undefined ? '…' : (counts[tableId] ?? '—'));

  const sidebar = (
    <div className="flex h-full flex-col">
      <div className="flex h-16 items-center justify-between px-5">
        <Link to="/" className="text-cream" aria-label="InternUp, kreu">
          <Logo />
        </Link>
        <button type="button" className="grid size-9 place-items-center text-cream/70 lg:hidden" onClick={() => setMenuOpen(false)} aria-label="Mbyll menunë">
          <X aria-hidden="true" className="size-5" />
        </button>
      </div>
      <nav aria-label="Navigimi i adminit" className="flex-1 space-y-4 overflow-y-auto p-3">
        <div className="space-y-0.5">
          <button type="button" onClick={() => selectTable(null)} className={navItemClass(!activeTable && !isContactView && !isStudentsView && !isStudentAnalyticsView)}>
            <LayoutDashboard aria-hidden="true" className="size-4" />
            Përmbledhja
          </button>
          <button
            type="button"
            onClick={() => selectTable(CONTACT_ADMIN_VIEW)}
            aria-current={isContactView ? 'page' : undefined}
            className={navItemClass(isContactView)}
          >
            <Inbox aria-hidden="true" className="size-4" />
            Mesazhet e kontaktit
          </button>
        </div>
        {sections.map(({ id, label, tables }) => {
          const isOpen = openSections.has(id);
          return (
            <div key={id}>
              <button
                type="button"
                onClick={() => toggleSection(id)}
                aria-expanded={isOpen}
                aria-controls={`admin-${id}-tabelat`}
                className="flex w-full items-center px-3 py-1 text-[11px] font-semibold tracking-[0.14em] text-cream/45 uppercase hover:text-cream/70"
              >
                {label}
                <ChevronDown aria-hidden="true" className={`ml-auto size-3.5 transition-transform ${isOpen ? '' : '-rotate-90'}`} />
              </button>
              {isOpen && (
                <ul id={`admin-${id}-tabelat`} className="mt-1 space-y-0.5">
                  {tables.map((table) => {
                    const Icon = table.icon ?? tableIcons[table.id];
                    const isActive = table.id === 'studentet' ? isStudentsView : table.id === 'student-analytics' ? isStudentAnalyticsView : activeTable?.id === table.id;
                    return (
                      <li key={table.id}>
                        <button
                          type="button"
                          onClick={() => selectTable(table.id)}
                          aria-current={isActive ? 'page' : undefined}
                          className={navItemClass(isActive)}
                        >
                          <Icon aria-hidden="true" className="size-4 shrink-0" />
                          <span className="truncate">{table.label}</span>
                        </button>
                      </li>
                    );
                  })}
                </ul>
              )}
            </div>
          );
        })}
      </nav>
      <div className="space-y-1 border-t border-cream/10 p-3">
        <Link to="/" className="flex min-h-10 items-center gap-3 rounded-[10px] px-3 text-sm text-cream/70 hover:bg-cream/[0.07] hover:text-cream">
          <ExternalLink aria-hidden="true" className="size-4" />
          Shiko faqen publike
        </Link>
        <button type="button" onClick={handleLogout} className="flex min-h-10 w-full items-center gap-3 rounded-[10px] px-3 text-sm text-cream/70 hover:bg-cream/[0.07] hover:text-cream">
          <LogOut aria-hidden="true" className="size-4" />
          Dil
        </button>
      </div>
    </div>
  );

  return (
    <div className="min-h-svh bg-charcoal text-cream">
      <aside className="fixed inset-y-0 left-0 z-40 hidden w-64 border-r border-cream/10 bg-charcoal lg:block">{sidebar}</aside>
      {menuOpen && (
        <div className="fixed inset-0 z-50 lg:hidden">
          <button type="button" className="absolute inset-0 bg-charcoal/70 backdrop-blur-sm" onClick={() => setMenuOpen(false)} aria-label="Mbyll menunë" />
          <aside className="relative h-full w-72 max-w-[85vw] border-r border-cream/10 bg-charcoal motion-safe:animate-fade-up">{sidebar}</aside>
        </div>
      )}

      <div className="lg:pl-64">
        <header className="sticky top-0 z-30 flex h-16 items-center gap-3 border-b border-cream/10 bg-charcoal/90 px-4 backdrop-blur-md sm:px-6">
          <button type="button" className="grid size-10 place-items-center rounded-[10px] text-cream/80 hover:bg-cream/[0.07] lg:hidden" onClick={() => setMenuOpen(true)} aria-label="Hap menunë">
            <Menu aria-hidden="true" className="size-5" />
          </button>
          <nav aria-label="Vendndodhja" className="flex min-w-0 items-center gap-1.5 text-sm">
            <button type="button" onClick={() => selectTable(null)} className={activeTable || isContactView || isStudentsView || isStudentAnalyticsView ? 'text-cream/55 hover:text-cream' : 'font-semibold'}>
              Paneli
            </button>
            {isContactView && (
              <>
                <ChevronRight aria-hidden="true" className="size-4 shrink-0 text-cream/30" />
                <span className="truncate font-semibold">Mesazhet e kontaktit</span>
              </>
            )}
            {isStudentsView && <><ChevronRight aria-hidden="true" className="size-4 shrink-0 text-cream/30" /><span className="truncate font-semibold">Studentët</span></>}
            {isStudentAnalyticsView && <><ChevronRight aria-hidden="true" className="size-4 shrink-0 text-cream/30" /><span className="text-cream/55">Studentët</span><ChevronRight aria-hidden="true" className="size-4 shrink-0 text-cream/30" /><span className="truncate font-semibold">Analitika</span></>}
            {activeTable && (
              <>
                <ChevronRight aria-hidden="true" className="size-4 shrink-0 text-cream/30" />
                <span className="hidden text-cream/55 sm:inline">{activeSection?.label}</span>
                <ChevronRight aria-hidden="true" className="hidden size-4 shrink-0 text-cream/30 sm:inline" />
                <span className="truncate font-semibold">{activeTable.label}</span>
              </>
            )}
          </nav>
          <span className="ml-auto hidden items-center gap-2 rounded-full border border-cream/10 py-1 pr-3 pl-1 text-sm sm:flex">
            <span className="grid size-7 place-items-center rounded-full bg-terracotta text-xs font-semibold">{initial}</span>
            <span className="max-w-40 truncate">{displayName}</span>
          </span>
        </header>

        <main id="permbajtja" className="mx-auto max-w-[90rem] px-4 py-6 sm:px-6 lg:py-8">
          {activeTable ? (
            <AdminTableView key={activeTable.id} table={activeTable} useCases={useCases} />
          ) : isStudentsView ? (
            <StudentManagementView repository={studentRepository} />
          ) : isStudentAnalyticsView ? (
            <StudentAnalyticsView repository={studentRepository} />
          ) : isContactView ? (
            <ContactMessagesPanel useCases={contactUseCases} />
          ) : (
            <>
              <p className="text-xs font-semibold tracking-[0.14em] text-cream/45 uppercase">Paneli i adminit</p>
              <h1 className="mt-1 font-display text-3xl font-medium tracking-tight sm:text-4xl">Mirë se erdhe, {displayName}</h1>

              <div className="mt-8 grid grid-cols-2 gap-4 lg:grid-cols-4">
                {summaryTableIds.map((tableId) => {
                  const table = findHomeTable(tableId);
                  return (
                    <button
                      key={tableId}
                      type="button"
                      onClick={() => selectTable(tableId)}
                      className="rounded-[14px] border border-cream/10 bg-cream/[0.04] p-5 text-left transition-colors hover:border-cream/25 hover:bg-cream/[0.07]"
                    >
                      <span className="block truncate text-sm text-cream/60">{table.label}</span>
                      <span className="mt-3 block font-display text-3xl font-medium tabular-nums">{formatCount(tableId)}</span>
                    </button>
                  );
                })}
              </div>

              <div className="mt-10 grid gap-6 xl:grid-cols-2">
                {sections.map(({ id, label, tables }) => (
                  <section key={id} aria-labelledby={`seksioni-${id}`} className="rounded-[18px] border border-cream/10 bg-cream/[0.03] p-5">
                    <h2 id={`seksioni-${id}`} className="font-display text-xl font-medium">
                      {label}
                    </h2>
                    <ul className="mt-4 grid gap-3 sm:grid-cols-2">
                      {tables.map((table) => (
                        <li key={table.id}>
                          <button
                            type="button"
                            onClick={() => selectTable(table.id)}
                            className="group flex h-full w-full items-center gap-3 rounded-[12px] border border-cream/10 bg-charcoal px-4 py-3 text-left transition-colors hover:border-cream/25 hover:bg-cream/[0.05]"
                          >
                            <span className="min-w-0 flex-1 truncate text-sm font-medium">{table.label}</span>
                            <span className="text-sm text-cream/50 tabular-nums">{formatCount(table.id)}</span>
                            <ChevronRight aria-hidden="true" className="size-4 text-cream/30 group-hover:text-cream/70" />
                          </button>
                        </li>
                      ))}
                    </ul>
                  </section>
                ))}
              </div>
            </>
          )}
        </main>
      </div>
    </div>
  );
}
