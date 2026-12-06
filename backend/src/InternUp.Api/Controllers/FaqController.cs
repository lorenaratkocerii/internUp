using InternUp.Application.Faq.Dtos;
using InternUp.Application.Ports.Inbound;
using Microsoft.AspNetCore.Mvc;

namespace InternUp.Api.Controllers;

[ApiController]
[Route("api/faq")]
[Produces("application/json")]
public sealed class FaqController(IFaqUseCases faq) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<FaqItemDto>>> List(CancellationToken cancellationToken) =>
        Ok(await faq.ListAsync(cancellationToken));
}
