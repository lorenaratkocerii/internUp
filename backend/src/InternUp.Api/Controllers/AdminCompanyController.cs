using InternUp.Domain.Entities;
using InternUp.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InternUp.Api.Controllers;

[ApiController]
[Route("api/admin/company")]
[Produces("application/json")]
public sealed class AdminCompanyController(InternUpDbContext db) : ControllerBase
{
    [HttpGet("technologies")]
    public async Task<ActionResult<IReadOnlyList<AdminCompanyItemDto>>> Technologies(CancellationToken cancellationToken)
    {
        if (!User.IsInRole("admin")) return Forbidden();
        return Ok(await CompanyItems(db.Set<CompanyTechnology>(), item => item.Id, item => item.CompanyId, item => item.Name, cancellationToken));
    }

    [HttpPost("technologies")]
    public async Task<ActionResult<AdminCompanyItemDto>> CreateTechnology(SaveCompanyItemRequest request, CancellationToken cancellationToken)
    {
        if (!User.IsInRole("admin")) return Forbidden();
        if (await FindCompany(request.CompanyId, cancellationToken) is not { } company) return MissingCompany();
        if (await db.Set<CompanyTechnology>().AnyAsync(item => item.CompanyId == company.Id && item.Name == request.Name.Trim(), cancellationToken))
            return Conflict(new { title = "Kjo teknologji ekziston tashmë për këtë kompani." });
        var technology = CompanyTechnology.Create(company.Id, request.Name);
        db.Add(technology);
        await db.SaveChangesAsync(cancellationToken);
        return StatusCode(StatusCodes.Status201Created, new AdminCompanyItemDto(technology.Id, company.Id, company.Name, technology.Name));
    }

    [HttpPut("technologies/{id:int}")]
    public async Task<ActionResult<AdminCompanyItemDto>> UpdateTechnology(int id, SaveCompanyItemRequest request, CancellationToken cancellationToken)
    {
        if (!User.IsInRole("admin")) return Forbidden();
        var technology = await db.Set<CompanyTechnology>().SingleOrDefaultAsync(item => item.Id == id, cancellationToken);
        if (technology is null) return NotFound();
        if (await FindCompany(request.CompanyId, cancellationToken) is not { } company) return MissingCompany();
        if (await db.Set<CompanyTechnology>().AnyAsync(item => item.Id != id && item.CompanyId == company.Id && item.Name == request.Name.Trim(), cancellationToken))
            return Conflict(new { title = "Kjo teknologji ekziston tashmë për këtë kompani." });
        technology.Update(company.Id, request.Name);
        await db.SaveChangesAsync(cancellationToken);
        return Ok(new AdminCompanyItemDto(technology.Id, company.Id, company.Name, technology.Name));
    }

    [HttpDelete("technologies/{id:int}")]
    public Task<IActionResult> DeleteTechnology(int id, CancellationToken cancellationToken) =>
        Delete<CompanyTechnology>(item => item.Id == id, cancellationToken);

    [HttpGet("benefits")]
    public async Task<ActionResult<IReadOnlyList<AdminCompanyItemDto>>> Benefits(CancellationToken cancellationToken)
    {
        if (!User.IsInRole("admin")) return Forbidden();
        return Ok(await CompanyItems(db.Set<CompanyBenefit>(), item => item.Id, item => item.CompanyId, item => item.Name, cancellationToken));
    }

    [HttpPost("benefits")]
    public async Task<ActionResult<AdminCompanyItemDto>> CreateBenefit(SaveCompanyItemRequest request, CancellationToken cancellationToken)
    {
        if (!User.IsInRole("admin")) return Forbidden();
        if (await FindCompany(request.CompanyId, cancellationToken) is not { } company) return MissingCompany();
        if (await db.Set<CompanyBenefit>().AnyAsync(item => item.CompanyId == company.Id && item.Name == request.Name.Trim(), cancellationToken))
            return Conflict(new { title = "Ky përfitim ekziston tashmë për këtë kompani." });
        var benefit = CompanyBenefit.Create(company.Id, request.Name);
        db.Add(benefit);
        await db.SaveChangesAsync(cancellationToken);
        return StatusCode(StatusCodes.Status201Created, new AdminCompanyItemDto(benefit.Id, company.Id, company.Name, benefit.Name));
    }

    [HttpPut("benefits/{id:int}")]
    public async Task<ActionResult<AdminCompanyItemDto>> UpdateBenefit(int id, SaveCompanyItemRequest request, CancellationToken cancellationToken)
    {
        if (!User.IsInRole("admin")) return Forbidden();
        var benefit = await db.Set<CompanyBenefit>().SingleOrDefaultAsync(item => item.Id == id, cancellationToken);
        if (benefit is null) return NotFound();
        if (await FindCompany(request.CompanyId, cancellationToken) is not { } company) return MissingCompany();
        if (await db.Set<CompanyBenefit>().AnyAsync(item => item.Id != id && item.CompanyId == company.Id && item.Name == request.Name.Trim(), cancellationToken))
            return Conflict(new { title = "Ky përfitim ekziston tashmë për këtë kompani." });
        benefit.Update(company.Id, request.Name);
        await db.SaveChangesAsync(cancellationToken);
        return Ok(new AdminCompanyItemDto(benefit.Id, company.Id, company.Name, benefit.Name));
    }

