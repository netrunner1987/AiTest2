namespace TenantHub.Api.Domain;

public sealed class Vendor
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public Tenant Tenant { get; set; } = null!;
    public string Name { get; set; } = "";
    public bool IsActive { get; set; } = true;
    public DateTimeOffset CreatedAt { get; set; }

    public ICollection<VendorStaff> Staff { get; set; } = new List<VendorStaff>();
}
