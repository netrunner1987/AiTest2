namespace TenantHub.Api.Domain;

public sealed class Person
{
    public Guid PersonId { get; set; }
    public Guid TenantId { get; set; }
    public Tenant Tenant { get; set; } = null!;
    public Guid UserId { get; set; }
    public ApplicationUser User { get; set; } = null!;
    public int? PrefixLookupId { get; set; }
    public GlobalLookup? Prefix { get; set; }
    public string FirstName { get; set; } = "";
    public string MiddleName { get; set; } = "";
    public string LastName { get; set; } = "";
    public int? SuffixLookupId { get; set; }
    public GlobalLookup? Suffix { get; set; }
    public string FamilyName { get; set; } = "";
    public string Nickname { get; set; } = "";
    public string Address1 { get; set; } = "";
    public string Address2 { get; set; } = "";
    public string City { get; set; } = "";
    public string State { get; set; } = "";
    public string PostalCode { get; set; } = "";
    public string Country { get; set; } = "";
    public string County { get; set; } = "";

    public ICollection<PersonEmail> Emails { get; set; } = new List<PersonEmail>();
    public ICollection<PersonPhone> Phones { get; set; } = new List<PersonPhone>();
}
