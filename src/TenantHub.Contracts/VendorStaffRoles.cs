namespace TenantHub.Contracts;

public static class VendorStaffRoles
{
    public const string VendorAdmin = "VendorAdmin";
    public const string VendorManager = "VendorManager";
    public const string Recruiter = "Recruiter";

    public static readonly IReadOnlyList<string> All = [VendorAdmin, VendorManager, Recruiter];

    public static bool IsKnown(string? role) =>
        role is VendorAdmin or VendorManager or Recruiter;

    public static string Label(string role) => role switch
    {
        VendorAdmin => "Vendor admin",
        VendorManager => "Vendor manager",
        Recruiter => "Recruiter",
        _ => role
    };
}
