namespace TenantHub.Api.Domain;

public sealed class ClientContact
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public Tenant Tenant { get; set; } = null!;
    public Guid ClientId { get; set; }
    public Client Client { get; set; } = null!;
    public int? PrefixLookupId { get; set; }
    public GlobalLookup? Prefix { get; set; }
    public string FirstName { get; set; } = "";
    public string MiddleName { get; set; } = "";
    public string LastName { get; set; } = "";
    public int? SuffixLookupId { get; set; }
    public GlobalLookup? Suffix { get; set; }
    public string FamilyName { get; set; } = "";
    public string Nickname { get; set; } = "";
    public string Email { get; set; } = "";
    public string Phone { get; set; } = "";
    public string Title { get; set; } = "";
    public bool IsActive { get; set; } = true;
    public DateTimeOffset CreatedAt { get; set; }

    public ICollection<JobContact> JobAssignments { get; set; } = new List<JobContact>();
    public ICollection<ClientContactPhone> Phones { get; set; } = new List<ClientContactPhone>();
}
