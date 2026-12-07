using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using TenantHub.Api.Data;
using TenantHub.Api.Domain;
using TenantHub.Api.Errors;
using TenantHub.Contracts;

namespace TenantHub.Api.Services;

public sealed class AuthService(
    UserManager<ApplicationUser> users,
    SignInManager<ApplicationUser> signIn,
    AppDbContext db,
    IConfiguration configuration)
{
    public async Task<LoginResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken)
    {
        var email = request.Email.Trim();
        var user = await users.FindByEmailAsync(email);
        if (user is null)
            throw new AppException(StatusCodes.Status401Unauthorized, "Email or password is incorrect.");

        var check = await signIn.CheckPasswordSignInAsync(user, request.Password, lockoutOnFailure: true);
        if (check.IsLockedOut)
        {
            var message = user.LockoutEnd >= DateTimeOffset.UtcNow.AddYears(1)
                ? "This account is deactivated."
                : "Too many sign-in attempts. Try again later.";
            throw new AppException(StatusCodes.Status403Forbidden, message);
        }

        if (!check.Succeeded)
            throw new AppException(StatusCodes.Status401Unauthorized, "Email or password is incorrect.");

        Tenant? tenant = null;
        if (user.TenantId is Guid tenantId)
        {
            tenant = await db.Tenants.AsNoTracking().FirstOrDefaultAsync(item => item.Id == tenantId, cancellationToken);
            if (tenant is null || !tenant.IsActive)
                throw new AppException(StatusCodes.Status403Forbidden, "This tenant is inactive.");
        }

        var roles = await users.GetRolesAsync(user);
        var role = roles.SingleOrDefault();
        if (role is null)
            throw new AppException(StatusCodes.Status403Forbidden, "This account has no role.");
        if (role != AppRoles.PlatformAdmin && tenant is null)
            throw new AppException(StatusCodes.Status403Forbidden, "This account is not assigned to a tenant.");

        var expires = DateTimeOffset.UtcNow.AddHours(configuration.GetValue("Jwt:ExpiresHours", 8));
        var token = CreateToken(user, role, tenant, expires);
        return new LoginResponse(token, expires, ToProfile(user, role, tenant));
    }

    private string CreateToken(ApplicationUser user, string role, Tenant? tenant, DateTimeOffset expires)
    {
        var key = configuration["Jwt:Key"] ?? throw new InvalidOperationException("Jwt:Key is required.");
        var credentials = new SigningCredentials(
            new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),
            SecurityAlgorithms.HmacSha256);

        var claims = new List<Claim>
        {
            new("sub", user.Id.ToString()),
            new("email", user.Email ?? ""),
            new("name", user.DisplayName),
            new("role", role)
        };

        if (tenant is not null)
        {
            claims.Add(new Claim("tenant_id", tenant.Id.ToString()));
            claims.Add(new Claim("tenant_slug", tenant.Slug));
            claims.Add(new Claim("tenant_name", tenant.Name));
        }

        var token = new JwtSecurityToken(
            issuer: configuration["Jwt:Issuer"],
            audience: configuration["Jwt:Audience"],
            claims: claims,
            notBefore: DateTime.UtcNow,
            expires: expires.UtcDateTime,
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    internal static UserProfile ToProfile(ApplicationUser user, string role, Tenant? tenant) =>
        new(
            user.Id,
            user.Email ?? "",
            user.DisplayName,
            role,
            tenant is null ? null : new TenantSummary(tenant.Id, tenant.Name, tenant.Slug, tenant.IsActive));
}
