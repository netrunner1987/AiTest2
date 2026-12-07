namespace TenantHub.Api.Domain;

public sealed class TenantLocation
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public Tenant Tenant { get; set; } = null!;
    public string Address1 { get; set; } = "";
    public string Address2 { get; set; } = "";
    public string City { get; set; } = "";
    public string State { get; set; } = "";
    public string PostalCode { get; set; } = "";
    public string Country { get; set; } = "";
    public string County { get; set; } = "";
    public bool IsPrimary { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
}
