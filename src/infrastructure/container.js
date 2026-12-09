import { createHttpAdminHomeRepository } from '../adapters/outbound/http/HttpAdminHomeRepository';
import { createHttpAdminStudentRepository } from '../adapters/outbound/http/HttpAdminStudentRepository';
import { createHttpCandidateApplicationRepository } from '../adapters/outbound/http/HttpCandidateApplicationRepository';
import { createHttpCareerFieldRepository } from '../adapters/outbound/http/HttpCareerFieldRepository';
import { createHttpCompanyRepository } from '../adapters/outbound/http/HttpCompanyRepository';
import { createHttpContactRepository } from '../adapters/outbound/http/HttpContactRepository';
import { createHttpFaqRepository } from '../adapters/outbound/http/HttpFaqRepository';
import { createHttpHomeRepository } from '../adapters/outbound/http/HttpHomeRepository';
import { createHttpInternshipRepository } from '../adapters/outbound/http/HttpInternshipRepository';
import { createHttpStudentVerificationRepository } from '../adapters/outbound/http/HttpStudentVerificationRepository';
import { createHttpStoryRepository } from '../adapters/outbound/http/HttpStoryRepository';
import { createHttpStudentApplicationRepository } from '../adapters/outbound/http/HttpStudentApplicationRepository';
import { createHttpUniversityApplicationRepository } from '../adapters/outbound/http/HttpUniversityApplicationRepository';
import { createHttpUniversityRepository } from '../adapters/outbound/http/HttpUniversityRepository';
import { createMockApplicationRepository } from '../adapters/outbound/mock/MockApplicationRepository';
import { createMockCandidateApplicationRepository } from '../adapters/outbound/mock/MockCandidateApplicationRepository';
import { createMockCompanyRegistrationRepository } from '../adapters/outbound/mock/MockCompanyRegistrationRepository';
import { createAdminHomeUseCases } from '../application/adminHomeUseCases';
import { createBlogUseCases } from '../application/blogUseCases';
import { createCareerPathUseCases } from '../application/careerPathUseCases';
import { createCompanyUseCases } from '../application/companyUseCases';
import { createCompanyWorkspaceUseCases } from '../application/companyWorkspaceUseCases';
import { createContactUseCases } from '../application/contactUseCases';
import { createFaqUseCases } from '../application/faqUseCases';
import { createHomeUseCases } from '../application/homeUseCases';
import { createStudentApplicationUseCases } from '../application/studentApplicationUseCases';
import { createUniversityUseCases } from '../application/universityUseCases';
import { createUniversityWorkspaceUseCases } from '../application/universityWorkspaceUseCases';

export function createContainer() {
  const internshipRepository = createHttpInternshipRepository();
  const companyRepository = createHttpCompanyRepository();
  const candidateApplicationRepository = createMockCandidateApplicationRepository();
  const storyRepository = createHttpStoryRepository();
  const universityRepository = createHttpUniversityRepository();
  const studentVerificationRepository = createHttpStudentVerificationRepository();

  return {
    homeUseCases: createHomeUseCases({
      homeRepository: createHttpHomeRepository(),
    }),
    adminHomeUseCases: createAdminHomeUseCases({
      adminHomeRepository: createHttpAdminHomeRepository(),
    }),
    adminStudentRepository: createHttpAdminStudentRepository(),
    companyUseCases: createCompanyUseCases({
      internshipRepository,
      companyRepository,
      applicationRepository: createMockApplicationRepository(),
      companyRegistrationRepository: createMockCompanyRegistrationRepository(),
    }),
    blogUseCases: createBlogUseCases({
      storyRepository,
      companyRepository,
    }),
    careerPathUseCases: createCareerPathUseCases({
      careerFieldRepository: createHttpCareerFieldRepository(),
    }),
    companyWorkspaceUseCases: createCompanyWorkspaceUseCases({
      companyRepository,
      internshipRepository,
      candidateApplicationRepository: createHttpCandidateApplicationRepository(),
      storyRepository,
      studentVerificationRepository,
      universityRepository,
    }),
    studentApplicationUseCases: createStudentApplicationUseCases({
      internshipRepository,
      companyRepository,
      candidateApplicationRepository,
      studentApplicationRepository: createHttpStudentApplicationRepository(),
      studentVerificationRepository,
    }),
    universityUseCases: createUniversityUseCases({
      universityRepository,
      studentVerificationRepository,
      storyRepository,
    }),
    contactUseCases: createContactUseCases({
      contactRepository: createHttpContactRepository(),
    }),
    faqUseCases: createFaqUseCases({
      faqRepository: createHttpFaqRepository(),
    }),
    universityWorkspaceUseCases: createUniversityWorkspaceUseCases({
      universityRepository,
      studentVerificationRepository,
      candidateApplicationRepository: createHttpUniversityApplicationRepository(),
    }),
  };
}
