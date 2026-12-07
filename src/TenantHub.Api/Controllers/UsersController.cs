using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TenantHub.Api.Auth;
using TenantHub.Api.Errors;
using TenantHub.Api.Services;
using TenantHub.Contracts;

namespace TenantHub.Api.Controllers;

[ApiController]
[Authorize(Roles = AppRoles.TenantAdmin)]
[Route("api/users")]
public sealed class UsersController(UserAdminService users) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<UserListItem>>> List(CancellationToken cancellationToken)
    {
        var current = RequireTenant();
        return Ok(await users.ListAsync(current.TenantId!.Value, cancellationToken));
    }

    [HttpPost]
    public async Task<ActionResult<UserListItem>> Create(CreateUserRequest request, CancellationToken cancellationToken)
    {
        var current = RequireTenant();
        var created = await users.CreateAsync(current.TenantId!.Value, request, cancellationToken);
        return Created($"/api/users/{created.Id}", created);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<UserListItem>> Update(Guid id, UpdateUserRequest request, CancellationToken cancellationToken)
    {
        var current = RequireTenant();
        return Ok(await users.UpdateAsync(current.TenantId!.Value, id, request, current.Id, cancellationToken));
    }

    [HttpPost("{id:guid}/status")]
    public async Task<IActionResult> SetStatus(Guid id, UpdateStatusRequest request, CancellationToken cancellationToken)
    {
        var current = RequireTenant();
        await users.SetStatusAsync(current.TenantId!.Value, id, request.IsActive, current.Id, cancellationToken);
        return NoContent();
    }

    private CurrentUser RequireTenant()
    {
        var current = CurrentUserReader.Read(User);
        if (current.TenantId is null)
            throw new AppException(StatusCodes.Status403Forbidden, "A tenant is required.");
        return current;
    }
}
