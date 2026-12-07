namespace TenantHub.Contracts;

public static class JobStatuses
{
    public const string Open = "Open";
    public const string OnHold = "OnHold";
    public const string Filled = "Filled";
    public const string Closed = "Closed";

    public static readonly IReadOnlyList<string> All = [Open, OnHold, Filled, Closed];

    public static bool IsKnown(string? status) =>
        status is Open or OnHold or Filled or Closed;

    public static string Label(string status) => status switch
    {
        OnHold => "On hold",
        Filled => "Filled",
        Closed => "Closed",
        _ => "Open"
    };
}
