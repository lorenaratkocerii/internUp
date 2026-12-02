using InternUp.Application.Contact.Dtos;
using InternUp.Application.Ports.Inbound;
using Microsoft.AspNetCore.Mvc;

namespace InternUp.Api.Controllers;

[ApiController]
[Route("api/contact")]
[Produces("application/json")]
public sealed class ContactController(IContactUseCases contact) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<ContactMessageDto>> Send(SendContactMessageRequest request, CancellationToken cancellationToken) =>
        StatusCode(StatusCodes.Status201Created, await contact.SendAsync(request, cancellationToken));
}
