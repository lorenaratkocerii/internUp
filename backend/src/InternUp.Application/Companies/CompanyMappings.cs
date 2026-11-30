using InternUp.Application.Companies.Dtos;
using InternUp.Domain.Entities;
using InternUp.Domain.Enums;

namespace InternUp.Application.Companies;

internal static class CompanyMappings
{
    public static CompanyDto ToDto(Company company, int activePositions) => new(
        company.Id,
        company.Name,
        company.ShortDescription,
        company.Description,
        company.History,
        company.FoundedYear,
        company.Location,
        company.Website,
        company.Industry,
        company.Size,
        company.WorkMode.ToDisplay(),
        company.Technologies.OrderBy(item => item.Id).Select(item => item.Name).ToList(),
        company.Culture,
        company.Benefits.OrderBy(item => item.Id).Select(item => item.Name).ToList(),
        company.CoverImage,
        company.CoverAlt,
        company.CoverPosition,
        company.Logo,
        activePositions);

    public static InternshipDto ToDto(Internship internship, string companyName, DateOnly today)
    {
        var status = internship.GetStatus(today);
        return new InternshipDto(
            internship.Id,
            internship.Title,
            internship.CompanyId,
            companyName,
            internship.Location,
            internship.WorkMode.ToDisplay(),
            internship.DurationMonths,
            internship.Schedule,
            internship.Paid,
            internship.Stipend,
            internship.Description,
            internship.Responsibilities.OrderBy(item => item.Id).Select(item => item.Text).ToList(),
            internship.Requirements.OrderBy(item => item.Id).Select(item => item.Text).ToList(),
            internship.Skills.OrderBy(item => item.Id).Select(item => item.Name).ToList(),
            internship.OpensAt,
            internship.ClosesAt,
            internship.Seats,
            internship.Featured,
            status.ToDisplay(),
            status != ApplicationStatus.Closed);
    }

    public static CompanyApplicationDto ToDto(CompanyApplicationView view) => new(
        view.Application.Id,
        view.Application.InternshipId,
        view.CompanyId,
        view.PositionTitle,
        view.CompanyName,
        new ApplicationStudentDto(view.StudentEmail, view.StudentName, view.University, view.Major, view.City, view.Skills),
        view.Application.Cv,
        view.Application.CoverLetter,
        view.Application.Message,
        view.Application.Status,
        view.Application.SubmittedAt,
        view.Application.UpdatedAt,
        view.VerifiedBy);
}
