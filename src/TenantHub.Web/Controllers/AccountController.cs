using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Mvc;
using TenantHub.Contracts;
using TenantHub.Web.Api;

namespace TenantHub.Web.Controllers;

[AllowAnonymous]
[Route("account")]
public sealed class AccountController(
    TenantApiClient api,
    IDataProtectionProvider dataProtection,
    ILogger<AccountController> logger) : Controller
{
    public const string TokenPurpose = "TenantHub.Web.ApiToken.v1";
    public const string TokenCookie = "th_api";

    [HttpPost("login")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login([FromForm] LoginForm form, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(form.Email) || string.IsNullOrWhiteSpace(form.Password))
            return Redirect(LoginLocation("invalid", form.ReturnUrl));

        LoginResponse payload;
        try
        {
            payload = await api.LoginAsync(new LoginRequest(form.Email.Trim(), form.Password), cancellationToken);
        }
        catch (ApiException ex) when (ex.Status == StatusCodes.Status401Unauthorized)
        {
            return Redirect(LoginLocation("invalid", form.ReturnUrl));
        }
        catch (ApiException ex) when (ex.Status == StatusCodes.Status403Forbidden)
        {
            return Redirect(LoginLocation("blocked", form.ReturnUrl));
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            logger.LogWarning(ex, "The API could not be reached during sign-in.");
            return Redirect(LoginLocation("unavailable", form.ReturnUrl));
        }

        var lifetime = payload.ExpiresAt - DateTimeOffset.UtcNow;
        if (lifetime < TimeSpan.FromMinutes(1))
            lifetime = TimeSpan.FromMinutes(1);

        Response.Cookies.Append(
            TokenCookie,
            dataProtection.CreateProtector(TokenPurpose).Protect(payload.AccessToken),
            new CookieOptions
            {
                HttpOnly = true,
                Secure = Request.IsHttps,
                SameSite = SameSiteMode.Lax,
                IsEssential = true,
                MaxAge = lifetime,
                Path = "/"
            });

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, payload.User.Id.ToString()),
            new(ClaimTypes.Email, payload.User.Email),
            new(ClaimTypes.Name, payload.User.DisplayName),
            new(ClaimTypes.Role, payload.User.Role)
        };

        if (payload.User.Tenant is { } tenant)
        {
            claims.Add(new Claim("tenant_id", tenant.Id.ToString()));
            claims.Add(new Claim("tenant_slug", tenant.Slug));
            claims.Add(new Claim("tenant_name", tenant.Name));
        }

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme)),
            new AuthenticationProperties
            {
                IsPersistent = true,
                ExpiresUtc = payload.ExpiresAt
            });

        if (IsLocal(form.ReturnUrl))
            return Redirect(form.ReturnUrl!);

        return Redirect(payload.User.Role == AppRoles.PlatformAdmin ? "/platform/tenants" : "/home");
    }

    [HttpPost("logout")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        Response.Cookies.Delete(TokenCookie, new CookieOptions
        {
            Path = "/",
            Secure = Request.IsHttps,
            SameSite = SameSiteMode.Lax
        });
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return Redirect("/login");
    }

    private static string LoginLocation(string error, string? returnUrl)
    {
        var location = $"/login?error={error}";
        return IsLocal(returnUrl) ? $"{location}&returnUrl={Uri.EscapeDataString(returnUrl!)}" : location;
    }

    private static bool IsLocal(string? url) =>
        !string.IsNullOrEmpty(url)
        && url.StartsWith('/')
        && !url.StartsWith("//", StringComparison.Ordinal)
        && !url.Contains('\\', StringComparison.Ordinal);

    public sealed class LoginForm
    {
        public string Email { get; set; } = "";
        public string Password { get; set; } = "";
        public string? ReturnUrl { get; set; }
    }
}
