namespace TenantHub.Api.Domain;

public sealed class GlobalLookup
{
    public int LookupId { get; set; }
    public string LookupCategory { get; set; } = "";
    public string LookupCode { get; set; } = "";
    public string DisplayName { get; set; } = "";
    public int SortOrder { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTimeOffset CreatedDate { get; set; }
    public DateTimeOffset ModifiedDate { get; set; }
}
