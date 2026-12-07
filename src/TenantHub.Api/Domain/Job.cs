namespace TenantHub.Api.Domain;

public sealed class Job
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public Tenant Tenant { get; set; } = null!;
    public Guid ClientId { get; set; }
    public Client Client { get; set; } = null!;
    public string Title { get; set; } = "";
    public string ClientJobTitle { get; set; } = "";
    public string Description { get; set; } = "";
    public string Status { get; set; } = "";
    public string Industry { get; set; } = "";
    public string City { get; set; } = "";
    public string State { get; set; } = "";
    public string Rate { get; set; } = "";
    public string JobNumber { get; set; } = "";
    public string Clearance { get; set; } = "";
    public string Duration { get; set; } = "";
    public int Openings { get; set; } = 1;
    public int RemainingQuantity { get; set; }
    public int Sublimit { get; set; }
    public string Positions { get; set; } = "";
    public Guid? ReportToContactId { get; set; }
    public string ReqNumber { get; set; } = "";
    public string CreateDate { get; set; } = "";
    public string DefaultPay { get; set; } = "";
    public string Pay2 { get; set; } = "";
    public string MaxPay { get; set; } = "";
    public string Markup { get; set; } = "";
    public string ClientIndustry { get; set; } = "";
    public string Major { get; set; } = "";
    public string LocationCode { get; set; } = "";
    public bool UsPerson { get; set; }
    public bool UsCitizen { get; set; }
    public bool BackgroundCheck { get; set; }
    public bool DrugScreen { get; set; }
    public bool OtExempt { get; set; }
    public bool NonBenefitted { get; set; }
    public bool TempOrPerm { get; set; }
    public string JobType { get; set; } = "";
    public bool PostToWeb { get; set; }
    public string Skills { get; set; } = "";
    public string Education { get; set; } = "";
    public string Experience { get; set; } = "";
    public DateTimeOffset? PostedAt { get; set; }
    public string? Details { get; set; }
    public DateTimeOffset CreatedAt { get; set; }

    public ICollection<JobContact> Assignments { get; set; } = new List<JobContact>();
}
