using InternUp.Application.Companies.Dtos;
using InternUp.Application.Ports.Inbound;
using Microsoft.AspNetCore.Mvc;

namespace InternUp.Api.Controllers;

[ApiController]
[Route("api/companies")]
[Produces("application/json")]
public sealed class CompaniesController(ICompanyUseCases companies) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<CompanyDto>>> List(CancellationToken cancellationToken) =>
        Ok(await companies.ListCompaniesAsync(cancellationToken));

    [HttpGet("{id}")]
    public async Task<ActionResult<CompanyDto>> GetById(string id, CancellationToken cancellationToken) =>
        Ok(await companies.GetCompanyAsync(id, cancellationToken));

    [HttpGet("{id}/internships")]
    public async Task<ActionResult<IReadOnlyList<InternshipDto>>> ListInternships(string id, CancellationToken cancellationToken) =>
        Ok(await companies.ListCompanyInternshipsAsync(id, cancellationToken));
}
