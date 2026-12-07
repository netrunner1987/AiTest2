using Microsoft.AspNetCore.Identity;

namespace TenantHub.Api.Errors;

internal static class IdentityErrors
{
    public static AppException ToException(IdentityResult result)
    {
        var message = string.Join(" ", result.Errors.Select(error => error.Description));
        return new AppException(StatusCodes.Status400BadRequest, message);
    }
}
