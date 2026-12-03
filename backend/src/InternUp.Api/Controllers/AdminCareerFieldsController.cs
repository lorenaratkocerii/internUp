using InternUp.Application.CareerFields.Dtos;
using InternUp.Application.Ports.Inbound;
using Microsoft.AspNetCore.Mvc;

namespace InternUp.Api.Controllers;

[ApiController]
[Route("api/admin/fields")]
[Produces("application/json")]
public sealed class AdminCareerFieldsController(ICareerFieldUseCases fields) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<AdminCareerFieldDto>>> GetAll(CancellationToken cancellationToken)
    {
        if (!User.IsInRole("admin")) return StatusCode(StatusCodes.Status403Forbidden);
        return Ok(await fields.GetAllForAdminAsync(cancellationToken));
    }

    [HttpPost]
    public async Task<ActionResult<AdminCareerFieldDto>> Create(SaveCareerFieldRequest request, CancellationToken cancellationToken)
    {
        if (!User.IsInRole("admin")) return StatusCode(StatusCodes.Status403Forbidden);
        var field = await fields.CreateAsync(request, cancellationToken);
        return Created($"/api/admin/fields/{field.Id}", field);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<AdminCareerFieldDto>> Update(string id, SaveCareerFieldRequest request, CancellationToken cancellationToken)
    {
        if (!User.IsInRole("admin")) return StatusCode(StatusCodes.Status403Forbidden);
        return Ok(await fields.UpdateAsync(id, request, cancellationToken));
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id, CancellationToken cancellationToken)
    {
        if (!User.IsInRole("admin")) return StatusCode(StatusCodes.Status403Forbidden);
        await fields.DeactivateAsync(id, cancellationToken);
        return NoContent();
    }
}
