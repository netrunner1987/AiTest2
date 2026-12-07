using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TenantHub.Api.Auth;
using TenantHub.Api.Data;
using TenantHub.Api.Domain;
using TenantHub.Api.Errors;
using TenantHub.Contracts;

namespace TenantHub.Api.Services;

public sealed class TenantService(AppDbContext db, UserManager<ApplicationUser> users, UserAdminService userAdmin)
{
    public async Task<IReadOnlyList<TenantListItem>> ListAsync(CancellationToken cancellationToken)
    {
        return await db.Tenants.AsNoTracking()
            .OrderBy(tenant => tenant.Name)
            .Select(tenant => new TenantListItem(
                tenant.Id,
                tenant.Name,
                tenant.Slug,
                tenant.IsActive,
                tenant.Users.Count(),
                tenant.CreatedAt))
            .ToListAsync(cancellationToken);
    }

    public async Task<TenantDetail> GetAsync(Guid id, CancellationToken cancellationToken)
    {
        var tenant = await db.Tenants.AsNoTracking().FirstOrDefaultAsync(item => item.Id == id, cancellationToken)
            ?? throw new AppException(StatusCodes.Status404NotFound, "Tenant was not found.");
        var people = await userAdmin.ListAsync(tenant.Id, cancellationToken);
        var locations = await ListLocationsAsync(tenant.Id, cancellationToken);
        return ToDetail(tenant, people, locations);
    }

    public async Task<TenantDetail> CreateAsync(CreateTenantRequest request, CancellationToken cancellationToken)
    {
        var slug = SlugRules.Normalize(request.Slug);
        if (!SlugRules.IsValid(slug))
            throw new AppException(StatusCodes.Status400BadRequest, "Use a slug of lowercase letters, numbers, and single hyphens.");

        var email = request.AdminEmail.Trim();
        if (await db.Tenants.AnyAsync(tenant => tenant.Slug == slug, cancellationToken))
            throw new AppException(StatusCodes.Status409Conflict, "That tenant slug is already in use.");
        if (await users.FindByEmailAsync(email) is not null)
            throw new AppException(StatusCodes.Status409Conflict, "That email is already in use.");

        var tenant = new Tenant
        {
            Id = Guid.CreateVersion7(),
            Name = request.Name.Trim(),
            Slug = slug,
            IsActive = true,
            CreatedAt = DateTimeOffset.UtcNow
        };

        var admin = new ApplicationUser
        {
            Id = Guid.CreateVersion7(),
            UserName = email,
            Email = email,
            EmailConfirmed = true,
            DisplayName = request.AdminDisplayName.Trim(),
            TenantId = tenant.Id,
            CreatedAt = DateTimeOffset.UtcNow,
            LockoutEnabled = true
        };

        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
        db.Tenants.Add(tenant);
        await db.SaveChangesAsync(cancellationToken);

        var created = await users.CreateAsync(admin, request.AdminPassword);
        if (!created.Succeeded)
        {
            await transaction.RollbackAsync(cancellationToken);
            throw IdentityErrors.ToException(created);
        }

        var roleResult = await users.AddToRoleAsync(admin, AppRoles.TenantAdmin);
        if (!roleResult.Succeeded)
        {
            await transaction.RollbackAsync(cancellationToken);
            throw IdentityErrors.ToException(roleResult);
        }

        await transaction.CommitAsync(cancellationToken);
        return ToDetail(tenant, [UserAdminItem(admin)], []);
    }

