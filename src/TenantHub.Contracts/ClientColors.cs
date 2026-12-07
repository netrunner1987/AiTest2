namespace TenantHub.Contracts;

public static class ClientColors
{
    public static string? Canonical(string? value)
    {
        var trimmed = value?.Trim() ?? "";
        if (trimmed.Length == 0)
            return "";

        if (trimmed[0] == '#')
            trimmed = trimmed[1..];

        if (trimmed.Length is not (3 or 6) || !IsHex(trimmed))
            return null;

        if (trimmed.Length == 3)
            trimmed = string.Concat(trimmed.Select(ch => new string(char.ToUpperInvariant(ch), 2)));
        else
            trimmed = trimmed.ToUpperInvariant();

        return "#" + trimmed;
    }

    private static bool IsHex(string value)
    {
        foreach (var ch in value)
        {
            if (ch is not ((>= '0' and <= '9') or (>= 'a' and <= 'f') or (>= 'A' and <= 'F')))
                return false;
        }

        return true;
    }
}
