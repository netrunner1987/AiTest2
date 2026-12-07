using TenantHub.Contracts;

namespace TenantHub.Web;

public sealed record StateCode(string Code, string Name);

public static class UsStates
{
    public static IReadOnlyList<StateCode> All { get; } =
        UsStateCatalog.All
            .Select(state => new StateCode(state.Code, state.Name))
            .OrderBy(state => state.Name, StringComparer.OrdinalIgnoreCase)
            .ToArray();

    public static string Normalize(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return "";

        var trimmed = value.Trim();
        var match = All.FirstOrDefault(state =>
            state.Code.Equals(trimmed, StringComparison.OrdinalIgnoreCase)
            || state.Name.Equals(trimmed, StringComparison.OrdinalIgnoreCase));
        return match?.Code ?? trimmed;
    }
}
