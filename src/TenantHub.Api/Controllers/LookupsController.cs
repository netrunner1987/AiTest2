using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TenantHub.Api.Data;
using TenantHub.Contracts;

namespace TenantHub.Api.Controllers;

[ApiController]
[Authorize(Roles = AppRoles.PlatformAdmin + "," + AppRoles.TenantUsers)]
[Route("api/lookups")]
public sealed class LookupsController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<LookupItem>>> List(CancellationToken cancellationToken)
    {
        var items = await db.GlobalLookups.AsNoTracking()
            .Where(item => item.IsActive)
            .OrderBy(item => item.LookupCategory)
            .ThenBy(item => item.SortOrder)
            .Select(item => new LookupItem(item.LookupId, item.LookupCategory, item.LookupCode, item.DisplayName))
            .ToListAsync(cancellationToken);
        return Ok(items);
    }
}
