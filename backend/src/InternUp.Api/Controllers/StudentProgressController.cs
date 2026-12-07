using System.Security.Claims;
using InternUp.Application.Ports.Inbound;
using InternUp.Application.Students;
using Microsoft.AspNetCore.Mvc;

namespace InternUp.Api.Controllers;

[ApiController]
[Route("api/student/progress")]
[Produces("application/json")]
public sealed class StudentProgressController(IStudentProgressUseCases progress) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<StudentProgressDto>> Get(CancellationToken cancellationToken)
    {
        if (!User.IsInRole("student")) return StatusCode(StatusCodes.Status403Forbidden);
        if (!Guid.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId)) return Unauthorized();

        var result = await progress.GetProgressAsync(userId, cancellationToken);
        return result is null ? NotFound() : Ok(result);
    }
}
