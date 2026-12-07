namespace TenantHub.Api.Domain;

public sealed class ClientContactPhone
{
    public Guid PhoneId { get; set; }
    public Guid ClientContactId { get; set; }
    public ClientContact ClientContact { get; set; } = null!;
    public Guid TenantId { get; set; }
    public Tenant Tenant { get; set; } = null!;
    public int PhoneTypeLookupId { get; set; }
    public GlobalLookup PhoneType { get; set; } = null!;
    public string AreaCode { get; set; } = "";
    public string PhoneNumber { get; set; } = "";
    public string Extension { get; set; } = "";
    public DateTimeOffset CreatedDate { get; set; }
    public bool IsActive { get; set; } = true;
}
