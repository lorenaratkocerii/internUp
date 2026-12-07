using InternUp.Application.Admin;
using InternUp.Application.CareerFields;
using InternUp.Application.Companies;
using InternUp.Application.Contact;
using InternUp.Application.Faq;
using InternUp.Application.Home;
using InternUp.Application.Ports.Inbound;
using InternUp.Application.Universities;
using InternUp.Application.Verifications;
using InternUp.Application.StoryCategories;
using InternUp.Application.Students;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace InternUp.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.TryAddSingleton(TimeProvider.System);
        services.AddScoped<IHomeUseCases, HomeService>();
        services.AddScoped<IAdminHomeUseCases, AdminHomeService>();
        services.AddScoped<IUniversityUseCases, UniversityService>();
        services.AddScoped<IVerificationUseCases, VerificationService>();
        services.AddScoped<IStoryCategoryUseCases, StoryCategoryService>();
        services.AddScoped<ICompanyUseCases, CompanyService>();
        services.AddScoped<ICompanyWorkspaceUseCases, CompanyWorkspaceService>();
        services.AddScoped<IContactUseCases, ContactService>();
        services.AddScoped<ICareerFieldUseCases, CareerFieldService>();
        services.AddScoped<IFaqUseCases, FaqService>();
        services.AddScoped<IStudentProgressUseCases, StudentProgressService>();
        services.AddScoped<IStudentProfileCompletionUseCases, StudentProfileCompletionService>();
        return services;
    }
}
