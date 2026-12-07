namespace TenantHub.Api.Domain;

public sealed class Client
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public Tenant Tenant { get; set; } = null!;
    public string Name { get; set; } = "";
    public bool IsActive { get; set; } = true;
    public string Status { get; set; } = "Active";
    public string Address1 { get; set; } = "";
    public string Address2 { get; set; } = "";
    public string City { get; set; } = "";
    public string State { get; set; } = "";
    public string PostalCode { get; set; } = "";
    public string Country { get; set; } = "";
    public string County { get; set; } = "";
    public string WorkStates { get; set; } = "";
    public string Industries { get; set; } = "";
    public string Alpha { get; set; } = "";
    public string Phone { get; set; } = "";
    public string Fax { get; set; } = "";
    public string Email { get; set; } = "";
    public string Website { get; set; } = "";
    public bool CreditApproved { get; set; }
    public bool Temp { get; set; }
    public bool TempToHire { get; set; }
    public bool DirectHire { get; set; }
    public string Branch { get; set; } = "";
    public Guid? ContactPersonId { get; set; }
    public string Color { get; set; } = "";
    public string Notes { get; set; } = "";
    public byte[]? Logo { get; set; }
    public string LogoContentType { get; set; } = "";
    public DateTimeOffset CreatedAt { get; set; }

    public ICollection<Job> Jobs { get; set; } = new List<Job>();
    public ICollection<ClientContact> Contacts { get; set; } = new List<ClientContact>();
}
