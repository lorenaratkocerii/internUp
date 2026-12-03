using InternUp.Application.CareerFields.Dtos;
using InternUp.Application.Ports.Inbound;
using Microsoft.AspNetCore.Mvc;

namespace InternUp.Api.Controllers;

[ApiController]
[Route("api/fields")]
[Produces("application/json")]
public sealed class CareerFieldsController(ICareerFieldUseCases fields) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<CareerFieldSummaryDto>>> List(CancellationToken cancellationToken) =>
        Ok(await fields.ListAsync(cancellationToken));

    [HttpGet("{id}")]
    public async Task<ActionResult<CareerFieldDetailDto>> GetById(string id, CancellationToken cancellationToken) =>
        Ok(await fields.GetAsync(id, cancellationToken));
}
