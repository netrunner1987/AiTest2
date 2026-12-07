using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using TenantHub.Api.Data;
using TenantHub.Api.Errors;
using TenantHub.Contracts;

namespace TenantHub.Api.Tenancy;

public sealed class TenantContextMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext http, ITenantContext tenantContext, AppDbContext db)
    {
        if (http.User.Identity?.IsAuthenticated == true && !http.User.IsInRole(AppRoles.PlatformAdmin))
        {
            var rawTenantId = http.User.FindFirstValue("tenant_id");
            if (!Guid.TryParse(rawTenantId, out var tenantId))
                throw new AppException(StatusCodes.Status401Unauthorized, "The access token is missing a tenant.");

            var tenant = await db.Tenants.AsNoTracking()
                .FirstOrDefaultAsync(item => item.Id == tenantId, http.RequestAborted);
            if (tenant is null || !tenant.IsActive)
                throw new AppException(StatusCodes.Status403Forbidden, "This tenant is inactive.");

            tenantContext.Set(tenant.Id, tenant.Slug);
        }

        await next(http);
    }
}
