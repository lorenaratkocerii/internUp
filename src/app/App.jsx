import { lazy, Suspense } from 'react';
import { Route, Routes, useLocation } from 'react-router';
import { Role } from '../domain/auth/accessControl';
import { RequireRole } from '../features/auth/RequireRole';
import { NotFoundMessage } from '../features/companies/components/NotFoundMessage';
import { HomePage } from '../features/home/pages/HomePage';
import { AppLayout } from './AppLayout';
import { PageErrorBoundary } from './PageErrorBoundary';
import { PageLoader } from './PageLoader';

const lazyPage = (load, name) => lazy(() => load().then((module) => ({ default: module[name] })));

const CompaniesPage = lazyPage(() => import('../features/companies/pages/CompaniesPage'), 'CompaniesPage');
const CompanyProfilePage = lazyPage(() => import('../features/companies/pages/CompanyProfilePage'), 'CompanyProfilePage');
const PositionPage = lazyPage(() => import('../features/companies/pages/PositionPage'), 'PositionPage');
const BlogPage = lazyPage(() => import('../features/blog/pages/BlogPage'), 'BlogPage');
const CareerFieldPage = lazyPage(() => import('../features/career-paths/pages/CareerFieldPage'), 'CareerFieldPage');
const CareerFieldsPage = lazyPage(() => import('../features/career-paths/pages/CareerFieldsPage'), 'CareerFieldsPage');
const ContactPage = lazyPage(() => import('../features/contact/pages/ContactPage'), 'ContactPage');
const ShareStoryPage = lazyPage(() => import('../features/blog/pages/ShareStoryPage'), 'ShareStoryPage');
const StoryDetailsPage = lazyPage(() => import('../features/blog/pages/StoryDetailsPage'), 'StoryDetailsPage');
const CompanyAccountProfilePage = lazyPage(() => import('../features/company-workspace/pages/CompanyAccountProfilePage'), 'CompanyAccountProfilePage');
const CompanyApplicationsPage = lazyPage(() => import('../features/company-workspace/pages/CompanyApplicationsPage'), 'CompanyApplicationsPage');
const CompanyDashboardPage = lazyPage(() => import('../features/company-workspace/pages/CompanyDashboardPage'), 'CompanyDashboardPage');
const InternshipEditorPage = lazyPage(() => import('../features/company-workspace/pages/InternshipEditorPage'), 'InternshipEditorPage');
const ManageInternshipsPage = lazyPage(() => import('../features/company-workspace/pages/ManageInternshipsPage'), 'ManageInternshipsPage');
const VerifyInternsPage = lazyPage(() => import('../features/company-workspace/pages/VerifyInternsPage'), 'VerifyInternsPage');
const AdminDashboardPage = lazyPage(() => import('../features/admin/pages/AdminDashboardPage'), 'AdminDashboardPage');
const LoginPage = lazyPage(() => import('../features/login/pages/LoginPage'), 'LoginPage');
const LoginRolePage = lazyPage(() => import('../features/login/pages/LoginRolePage'), 'LoginRolePage');
const SignupPage = lazyPage(() => import('../features/signup/pages/SignupPage'), 'SignupPage');
const SignupRolePage = lazyPage(() => import('../features/signup/pages/SignupRolePage'), 'SignupRolePage');
const StudentProfilePage = lazyPage(() => import('../features/student/pages/StudentProfilePage'), 'StudentProfilePage');
const StudentDashboardPage = lazyPage(() => import('../features/student/pages/StudentDashboardPage'), 'StudentDashboardPage');
const StudentApplicationsPage = lazyPage(() => import('../features/student/pages/StudentApplicationsPage'), 'StudentApplicationsPage');
const UniversitiesPage = lazyPage(() => import('../features/universities/pages/UniversitiesPage'), 'UniversitiesPage');
const UniversityProfilePage = lazyPage(() => import('../features/universities/pages/UniversityProfilePage'), 'UniversityProfilePage');
const UniversityAccountProfilePage = lazyPage(() => import('../features/university-workspace/pages/UniversityAccountProfilePage'), 'UniversityAccountProfilePage');
const UniversityDashboardPage = lazyPage(() => import('../features/university-workspace/pages/UniversityDashboardPage'), 'UniversityDashboardPage');
const UniversityStudentsPage = lazyPage(() => import('../features/university-workspace/pages/UniversityStudentsPage'), 'UniversityStudentsPage');
const VerifyStudentsPage = lazyPage(() => import('../features/university-workspace/pages/VerifyStudentsPage'), 'VerifyStudentsPage');

