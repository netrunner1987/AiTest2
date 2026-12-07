namespace TenantHub.Contracts;

public static class ClientBranches
{
    public static readonly IReadOnlyList<string> All =
    [
        "El Segundo, CA",
        "Charleston SC",
        "Newport News, VA",
        "Dallas Tx"
    ];

    public static string? Canonical(string? branch)
    {
        var trimmed = branch?.Trim() ?? "";
        if (trimmed.Length == 0)
            return "";

        return All.FirstOrDefault(item => item.Equals(trimmed, StringComparison.OrdinalIgnoreCase));
    }
}
