using System.Text.RegularExpressions;

namespace TenantHub.Api.Data;

internal static partial class SlugRules
{
    public static string Normalize(string value) => value.Trim().ToLowerInvariant();

    public static bool IsValid(string slug) => slug.Length is >= 2 and <= 40 && Pattern().IsMatch(slug);

    [GeneratedRegex("^[a-z0-9]+(?:-[a-z0-9]+)*$", RegexOptions.CultureInvariant)]
    private static partial Regex Pattern();
}
