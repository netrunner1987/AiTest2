using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TenantHub.Api.Auth;
using TenantHub.Api.Services;
using TenantHub.Contracts;

namespace TenantHub.Api.Controllers;

[ApiController]
[Authorize(Roles = AppRoles.TenantUsers)]
[Route("api/dashboard")]
public sealed class DashboardController(TenantService tenants) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<DashboardDto>> Get(CancellationToken cancellationToken) =>
        Ok(await tenants.GetDashboardAsync(CurrentUserReader.Read(User), cancellationToken));
}
