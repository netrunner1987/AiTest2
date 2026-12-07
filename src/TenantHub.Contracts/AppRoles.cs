namespace TenantHub.Contracts;

public static class AppRoles
{
    public const string PlatformAdmin = "PlatformAdmin";
    public const string TenantAdmin = "TenantAdmin";
    public const string Member = "Member";

    public const string TenantUsers = TenantAdmin + "," + Member;
}
