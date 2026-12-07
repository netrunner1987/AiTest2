using System.Security.Claims;
using TenantHub.Api.Errors;

namespace TenantHub.Api.Auth;

public sealed record CurrentUser(Guid Id, string DisplayName, string Role, Guid? TenantId);

public static class CurrentUserReader
{
    public static CurrentUser Read(ClaimsPrincipal principal)
    {
        if (!Guid.TryParse(principal.FindFirstValue("sub"), out var userId))
            throw new AppException(StatusCodes.Status401Unauthorized, "The access token is missing a user id.");

        var role = principal.FindFirstValue("role");
        if (string.IsNullOrWhiteSpace(role))
            throw new AppException(StatusCodes.Status401Unauthorized, "The access token is missing a role.");

        var name = principal.FindFirstValue("name") ?? principal.FindFirstValue("email") ?? "User";
        Guid? tenantId = Guid.TryParse(principal.FindFirstValue("tenant_id"), out var parsed) ? parsed : null;
        return new CurrentUser(userId, name, role, tenantId);
    }
}
