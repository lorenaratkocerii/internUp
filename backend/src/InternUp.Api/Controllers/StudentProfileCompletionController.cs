using System.Security.Claims;
using InternUp.Application.Ports.Inbound;
using InternUp.Application.Students;
using Microsoft.AspNetCore.Mvc;

namespace InternUp.Api.Controllers;

[ApiController]
[Route("api/student/profile-completion")]
[Produces("application/json")]
public sealed class StudentProfileCompletionController(IStudentProfileCompletionUseCases completion) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<StudentProfileCompletionDto>> Get(CancellationToken cancellationToken)
    {
        if (!User.IsInRole("student")) return StatusCode(StatusCodes.Status403Forbidden);
        if (!Guid.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId)) return Unauthorized();

        var result = await completion.GetCompletionAsync(userId, cancellationToken);
        return result is null ? NotFound() : Ok(result);
    }
}
