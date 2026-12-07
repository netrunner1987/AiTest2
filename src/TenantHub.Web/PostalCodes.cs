namespace TenantHub.Web;

public sealed record PostalPlace(string City, string StateCode, string County);

public static class PostalCodes
{
    private static readonly Lazy<IReadOnlyDictionary<string, PostalPlace[]>> ByZip = new(Load);

    public static IReadOnlyList<PostalPlace> Lookup(string? postal)
    {
        var zip = FirstFiveDigits(postal);
        if (zip.Length < 5)
            return [];

        return ByZip.Value.TryGetValue(zip, out var places) ? places : [];
    }

    private static string FirstFiveDigits(string? postal)
    {
        if (string.IsNullOrEmpty(postal))
            return "";

        Span<char> digits = stackalloc char[5];
        var count = 0;
        foreach (var ch in postal)
        {
            if (ch is < '0' or > '9')
                continue;

            digits[count++] = ch;
            if (count == 5)
                return new string(digits);
        }

        return "";
    }

    private static Dictionary<string, PostalPlace[]> Load()
    {
        var assembly = typeof(PostalCodes).Assembly;
        var name = assembly.GetManifestResourceNames()
            .FirstOrDefault(resource => resource.EndsWith("uszipplaces.txt", StringComparison.OrdinalIgnoreCase))
            ?? throw new InvalidOperationException("US ZIP place data is missing.");
        using var stream = assembly.GetManifestResourceStream(name)
            ?? throw new InvalidOperationException("US ZIP place data is missing.");
        using var reader = new StreamReader(stream);
        var grouped = new Dictionary<string, List<PostalPlace>>(StringComparer.Ordinal);
        while (reader.ReadLine() is { } line)
        {
            if (line.Length == 0 || line[0] == '#')
                continue;

            var parts = line.Split('\t');
            if (parts.Length < 4 || parts[0].Length != 5)
                continue;

            if (!grouped.TryGetValue(parts[0], out var list))
            {
                list = [];
                grouped[parts[0]] = list;
            }

            var place = new PostalPlace(parts[3], parts[1], parts[2]);
            if (list.Exists(existing =>
                existing.City.Equals(place.City, StringComparison.OrdinalIgnoreCase)
                && existing.County.Equals(place.County, StringComparison.OrdinalIgnoreCase)))
                continue;

            list.Add(place);
        }

        return grouped.ToDictionary(pair => pair.Key, pair => pair.Value.ToArray(), StringComparer.Ordinal);
    }
}
