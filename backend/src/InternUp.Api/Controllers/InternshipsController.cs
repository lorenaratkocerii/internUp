using InternUp.Application.Companies.Dtos;
using InternUp.Application.Ports.Inbound;
using Microsoft.AspNetCore.Mvc;

namespace InternUp.Api.Controllers;

[ApiController]
[Route("api/internships")]
[Produces("application/json")]
public sealed class InternshipsController(ICompanyUseCases companies) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<InternshipDto>>> List(CancellationToken cancellationToken) =>
        Ok(await companies.ListInternshipsAsync(cancellationToken));

    [HttpGet("{id}")]
    public async Task<ActionResult<InternshipDto>> GetById(string id, CancellationToken cancellationToken) =>
        Ok(await companies.GetInternshipAsync(id, cancellationToken));
}
