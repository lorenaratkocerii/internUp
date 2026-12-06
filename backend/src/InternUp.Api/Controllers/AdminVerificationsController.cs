using System.Security.Claims;
using InternUp.Application.Ports.Inbound;
using InternUp.Application.Verifications.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace InternUp.Api.Controllers;

[ApiController]
[Route("api/admin/verifications")]
[Produces("application/json")]
public sealed class AdminVerificationsController(IVerificationUseCases verifications) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<AdminVerificationDto>>> GetAll(CancellationToken cancellationToken)
    {
        if (!User.IsInRole("admin")) return StatusCode(StatusCodes.Status403Forbidden);
        return Ok(await verifications.GetAllForAdminAsync(cancellationToken));
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<AdminVerificationDto>> Decide(string id, AdminDecideVerificationRequest request, CancellationToken cancellationToken)
    {
        if (!User.IsInRole("admin")) return StatusCode(StatusCodes.Status403Forbidden);
        var adminEmail = User.FindFirstValue(ClaimTypes.Email) ?? "admin";
        return Ok(await verifications.DecideForAdminAsync(id, request, adminEmail, cancellationToken));
    }
}
