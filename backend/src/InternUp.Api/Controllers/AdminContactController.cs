using InternUp.Application.Contact.Dtos;
using InternUp.Application.Ports.Inbound;
using Microsoft.AspNetCore.Mvc;

namespace InternUp.Api.Controllers;

[ApiController]
[Route("api/admin/contact")]
[Produces("application/json")]
public sealed class AdminContactController(IContactUseCases contact) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ContactMessageDto>>> GetAll([FromQuery] bool unreadOnly, CancellationToken cancellationToken)
    {
        if (!User.IsInRole("admin")) return StatusCode(StatusCodes.Status403Forbidden);
        return Ok(await contact.GetAllAsync(unreadOnly, cancellationToken));
    }

    [HttpPut("{id}/read")]
    public async Task<ActionResult<ContactMessageDto>> MarkAsRead(string id, CancellationToken cancellationToken)
    {
        if (!User.IsInRole("admin")) return StatusCode(StatusCodes.Status403Forbidden);
        return Ok(await contact.MarkAsReadAsync(id, cancellationToken));
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id, CancellationToken cancellationToken)
    {
        if (!User.IsInRole("admin")) return StatusCode(StatusCodes.Status403Forbidden);
        await contact.DeleteAsync(id, cancellationToken);
        return NoContent();
    }
}