export function App({ container }) {
  const {
    homeUseCases,
    adminHomeUseCases,
    companyUseCases,
    blogUseCases,
    careerPathUseCases,
    companyWorkspaceUseCases,
    contactUseCases,
    faqUseCases,
    studentApplicationUseCases,
    universityUseCases,
    universityWorkspaceUseCases,
  } = container;
  const { pathname } = useLocation();

  return (
    <PageErrorBoundary resetKey={pathname}>
      <Suspense fallback={<PageLoader />}>
        <Routes>
          <Route element={<AppLayout faqUseCases={faqUseCases} />}>
            <Route index element={<HomePage useCases={homeUseCases} universityUseCases={universityUseCases} blogUseCases={blogUseCases} />} />
            <Route path="kompanite" element={<CompaniesPage useCases={companyUseCases} />} />
            <Route path="kompanite/:companyId" element={<CompanyProfilePage useCases={companyUseCases} />} />
            <Route
              path="kompanite/:companyId/pozitat/:positionId"
              element={<PositionPage useCases={companyUseCases} applicationUseCases={studentApplicationUseCases} />}
            />
            <Route path="universitetet" element={<UniversitiesPage useCases={universityUseCases} />} />
            <Route path="universitetet/:universityId" element={<UniversityProfilePage useCases={universityUseCases} />} />
            <Route path="blog" element={<BlogPage useCases={blogUseCases} />} />
            <Route path="blog/shkruaj" element={<ShareStoryPage useCases={blogUseCases} />} />
            <Route path="fushat" element={<CareerFieldsPage useCases={careerPathUseCases} />} />
            <Route path="fushat/:fieldId" element={<CareerFieldPage useCases={careerPathUseCases} />} />
            <Route path="blog/:storyId"element={<StoryDetailsPage useCases={blogUseCases} universityUseCases={universityUseCases} />} />
            <Route path="kontakti" element={<ContactPage useCases={contactUseCases} />} />
            <Route path="regjistrohu" element={<SignupPage />} />
            <Route path="regjistrohu/:role" element={<SignupRolePage universityUseCases={universityUseCases} universityWorkspaceUseCases={universityWorkspaceUseCases} />} />
            <Route path="hyr" element={<LoginPage />} />
            <Route path="hyr/student" element={<LoginRolePage role="student" />} />
            <Route path="hyr/universitet" element={<LoginRolePage role="universitet" />} />
            <Route path="hyr/kompani" element={<LoginRolePage role="kompani" />} />

            <Route element={<RequireRole role={Role.STUDENT} />}>
              <Route path="profili" element={<StudentProfilePage universityUseCases={universityUseCases} />} />
              <Route
                path="student"
                element={<StudentDashboardPage useCases={studentApplicationUseCases} verificationUseCases={universityUseCases} />}
              />
              <Route path="student/applications" element={<StudentApplicationsPage useCases={studentApplicationUseCases} />} />
            </Route>

            <Route element={<RequireRole role={Role.COMPANY} />}>
              <Route path="kompani" element={<CompanyDashboardPage useCases={companyWorkspaceUseCases} />} />
              <Route path="kompani/profili" element={<CompanyAccountProfilePage useCases={companyWorkspaceUseCases} />} />
              <Route path="kompani/pozitat" element={<ManageInternshipsPage useCases={companyWorkspaceUseCases} />} />
              <Route path="kompani/pozitat/e-re" element={<InternshipEditorPage useCases={companyWorkspaceUseCases} />} />
              <Route path="kompani/pozitat/:internshipId/ndrysho" element={<InternshipEditorPage useCases={companyWorkspaceUseCases} />} />
              <Route path="kompani/aplikimet" element={<CompanyApplicationsPage useCases={companyWorkspaceUseCases} />} />
              <Route path="kompani/verifikimi" element={<VerifyInternsPage useCases={companyWorkspaceUseCases} />} />
            </Route>

            <Route element={<RequireRole role={Role.UNIVERSITY} />}>
              <Route path="universitet" element={<UniversityDashboardPage useCases={universityWorkspaceUseCases} />} />
              <Route path="universitet/verifikimi" element={<VerifyStudentsPage useCases={universityWorkspaceUseCases} />} />
              <Route path="universitet/studentet" element={<UniversityStudentsPage useCases={universityWorkspaceUseCases} />} />
              <Route path="universitet/profili" element={<UniversityAccountProfilePage useCases={universityWorkspaceUseCases} />} />
            </Route>

            <Route
              path="*"
              element={
                <NotFoundMessage
                  title="Kjo faqe nuk u gjet."
                  description="Lidhja mund të jetë e pasaktë ose faqja mund të jetë hequr."
                  href="/"
                  linkLabel="Kthehu në kreu"
                />
              }
            />
          </Route>

          <Route element={<RequireRole role={Role.ADMIN} />}>
            <Route path="admin" element={<AdminDashboardPage useCases={adminHomeUseCases} contactUseCases={contactUseCases} studentRepository={container.adminStudentRepository} />} />
          </Route>
        </Routes>
      </Suspense>
    </PageErrorBoundary>
  );
}
