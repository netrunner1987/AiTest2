using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TenantHub.Api.Auth;
using TenantHub.Api.Errors;
using TenantHub.Api.Services;
using TenantHub.Contracts;

namespace TenantHub.Api.Controllers;

[ApiController]
[Route("api/tenants")]
public sealed class TenantsController(TenantService tenants, UserAdminService users) : ControllerBase
{
    [HttpGet]
    [Authorize(Roles = AppRoles.PlatformAdmin)]
    public async Task<ActionResult<IReadOnlyList<TenantListItem>>> List(CancellationToken cancellationToken) =>
        Ok(await tenants.ListAsync(cancellationToken));

    [HttpGet("{id:guid}")]
    [Authorize(Roles = AppRoles.PlatformAdmin + "," + AppRoles.TenantAdmin)]
    public async Task<ActionResult<TenantDetail>> Get(Guid id, CancellationToken cancellationToken)
    {
        EnsureCanEdit(id);
        return Ok(await tenants.GetAsync(id, cancellationToken));
    }

    [HttpPost]
    [Authorize(Roles = AppRoles.PlatformAdmin)]
    public async Task<ActionResult<TenantDetail>> Create(CreateTenantRequest request, CancellationToken cancellationToken)
    {
        var created = await tenants.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = AppRoles.PlatformAdmin + "," + AppRoles.TenantAdmin)]
    public async Task<ActionResult<TenantDetail>> Update(Guid id, UpdateTenantRequest request, CancellationToken cancellationToken)
    {
        EnsureCanEdit(id);
        return Ok(await tenants.UpdateAsync(id, request, cancellationToken));
    }

    [HttpPost("{id:guid}/status")]
    [Authorize(Roles = AppRoles.PlatformAdmin)]
    public async Task<IActionResult> SetStatus(Guid id, UpdateStatusRequest request, CancellationToken cancellationToken)
    {
        await tenants.SetStatusAsync(id, request.IsActive, cancellationToken);
        return NoContent();
    }

    [HttpPost("{id:guid}/locations")]
    [Authorize(Roles = AppRoles.PlatformAdmin + "," + AppRoles.TenantAdmin)]
    public async Task<ActionResult<TenantLocationDto>> CreateLocation(Guid id, SaveTenantLocationRequest request, CancellationToken cancellationToken)
    {
        EnsureCanEdit(id);
        var created = await tenants.CreateLocationAsync(id, request, cancellationToken);
        return Created($"/api/tenants/{id}/locations/{created.Id}", created);
    }

    [HttpPut("{id:guid}/locations/{locationId:guid}")]
    [Authorize(Roles = AppRoles.PlatformAdmin + "," + AppRoles.TenantAdmin)]
    public async Task<ActionResult<TenantLocationDto>> UpdateLocation(
        Guid id, Guid locationId, SaveTenantLocationRequest request, CancellationToken cancellationToken)
    {
        EnsureCanEdit(id);
        return Ok(await tenants.UpdateLocationAsync(id, locationId, request, cancellationToken));
    }

    [HttpDelete("{id:guid}/locations/{locationId:guid}")]
    [Authorize(Roles = AppRoles.PlatformAdmin + "," + AppRoles.TenantAdmin)]
    public async Task<IActionResult> DeleteLocation(Guid id, Guid locationId, CancellationToken cancellationToken)
    {
        EnsureCanEdit(id);
        await tenants.DeleteLocationAsync(id, locationId, cancellationToken);
        return NoContent();
    }

    [HttpPost("{id:guid}/users")]
    [Authorize(Roles = AppRoles.PlatformAdmin + "," + AppRoles.TenantAdmin)]
    public async Task<ActionResult<UserListItem>> CreateUser(Guid id, CreateUserRequest request, CancellationToken cancellationToken)
    {
        EnsureCanEdit(id);
        var created = await users.CreateAsync(id, request, cancellationToken);
        return Created($"/api/tenants/{id}/users/{created.Id}", created);
    }

    [HttpPut("{id:guid}/users/{userId:guid}")]
    [Authorize(Roles = AppRoles.PlatformAdmin + "," + AppRoles.TenantAdmin)]
    public async Task<ActionResult<UserListItem>> UpdateUser(Guid id, Guid userId, UpdateUserRequest request, CancellationToken cancellationToken)
    {
        EnsureCanEdit(id);
        var current = CurrentUserReader.Read(User);
        return Ok(await users.UpdateAsync(id, userId, request, current.Id, cancellationToken));
    }

    private void EnsureCanEdit(Guid id)
    {
        var current = CurrentUserReader.Read(User);
        if (current.Role == AppRoles.PlatformAdmin || current.TenantId == id)
            return;

        throw new AppException(StatusCodes.Status403Forbidden, "You can only edit your own tenant.");
    }
}