    [HttpDelete("benefits/{id:int}")]
    public Task<IActionResult> DeleteBenefit(int id, CancellationToken cancellationToken) =>
        Delete<CompanyBenefit>(item => item.Id == id, cancellationToken);

    [HttpGet("requirements")]
    public async Task<ActionResult<IReadOnlyList<AdminInternshipItemDto>>> Requirements(CancellationToken cancellationToken)
    {
        if (!User.IsInRole("admin")) return Forbidden();
        return Ok(await InternshipItems(db.Set<InternshipRequirement>(), item => item.Id, item => item.InternshipId, item => item.Text, cancellationToken));
    }

    [HttpPost("requirements")]
    public async Task<ActionResult<AdminInternshipItemDto>> CreateRequirement(SaveInternshipItemRequest request, CancellationToken cancellationToken)
    {
        if (!User.IsInRole("admin")) return Forbidden();
        if (await FindInternship(request.InternshipId, cancellationToken) is not { } internship) return MissingInternship();
        var requirement = InternshipRequirement.Create(internship.Id, request.Text);
        db.Add(requirement);
        await db.SaveChangesAsync(cancellationToken);
        return StatusCode(StatusCodes.Status201Created, new AdminInternshipItemDto(requirement.Id, internship.Id, internship.Title, internship.Company.Name, requirement.Text));
    }

    [HttpPut("requirements/{id:int}")]
    public async Task<ActionResult<AdminInternshipItemDto>> UpdateRequirement(int id, SaveInternshipItemRequest request, CancellationToken cancellationToken)
    {
        if (!User.IsInRole("admin")) return Forbidden();
        var requirement = await db.Set<InternshipRequirement>().SingleOrDefaultAsync(item => item.Id == id, cancellationToken);
        if (requirement is null) return NotFound();
        if (await FindInternship(request.InternshipId, cancellationToken) is not { } internship) return MissingInternship();
        requirement.Update(internship.Id, request.Text);
        await db.SaveChangesAsync(cancellationToken);
        return Ok(new AdminInternshipItemDto(requirement.Id, internship.Id, internship.Title, internship.Company.Name, requirement.Text));
    }

    [HttpDelete("requirements/{id:int}")]
    public Task<IActionResult> DeleteRequirement(int id, CancellationToken cancellationToken) =>
        Delete<InternshipRequirement>(item => item.Id == id, cancellationToken);

    [HttpGet("responsibilities")]
    public async Task<ActionResult<IReadOnlyList<AdminInternshipItemDto>>> Responsibilities(CancellationToken cancellationToken)
    {
        if (!User.IsInRole("admin")) return Forbidden();
        return Ok(await InternshipItems(db.Set<InternshipResponsibility>(), item => item.Id, item => item.InternshipId, item => item.Text, cancellationToken));
    }

    [HttpPost("responsibilities")]
    public async Task<ActionResult<AdminInternshipItemDto>> CreateResponsibility(SaveInternshipItemRequest request, CancellationToken cancellationToken)
    {
        if (!User.IsInRole("admin")) return Forbidden();
        if (await FindInternship(request.InternshipId, cancellationToken) is not { } internship) return MissingInternship();
        var responsibility = InternshipResponsibility.Create(internship.Id, request.Text);
        db.Add(responsibility);
        await db.SaveChangesAsync(cancellationToken);
        return StatusCode(StatusCodes.Status201Created, new AdminInternshipItemDto(responsibility.Id, internship.Id, internship.Title, internship.Company.Name, responsibility.Text));
    }

    [HttpPut("responsibilities/{id:int}")]
    public async Task<ActionResult<AdminInternshipItemDto>> UpdateResponsibility(int id, SaveInternshipItemRequest request, CancellationToken cancellationToken)
    {
        if (!User.IsInRole("admin")) return Forbidden();
        var responsibility = await db.Set<InternshipResponsibility>().SingleOrDefaultAsync(item => item.Id == id, cancellationToken);
        if (responsibility is null) return NotFound();
        if (await FindInternship(request.InternshipId, cancellationToken) is not { } internship) return MissingInternship();
        responsibility.Update(internship.Id, request.Text);
        await db.SaveChangesAsync(cancellationToken);
        return Ok(new AdminInternshipItemDto(responsibility.Id, internship.Id, internship.Title, internship.Company.Name, responsibility.Text));
    }

    [HttpDelete("responsibilities/{id:int}")]
    public Task<IActionResult> DeleteResponsibility(int id, CancellationToken cancellationToken) =>
        Delete<InternshipResponsibility>(item => item.Id == id, cancellationToken);

