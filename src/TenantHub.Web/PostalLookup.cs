namespace TenantHub.Web;

public static class PostalLookup
{
    public static void Apply(
        string country,
        string postal,
        ref string city,
        ref string state,
        ref string county,
        out IReadOnlyList<PostalPlace> places,
        bool fill)
    {
        if (!IsUnitedStates(country))
        {
            places = [];
            return;
        }

        places = PostalCodes.Lookup(postal);
        if (!fill || places.Count == 0)
            return;

        var current = city.Trim();
        var match = places.FirstOrDefault(place => place.City.Equals(current, StringComparison.OrdinalIgnoreCase));
        if (match is not null)
        {
            state = match.StateCode;
            county = match.County;
            return;
        }

        var names = CityNames(places).ToArray();
        state = places[0].StateCode;
        if (names.Length == 1)
        {
            city = names[0];
            county = places[0].County;
            return;
        }

        county = places[0].County;
        city = "";
    }

    public static void SyncCity(IReadOnlyList<PostalPlace> places, string city, ref string state, ref string county)
    {
        var match = places.FirstOrDefault(place => place.City.Equals(city.Trim(), StringComparison.OrdinalIgnoreCase));
        if (match is null)
            return;

        state = match.StateCode;
        county = match.County;
    }

    public static IEnumerable<string> CityNames(IReadOnlyList<PostalPlace> places)
    {
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var place in places)
        {
            if (seen.Add(place.City))
                yield return place.City;
        }
    }

    private static bool IsUnitedStates(string country) =>
        string.IsNullOrWhiteSpace(country)
        || country.Trim().Equals(Countries.DefaultCode, StringComparison.OrdinalIgnoreCase);
}
