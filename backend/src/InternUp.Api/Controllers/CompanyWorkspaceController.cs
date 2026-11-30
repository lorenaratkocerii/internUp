using System.Security.Claims;
using InternUp.Application.Companies.Dtos;
using InternUp.Application.Ports.Inbound;
using Microsoft.AspNetCore.Mvc;

namespace InternUp.Api.Controllers;

[ApiController]
[Route("api/company")]
[Produces("application/json")]
public sealed class CompanyWorkspaceController(ICompanyWorkspaceUseCases workspace) : ControllerBase
{
    [HttpGet("profile")]
    public Task<ActionResult<CompanyDto>> GetProfile(CancellationToken cancellationToken) =>
        Run((userId, email) => workspace.GetMyCompanyAsync(userId, email, cancellationToken));

    [HttpPut("profile")]
    public Task<ActionResult<CompanyDto>> UpdateProfile(UpdateCompanyProfileRequest request, CancellationToken cancellationToken) =>
        Run((userId, email) => workspace.UpdateMyCompanyAsync(userId, email, request, cancellationToken));

    [HttpGet("internships")]
    public Task<ActionResult<IReadOnlyList<InternshipDto>>> ListInternships(CancellationToken cancellationToken) =>
        Run((userId, email) => workspace.ListMyInternshipsAsync(userId, email, cancellationToken));

    [HttpPost("internships")]
    public async Task<ActionResult<InternshipDto>> CreateInternship(SaveInternshipRequest request, CancellationToken cancellationToken)
    {
        if (!TryGetCompanyUser(out var userId, out var email)) return Forbidden();
        return StatusCode(StatusCodes.Status201Created, await workspace.CreateInternshipAsync(userId, email, request, cancellationToken));
    }

    [HttpPut("internships/{id}")]
    public Task<ActionResult<InternshipDto>> SaveInternship(string id, SaveInternshipRequest request, CancellationToken cancellationToken) =>
        Run((userId, email) => workspace.SaveInternshipAsync(userId, email, id, request, cancellationToken));

    [HttpDelete("internships/{id}")]
    public async Task<IActionResult> DeleteInternship(string id, CancellationToken cancellationToken)
    {
        if (!TryGetCompanyUser(out var userId, out var email)) return Forbidden();
        await workspace.DeleteInternshipAsync(userId, email, id, cancellationToken);
        return NoContent();
    }

    [HttpGet("applications")]
    public Task<ActionResult<IReadOnlyList<CompanyApplicationDto>>> ListApplications(CancellationToken cancellationToken) =>
        Run((userId, email) => workspace.ListApplicationsAsync(userId, email, cancellationToken));

    [HttpPut("applications/{id}/decision")]
    public Task<ActionResult<CompanyApplicationDto>> Decide(string id, DecideApplicationRequest request, CancellationToken cancellationToken) =>
        Run((userId, email) => workspace.DecideApplicationAsync(userId, email, id, request, cancellationToken));

    private async Task<ActionResult<T>> Run<T>(Func<Guid, string, Task<T>> action)
    {
        if (!TryGetCompanyUser(out var userId, out var email)) return Forbidden();
        return Ok(await action(userId, email));
    }

    private bool TryGetCompanyUser(out Guid userId, out string email)
    {
        email = User.FindFirstValue(ClaimTypes.Email) ?? string.Empty;
        userId = Guid.Empty;
        return User.IsInRole("kompani")
            && Guid.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out userId)
            && !string.IsNullOrWhiteSpace(email);
    }

    private ObjectResult Forbidden() =>
        StatusCode(StatusCodes.Status403Forbidden, new { title = "Duhet të kyçesh si kompani për këtë veprim." });
}
