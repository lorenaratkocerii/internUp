using System.Security.Claims;
using InternUp.Application.Ports.Inbound;
using InternUp.Application.Universities.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace InternUp.Api.Controllers;

[ApiController]
[Route("api/universities")]
[Produces("application/json")]
public sealed class UniversitiesController(IUniversityUseCases universities) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<UniversityListDto>> Search(
        string? query,
        string? type,
        string? city,
        int? page,
        int? pageSize,
        CancellationToken cancellationToken) =>
        Ok(await universities.SearchAsync(query, type, city, page, pageSize, cancellationToken));

    [HttpGet("{id}")]
    public async Task<ActionResult<UniversityDto>> GetById(string id, CancellationToken cancellationToken) =>
        Ok(await universities.GetByIdAsync(id, cancellationToken));

    [HttpPost]
    public async Task<ActionResult<UniversityDto>> Create(SaveUniversityRequest request, CancellationToken cancellationToken)
    {
        if (!await CanManageAsync(request.Id, cancellationToken)) return StatusCode(StatusCodes.Status403Forbidden);
        return StatusCode(StatusCodes.Status201Created, await universities.CreateAsync(request, cancellationToken));
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<UniversityDto>> Update(string id, SaveUniversityRequest request, CancellationToken cancellationToken)
    {
        if (!await CanManageAsync(id, cancellationToken)) return StatusCode(StatusCodes.Status403Forbidden);
        return Ok(await universities.UpdateAsync(id, request, cancellationToken));
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id, CancellationToken cancellationToken)
    {
        if (!User.IsInRole("admin")) return StatusCode(StatusCodes.Status403Forbidden);
        await universities.DeleteAsync(id, cancellationToken);
        return NoContent();
    }

    private async Task<bool> CanManageAsync(string? universityId, CancellationToken cancellationToken)
    {
        if (User.IsInRole("admin")) return true;
        if (!User.IsInRole("universitet")) return false;
        if (!Guid.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId)) return false;
        var email = User.FindFirstValue(ClaimTypes.Email) ?? "";
        return await universities.CanRepresentativeManageAsync(universityId, userId, email, cancellationToken);
    }
}
