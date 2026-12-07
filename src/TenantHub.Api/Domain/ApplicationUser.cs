using Microsoft.AspNetCore.Identity;

namespace TenantHub.Api.Domain;

public sealed class ApplicationUser : IdentityUser<Guid>
{
    public Guid? TenantId { get; set; }
    public Tenant? Tenant { get; set; }
    public string DisplayName { get; set; } = "";
    public DateTimeOffset CreatedAt { get; set; }

    public bool IsActive => LockoutEnd is null || LockoutEnd <= DateTimeOffset.UtcNow;
}
