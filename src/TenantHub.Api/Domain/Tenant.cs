namespace TenantHub.Api.Domain;

public sealed class Tenant
{
    public Guid Id { get; set; }
    public string Name { get; set; } = "";
    public string Slug { get; set; } = "";
    public bool IsActive { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public ICollection<ApplicationUser> Users { get; set; } = new List<ApplicationUser>();
    public ICollection<TenantLocation> Locations { get; set; } = new List<TenantLocation>();
    public ICollection<Client> Clients { get; set; } = new List<Client>();
    public ICollection<Vendor> Vendors { get; set; } = new List<Vendor>();
}
