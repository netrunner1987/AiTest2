namespace TenantHub.Api.Domain;

public sealed class PersonEmail
{
    public Guid EmailId { get; set; }
    public Guid PersonId { get; set; }
    public Person Person { get; set; } = null!;
    public int EmailTypeLookupId { get; set; }
    public GlobalLookup EmailType { get; set; } = null!;
    public string EmailAddress { get; set; } = "";
    public DateTimeOffset CreatedDate { get; set; }
    public bool IsActive { get; set; } = true;
}