    [HttpGet("applications")]
    public async Task<ActionResult<IReadOnlyList<AdminApplicationDto>>> Applications(CancellationToken cancellationToken)
    {
        if (!User.IsInRole("admin")) return Forbidden();
        var rows = await (
            from application in db.StudentApplications.AsNoTracking()
            join internship in db.Internships.AsNoTracking() on application.InternshipId equals internship.Id
            join user in db.Users.AsNoTracking() on application.StudentUserId equals user.Id
            orderby application.SubmittedAt descending
            select new AdminApplicationDto(
                application.Id,
                user.Email,
                internship.Title,
                internship.Company.Name,
                application.Status,
                application.SubmittedAt,
                application.UpdatedAt))
            .ToListAsync(cancellationToken);
        return Ok(rows);
    }

    [HttpDelete("applications/{id}")]
    public Task<IActionResult> DeleteApplication(string id, CancellationToken cancellationToken) =>
        Delete<StudentApplication>(item => item.Id == id, cancellationToken);

    public sealed record AdminCompanyItemDto(int Id, string CompanyId, string CompanyName, string Name);

    public sealed record SaveCompanyItemRequest(string CompanyId, string Name);

    public sealed record AdminInternshipItemDto(int Id, string InternshipId, string InternshipTitle, string CompanyName, string Text);

    public sealed record SaveInternshipItemRequest(string InternshipId, string Text);

    public sealed record AdminApplicationDto(string Id, string StudentEmail, string InternshipTitle, string CompanyName,
        string Status, DateTimeOffset SubmittedAt, DateTimeOffset UpdatedAt);

    private ObjectResult Forbidden() => StatusCode(StatusCodes.Status403Forbidden, new { title = "Vetëm administratori ka qasje." });

    private BadRequestObjectResult MissingCompany() => BadRequest(new { title = "Zgjidh një kompani që ekziston." });

    private BadRequestObjectResult MissingInternship() => BadRequest(new { title = "Zgjidh një praktikë që ekziston." });

    private async Task<Company?> FindCompany(string? id, CancellationToken cancellationToken) =>
        string.IsNullOrWhiteSpace(id) ? null : await db.Companies.AsNoTracking().SingleOrDefaultAsync(company => company.Id == id.Trim(), cancellationToken);

    private async Task<Internship?> FindInternship(string? id, CancellationToken cancellationToken) =>
        string.IsNullOrWhiteSpace(id) ? null : await db.Internships.AsNoTracking().Include(internship => internship.Company)
            .SingleOrDefaultAsync(internship => internship.Id == id.Trim(), cancellationToken);

    private async Task<List<AdminCompanyItemDto>> CompanyItems<T>(
        IQueryable<T> items,
        Func<T, int> id,
        Func<T, string> companyId,
        Func<T, string> name,
        CancellationToken cancellationToken) where T : class
    {
        var rows = await items.AsNoTracking().ToListAsync(cancellationToken);
        var names = await db.Companies.AsNoTracking().ToDictionaryAsync(company => company.Id, company => company.Name, cancellationToken);
        return rows
            .Select(row => new AdminCompanyItemDto(id(row), companyId(row), names.GetValueOrDefault(companyId(row), companyId(row)), name(row)))
            .OrderBy(row => row.CompanyName).ThenBy(row => row.Name)
            .ToList();
    }

    private async Task<List<AdminInternshipItemDto>> InternshipItems<T>(
        IQueryable<T> items,
        Func<T, int> id,
        Func<T, string> internshipId,
        Func<T, string> text,
        CancellationToken cancellationToken) where T : class
    {
        var rows = await items.AsNoTracking().ToListAsync(cancellationToken);
        var internships = await db.Internships.AsNoTracking()
            .Select(internship => new { internship.Id, internship.Title, CompanyName = internship.Company.Name })
            .ToDictionaryAsync(internship => internship.Id, cancellationToken);
        return rows
            .Select(row =>
            {
                var internship = internships.GetValueOrDefault(internshipId(row));
                return new AdminInternshipItemDto(id(row), internshipId(row), internship?.Title ?? internshipId(row), internship?.CompanyName ?? string.Empty, text(row));
            })
            .OrderBy(row => row.CompanyName).ThenBy(row => row.InternshipTitle).ThenBy(row => row.Id)
            .ToList();
    }

    private async Task<IActionResult> Delete<T>(System.Linq.Expressions.Expression<Func<T, bool>> match, CancellationToken cancellationToken) where T : class
    {
        if (!User.IsInRole("admin")) return Forbidden();
        var entity = await db.Set<T>().SingleOrDefaultAsync(match, cancellationToken);
        if (entity is null) return NotFound();
        db.Set<T>().Remove(entity);
        await db.SaveChangesAsync(cancellationToken);
        return NoContent();
    }
}
