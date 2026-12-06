using InternUp.Application.Ports.Inbound;
using InternUp.Application.Universities.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace InternUp.Api.Controllers;

[ApiController]
[Route("api/admin/universities")]
[Produces("application/json")]
public sealed class AdminUniversitiesController(IUniversityUseCases universities) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<AdminUniversityDto>>> GetAll(CancellationToken cancellationToken)
    {
        if (!User.IsInRole("admin")) return StatusCode(StatusCodes.Status403Forbidden);
        return Ok(await universities.GetAllForAdminAsync(cancellationToken));
    }

    [HttpPost]
    public async Task<ActionResult<AdminUniversityDto>> Create(SaveAdminUniversityRequest request, CancellationToken cancellationToken)
    {
        if (!User.IsInRole("admin")) return StatusCode(StatusCodes.Status403Forbidden);
        var university = await universities.CreateForAdminAsync(request, cancellationToken);
        return Created($"/api/admin/universities/{university.Id}", university);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<AdminUniversityDto>> Update(string id, SaveAdminUniversityRequest request, CancellationToken cancellationToken)
    {
        if (!User.IsInRole("admin")) return StatusCode(StatusCodes.Status403Forbidden);
        return Ok(await universities.UpdateForAdminAsync(id, request, cancellationToken));
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id, CancellationToken cancellationToken)
    {
        if (!User.IsInRole("admin")) return StatusCode(StatusCodes.Status403Forbidden);
        await universities.DeleteForAdminAsync(id, cancellationToken);
        return NoContent();
    }
}
