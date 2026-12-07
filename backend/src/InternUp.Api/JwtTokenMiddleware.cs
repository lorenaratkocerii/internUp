using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using InternUp.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace InternUp.Api;

public sealed class JwtTokenMiddleware(RequestDelegate next, IConfiguration configuration)
{
    public async Task InvokeAsync(HttpContext context, InternUpDbContext db)
    {
        var header = context.Request.Headers.Authorization.ToString();
        if (header.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
        {
            var token = header[7..].Trim();
            var principal = TryValidate(token);
            if (principal is not null)
            {
                context.User = principal;
                if (principal.IsInRole("student") && Guid.TryParse(principal.FindFirstValue(ClaimTypes.NameIdentifier), out var studentId) &&
                    !await db.Users.AsNoTracking().AnyAsync(user => user.Id == studentId && user.IsActive, context.RequestAborted))
                {
                    context.Response.StatusCode = StatusCodes.Status403Forbidden;
                    return;
                }
            }
        }
        await next(context);
    }

    private ClaimsPrincipal? TryValidate(string token)
    {
        try
        {
            var parts = token.Split('.');
            if (parts.Length != 3) return null;
            using var header = JsonDocument.Parse(Decode(parts[0]));
            if (header.RootElement.GetProperty("alg").GetString() != "HS256") return null;
            var secret = configuration["Jwt:Secret"];
            if (string.IsNullOrWhiteSpace(secret)) return null;
            var unsigned = $"{parts[0]}.{parts[1]}";
            var expected = HMACSHA256.HashData(Encoding.UTF8.GetBytes(secret), Encoding.UTF8.GetBytes(unsigned));
            if (!CryptographicOperations.FixedTimeEquals(expected, Decode(parts[2]))) return null;

            using var payload = JsonDocument.Parse(Decode(parts[1]));
            var root = payload.RootElement;
            if (root.GetProperty("exp").GetInt64() <= DateTimeOffset.UtcNow.ToUnixTimeSeconds()) return null;
            if (root.GetProperty("iss").GetString() != (configuration["Jwt:Issuer"] ?? "InternUp")) return null;
            if (root.GetProperty("aud").GetString() != (configuration["Jwt:Audience"] ?? "InternUp.Client")) return null;

            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, root.GetProperty("sub").GetString() ?? ""),
                new(ClaimTypes.Email, root.GetProperty("email").GetString() ?? ""),
                new(ClaimTypes.Name, root.GetProperty("name").GetString() ?? ""),
                new(ClaimTypes.Role, root.GetProperty("role").GetString() ?? ""),
            };
            return new ClaimsPrincipal(new ClaimsIdentity(claims, "Bearer"));
        }
        catch (Exception exception) when (exception is FormatException or JsonException or KeyNotFoundException or InvalidOperationException)
        {
            return null;
        }
    }

    private static byte[] Decode(string segment)
    {
        var base64 = segment.Replace('-', '+').Replace('_', '/');
        base64 += (base64.Length % 4) switch { 2 => "==", 3 => "=", 0 => "", _ => throw new FormatException("JWT base64 segment is invalid.") };
        return Convert.FromBase64String(base64);
    }
}
