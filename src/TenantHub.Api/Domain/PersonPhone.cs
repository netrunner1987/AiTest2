namespace TenantHub.Api.Domain;

public sealed class PersonPhone
{
    public Guid PhoneId { get; set; }
    public Guid PersonId { get; set; }
    public Person Person { get; set; } = null!;
    public int PhoneTypeLookupId { get; set; }
    public GlobalLookup PhoneType { get; set; } = null!;
    public string AreaCode { get; set; } = "";
    public string PhoneNumber { get; set; } = "";
    public string Extension { get; set; } = "";
    public DateTimeOffset CreatedDate { get; set; }
    public bool IsActive { get; set; } = true;
}
