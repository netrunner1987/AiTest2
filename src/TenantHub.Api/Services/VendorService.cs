using Microsoft.EntityFrameworkCore;
using TenantHub.Api.Data;
using TenantHub.Api.Domain;
using TenantHub.Api.Errors;
using TenantHub.Contracts;

namespace TenantHub.Api.Services;

public sealed class VendorService(AppDbContext db)
{
    public async Task<IReadOnlyList<VendorListItem>> ListAsync(CancellationToken cancellationToken)
    {
        return await db.Vendors.AsNoTracking()
            .OrderBy(vendor => vendor.Name)
            .Select(vendor => new VendorListItem(
                vendor.Id,
                vendor.Name,
                vendor.IsActive,
                vendor.Staff.Count(person => person.Role == VendorStaffRoles.VendorAdmin),
                vendor.Staff.Count(person => person.Role == VendorStaffRoles.VendorManager),
                vendor.Staff.Count(person => person.Role == VendorStaffRoles.Recruiter),
                vendor.CreatedAt))
            .ToListAsync(cancellationToken);
    }

    public async Task<VendorDetail> GetAsync(Guid id, CancellationToken cancellationToken)
    {
        var vendor = await db.Vendors.AsNoTracking()
            .Include(item => item.Staff)
            .FirstOrDefaultAsync(item => item.Id == id, cancellationToken)
            ?? throw new AppException(StatusCodes.Status404NotFound, "Vendor was not found.");
        return ToDetail(vendor);
    }

    public async Task<VendorDetail> CreateAsync(SaveVendorRequest request, CancellationToken cancellationToken)
    {
        var vendor = new Vendor
        {
            Name = request.Name.Trim(),
            IsActive = request.IsActive
        };
        db.Vendors.Add(vendor);
        await db.SaveChangesAsync(cancellationToken);
        return ToDetail(vendor);
    }

    public async Task<VendorDetail> UpdateAsync(Guid id, SaveVendorRequest request, CancellationToken cancellationToken)
    {
        var vendor = await db.Vendors
            .Include(item => item.Staff)
            .FirstOrDefaultAsync(item => item.Id == id, cancellationToken)
            ?? throw new AppException(StatusCodes.Status404NotFound, "Vendor was not found.");
        vendor.Name = request.Name.Trim();
        vendor.IsActive = request.IsActive;
        await db.SaveChangesAsync(cancellationToken);
        return ToDetail(vendor);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var vendor = await db.Vendors.FirstOrDefaultAsync(item => item.Id == id, cancellationToken)
            ?? throw new AppException(StatusCodes.Status404NotFound, "Vendor was not found.");
        db.Vendors.Remove(vendor);
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task<OrganizationPersonDto> GetStaffAsync(Guid id, CancellationToken cancellationToken)
    {
        var person = await db.VendorStaffMembers.AsNoTracking().FirstOrDefaultAsync(item => item.Id == id, cancellationToken)
            ?? throw new AppException(StatusCodes.Status404NotFound, "Vendor staff member was not found.");
        return ToPerson(person);
    }

    public async Task<OrganizationPersonDto> CreateStaffAsync(
        Guid vendorId,
        SaveVendorStaffRequest request,
        CancellationToken cancellationToken)
    {
        if (!VendorStaffRoles.IsKnown(request.Role))
            throw new AppException(StatusCodes.Status400BadRequest, "Vendor staff role must be vendor admin, vendor manager, or recruiter.");

        var vendor = await RequireVendorAsync(vendorId, cancellationToken);
        var person = new VendorStaff
        {
            VendorId = vendor.Id,
            Role = request.Role
        };
        Apply(person, OrganizationPersonRules.Normalize(AsPerson(request)));
        db.VendorStaffMembers.Add(person);
        await db.SaveChangesAsync(cancellationToken);
        return ToPerson(person);
    }

    public async Task<OrganizationPersonDto> UpdateStaffAsync(
        Guid id,
        SaveOrganizationPersonRequest request,
        CancellationToken cancellationToken)
    {
        var person = await db.VendorStaffMembers.FirstOrDefaultAsync(item => item.Id == id, cancellationToken)
            ?? throw new AppException(StatusCodes.Status404NotFound, "Vendor staff member was not found.");
        Apply(person, OrganizationPersonRules.Normalize(request));
        await db.SaveChangesAsync(cancellationToken);
        return ToPerson(person);
    }

    public async Task DeleteStaffAsync(Guid id, CancellationToken cancellationToken)
    {
        var person = await db.VendorStaffMembers.FirstOrDefaultAsync(item => item.Id == id, cancellationToken)
            ?? throw new AppException(StatusCodes.Status404NotFound, "Vendor staff member was not found.");
        db.VendorStaffMembers.Remove(person);
        await db.SaveChangesAsync(cancellationToken);
    }

    private async Task<Vendor> RequireVendorAsync(Guid vendorId, CancellationToken cancellationToken) =>
        await db.Vendors.FirstOrDefaultAsync(item => item.Id == vendorId, cancellationToken)
        ?? throw new AppException(StatusCodes.Status404NotFound, "Vendor was not found.");

    private static SaveOrganizationPersonRequest AsPerson(SaveVendorStaffRequest request) =>
        new(request.FirstName, request.LastName, request.Email, request.Phone, request.Title, request.IsActive);

    private static void Apply(VendorStaff person, OrganizationPersonValues values)
    {
        person.FirstName = values.FirstName;
        person.LastName = values.LastName;
        person.Email = values.Email;
        person.Phone = values.Phone;
        person.Title = values.Title;
        person.IsActive = values.IsActive;
    }

    private static VendorDetail ToDetail(Vendor vendor) =>
        new(
            vendor.Id,
            vendor.Name,
            vendor.IsActive,
            vendor.CreatedAt,
            People(vendor, VendorStaffRoles.VendorAdmin),
            People(vendor, VendorStaffRoles.VendorManager),
            People(vendor, VendorStaffRoles.Recruiter));

    private static IReadOnlyList<OrganizationPersonDto> People(Vendor vendor, string role) =>
        vendor.Staff
            .Where(person => person.Role == role)
            .OrderBy(person => person.LastName)
            .ThenBy(person => person.FirstName)
            .Select(ToPerson)
            .ToList();

    private static OrganizationPersonDto ToPerson(VendorStaff person) =>
        new(person.Id, person.VendorId, person.FirstName, person.LastName, person.Email, person.Phone, person.Title, person.IsActive);
}
