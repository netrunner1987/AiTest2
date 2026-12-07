namespace TenantHub.Api.Tenancy;

public interface ITenantContext
{
    Guid? TenantId { get; }
    string? Slug { get; }
    void Set(Guid tenantId, string slug);
}

public sealed class TenantContext : ITenantContext
{
    public Guid? TenantId { get; private set; }
    public string? Slug { get; private set; }

    public void Set(Guid tenantId, string slug)
    {
        TenantId = tenantId;
        Slug = slug;
    }
}
