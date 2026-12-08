using System.Security.Claims;
using InternUp.Application.Ports.Inbound;
using InternUp.Application.Verifications.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace InternUp.Api.Controllers;

[ApiController]
[Route("api/verifications")]
[Produces("application/json")]
public sealed class VerificationsController(IVerificationUseCases verifications, IUniversityUseCases universities) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<VerificationListDto>> Search(
        string? universityId,
        string? studentEmail,
        string? status,
        int? page,
        int? pageSize,
        CancellationToken cancellationToken)
    {
        var scope = await ScopeAsync(cancellationToken);
        if (scope == null) return Unauthorized();
        if (scope.Denied) return StatusCode(StatusCodes.Status403Forbidden);

        var result = await verifications.SearchAsync(
            scope.UniversityId ?? universityId,
            scope.StudentEmail ?? studentEmail,
            scope.Status ?? status,
            page,
            pageSize,
            cancellationToken);
        return Ok(scope.OnlyBadge ? result with { Items = result.Items.Select(ToBadge).ToList() } : result);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<VerificationDto>> GetById(string id, CancellationToken cancellationToken)
    {
        var scope = await ScopeAsync(cancellationToken);
        if (scope == null) return Unauthorized();
        if (scope.Denied) return StatusCode(StatusCodes.Status403Forbidden);

        var verification = await verifications.GetByIdAsync(id, cancellationToken);
        if (!scope.CanSee(verification)) return NotFound();
        return Ok(scope.OnlyBadge ? ToBadge(verification) : verification);
    }

    [HttpPost]
    public async Task<ActionResult<VerificationDto>> Submit(SubmitVerificationRequest request, CancellationToken cancellationToken)
    {
        if (!User.IsInRole("student")) return User.Identity?.IsAuthenticated == true ? StatusCode(StatusCodes.Status403Forbidden) : Unauthorized();
        var email = User.FindFirstValue(ClaimTypes.Email);
        if (string.IsNullOrWhiteSpace(email)) return StatusCode(StatusCodes.Status403Forbidden);

        var name = string.IsNullOrWhiteSpace(request.Student?.Name) ? User.FindFirstValue(ClaimTypes.Name) : request.Student.Name;
        var ownRequest = request with { Student = new VerificationStudentDto(email, name) };
        return StatusCode(StatusCodes.Status201Created, await verifications.SubmitAsync(ownRequest, cancellationToken));
    }

    [HttpPut("{id}/decision")]
    public async Task<ActionResult<VerificationDto>> Decide(string id, DecideVerificationRequest request, CancellationToken cancellationToken)
    {
        if (User.Identity?.IsAuthenticated != true) return Unauthorized();
        if (!User.IsInRole("admin") && !User.IsInRole("universitet")) return StatusCode(StatusCodes.Status403Forbidden);

        var verification = await verifications.GetByIdAsync(id, cancellationToken);
        if (!User.IsInRole("admin"))
        {
            if (!Guid.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId)) return StatusCode(StatusCodes.Status403Forbidden);
            var email = User.FindFirstValue(ClaimTypes.Email) ?? "";
            if (!await universities.CanRepresentativeManageAsync(verification.UniversityId, userId, email, cancellationToken))
            {
                return StatusCode(StatusCodes.Status403Forbidden);
            }
        }

        var decidedBy = User.FindFirstValue(ClaimTypes.Email) ?? request.DecidedBy;
        return Ok(await verifications.DecideAsync(id, request with { DecidedBy = decidedBy }, cancellationToken));
    }

    private async Task<Scope?> ScopeAsync(CancellationToken cancellationToken)
    {
        if (User.Identity?.IsAuthenticated != true) return null;
        if (User.IsInRole("admin")) return new Scope();

        var email = User.FindFirstValue(ClaimTypes.Email)?.Trim().ToLowerInvariant();
        if (User.IsInRole("student"))
        {
            return string.IsNullOrWhiteSpace(email) ? new Scope { Denied = true } : new Scope { StudentEmail = email };
        }
        if (User.IsInRole("universitet"))
        {
            if (!Guid.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId)) return new Scope { Denied = true };
            var universityId = await universities.FindRepresentedUniversityIdAsync(userId, email ?? "", cancellationToken);
            return universityId == null ? new Scope { Denied = true } : new Scope { UniversityId = universityId };
        }
        if (User.IsInRole("kompani")) return new Scope { Status = "verified", OnlyBadge = true };

        return new Scope { Denied = true };
    }

    private static VerificationDto ToBadge(VerificationDto verification) => verification with
    {
        Student = new VerificationStudentDto(verification.Student.Email, null),
        StudentNumber = "",
        UniversityEmail = "",
        Faculty = "",
        Program = "",
        StudyYear = "",
        DecidedBy = "",
        Note = "",
    };

    private sealed class Scope
    {
        public bool Denied { get; init; }
        public string? UniversityId { get; init; }
        public string? StudentEmail { get; init; }
        public string? Status { get; init; }
        public bool OnlyBadge { get; init; }

        public bool CanSee(VerificationDto verification) =>
            (UniversityId == null || string.Equals(verification.UniversityId, UniversityId, StringComparison.OrdinalIgnoreCase))
            && (StudentEmail == null || string.Equals(verification.Student.Email, StudentEmail, StringComparison.OrdinalIgnoreCase))
            && (Status == null || verification.Status == Status);
    }
}
