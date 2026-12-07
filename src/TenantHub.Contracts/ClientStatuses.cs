namespace TenantHub.Contracts;

public static class ClientStatuses
{
    public const string Active = "Active";
    public const string Delete = "Delete";
    public const string DoNotService = "DO NOT SERVICE";
    public const string Inactive = "Inactive";
    public const string Prospect = "Prospect";

    public static readonly IReadOnlyList<string> All = [Active, Delete, DoNotService, Inactive, Prospect];

    public static string Resolve(string? status, bool isActive)
    {
        var match = All.FirstOrDefault(item => item.Equals(status?.Trim(), StringComparison.OrdinalIgnoreCase));
        if (match is not null)
            return match;

        if (string.IsNullOrWhiteSpace(status))
            return isActive ? Active : Inactive;

        return "";
    }

    public static bool CountsAsActive(string status) => status is Active or Prospect;
}