    public async Task SetStatusAsync(Guid id, bool isActive, CancellationToken cancellationToken)
    {
        var tenant = await db.Tenants.FirstOrDefaultAsync(item => item.Id == id, cancellationToken)
            ?? throw new AppException(StatusCodes.Status404NotFound, "Tenant was not found.");
        tenant.IsActive = isActive;
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task<TenantDetail> UpdateAsync(Guid id, UpdateTenantRequest request, CancellationToken cancellationToken)
    {
        var slug = SlugRules.Normalize(request.Slug);
        if (!SlugRules.IsValid(slug))
            throw new AppException(StatusCodes.Status400BadRequest, "Use a slug of lowercase letters, numbers, and single hyphens.");

        var tenant = await db.Tenants.FirstOrDefaultAsync(item => item.Id == id, cancellationToken)
            ?? throw new AppException(StatusCodes.Status404NotFound, "Tenant was not found.");
        if (await db.Tenants.AnyAsync(item => item.Id != id && item.Slug == slug, cancellationToken))
            throw new AppException(StatusCodes.Status409Conflict, "That tenant slug is already in use.");

        tenant.Name = request.Name.Trim();
        tenant.Slug = slug;
        await db.SaveChangesAsync(cancellationToken);
        var people = await userAdmin.ListAsync(tenant.Id, cancellationToken);
        var locations = await ListLocationsAsync(tenant.Id, cancellationToken);
        return ToDetail(tenant, people, locations);
    }

    public async Task<DashboardDto> GetDashboardAsync(CurrentUser current, CancellationToken cancellationToken)
    {
        if (current.TenantId is not Guid tenantId)
            throw new AppException(StatusCodes.Status403Forbidden, "A tenant is required.");

        var tenant = await db.Tenants.AsNoTracking().FirstOrDefaultAsync(item => item.Id == tenantId, cancellationToken)
            ?? throw new AppException(StatusCodes.Status404NotFound, "Tenant was not found.");

        var noteCount = await db.Notes.CountAsync(cancellationToken);
        var clientCount = await db.Clients.CountAsync(cancellationToken);
        var vendorCount = await db.Vendors.CountAsync(cancellationToken);
        int? userCount = current.Role == AppRoles.TenantAdmin
            ? await db.Users.CountAsync(user => user.TenantId == tenantId, cancellationToken)
            : null;

        return new DashboardDto(tenant.Name, tenant.Slug, noteCount, userCount, clientCount, vendorCount);
    }

    public async Task<TenantLocationDto> CreateLocationAsync(Guid tenantId, SaveTenantLocationRequest request, CancellationToken cancellationToken)
    {
        if (!await db.Tenants.AnyAsync(tenant => tenant.Id == tenantId, cancellationToken))
            throw new AppException(StatusCodes.Status404NotFound, "Tenant was not found.");

        var location = new TenantLocation { TenantId = tenantId };
        ApplyLocation(location, request);
        if (location.IsPrimary)
            await ClearPrimaryAsync(tenantId, except: null, cancellationToken);
        db.TenantLocations.Add(location);
        await db.SaveChangesAsync(cancellationToken);
        return ToLocation(location);
    }

    public async Task<TenantLocationDto> UpdateLocationAsync(Guid tenantId, Guid locationId, SaveTenantLocationRequest request, CancellationToken cancellationToken)
    {
        var location = await db.TenantLocations.FirstOrDefaultAsync(
            item => item.Id == locationId && item.TenantId == tenantId, cancellationToken)
            ?? throw new AppException(StatusCodes.Status404NotFound, "Location was not found.");
        ApplyLocation(location, request);
        if (location.IsPrimary)
            await ClearPrimaryAsync(tenantId, location.Id, cancellationToken);
        await db.SaveChangesAsync(cancellationToken);
        return ToLocation(location);
    }

    public async Task DeleteLocationAsync(Guid tenantId, Guid locationId, CancellationToken cancellationToken)
    {
        var location = await db.TenantLocations.FirstOrDefaultAsync(
            item => item.Id == locationId && item.TenantId == tenantId, cancellationToken)
            ?? throw new AppException(StatusCodes.Status404NotFound, "Location was not found.");
        db.TenantLocations.Remove(location);
        await db.SaveChangesAsync(cancellationToken);
    }

    private async Task<IReadOnlyList<TenantLocationDto>> ListLocationsAsync(Guid tenantId, CancellationToken cancellationToken)
    {
        var locations = await db.TenantLocations.AsNoTracking()
            .Where(location => location.TenantId == tenantId)
            .ToListAsync(cancellationToken);
        return locations
            .OrderByDescending(location => location.IsPrimary)
            .ThenBy(location => location.CreatedAt)
            .Select(ToLocation)
            .ToList();
    }

    private async Task ClearPrimaryAsync(Guid tenantId, Guid? except, CancellationToken cancellationToken)
    {
        var query = db.TenantLocations.Where(location => location.TenantId == tenantId && location.IsPrimary);
        if (except is Guid keep)
            query = query.Where(location => location.Id != keep);
        var current = await query.ToListAsync(cancellationToken);
        foreach (var location in current)
            location.IsPrimary = false;
    }

    private static void ApplyLocation(TenantLocation location, SaveTenantLocationRequest request)
    {
        location.Address1 = Clean(request.Address1);
        location.Address2 = Clean(request.Address2);
        location.City = Clean(request.City);
        location.State = Clean(request.State);
        location.PostalCode = Clean(request.PostalCode);
        location.Country = Clean(request.Country);
        location.County = Clean(request.County);
        location.IsPrimary = request.IsPrimary;
        if (location.Address1.Length == 0
            && location.Address2.Length == 0
            && location.City.Length == 0
            && location.State.Length == 0
            && location.PostalCode.Length == 0
            && location.Country.Length == 0
            && location.County.Length == 0)
            throw new AppException(StatusCodes.Status400BadRequest, "Enter at least one address field.");
    }

    private static string Clean(string? value) => value?.Trim() ?? "";

    private static TenantLocationDto ToLocation(TenantLocation location) =>
        new(
            location.Id,
            location.Address1,
            location.Address2,
            location.City,
            location.State,
            location.PostalCode,
            location.Country,
            location.County,
            location.IsPrimary,
            location.CreatedAt);

    private static TenantDetail ToDetail(
        Tenant tenant,
        IReadOnlyList<UserListItem> people,
        IReadOnlyList<TenantLocationDto> locations) =>
        new(tenant.Id, tenant.Name, tenant.Slug, tenant.IsActive, tenant.CreatedAt, people, locations);

    private static UserListItem UserAdminItem(ApplicationUser user) =>
        new(user.Id, user.Email ?? "", user.DisplayName, AppRoles.TenantAdmin, user.IsActive, user.CreatedAt);
}
