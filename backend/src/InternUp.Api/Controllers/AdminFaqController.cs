using InternUp.Application.Faq.Dtos;
using InternUp.Application.Ports.Inbound;
using Microsoft.AspNetCore.Mvc;

namespace InternUp.Api.Controllers;

[ApiController]
[Route("api/admin/faq")]
[Produces("application/json")]
public sealed class AdminFaqController(IFaqUseCases faq) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<AdminFaqItemDto>>> GetAll(CancellationToken cancellationToken)
    {
        if (!User.IsInRole("admin")) return StatusCode(StatusCodes.Status403Forbidden);
        return Ok(await faq.GetAllForAdminAsync(cancellationToken));
    }

    [HttpPost]
    public async Task<ActionResult<AdminFaqItemDto>> Create(SaveFaqItemRequest request, CancellationToken cancellationToken)
    {
        if (!User.IsInRole("admin")) return StatusCode(StatusCodes.Status403Forbidden);
        var item = await faq.CreateAsync(request, cancellationToken);
        return Created($"/api/admin/faq/{item.Id}", item);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<AdminFaqItemDto>> Update(string id, SaveFaqItemRequest request, CancellationToken cancellationToken)
    {
        if (!User.IsInRole("admin")) return StatusCode(StatusCodes.Status403Forbidden);
        return Ok(await faq.UpdateAsync(id, request, cancellationToken));
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id, CancellationToken cancellationToken)
    {
        if (!User.IsInRole("admin")) return StatusCode(StatusCodes.Status403Forbidden);
        await faq.DeactivateAsync(id, cancellationToken);
        return NoContent();
    }
}
