namespace TenantHub.Api.Domain;

public sealed class JobContact
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public Tenant Tenant { get; set; } = null!;
    public Guid JobId { get; set; }
    public Job Job { get; set; } = null!;
    public Guid ClientContactId { get; set; }
    public ClientContact ClientContact { get; set; } = null!;
    public DateTimeOffset CreatedAt { get; set; }
}
