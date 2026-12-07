using TenantHub.Contracts;

namespace TenantHub.Web;

public static class PersonNames
{
    public static string Format(OrganizationPersonDto person) =>
        Format(person.Prefix, person.FirstName, person.MiddleName, person.LastName, person.Suffix, person.FamilyName, person.Nickname);

    public static string Format(
        string? prefix,
        string? firstName,
        string? middleName,
        string? lastName,
        string? suffix,
        string? familyName,
        string? nickname)
    {
        var parts = new[] { prefix, firstName, middleName, lastName, suffix, familyName }
            .Where(value => !string.IsNullOrWhiteSpace(value))
            .Select(value => value!.Trim());
        var name = string.Join(" ", parts);
        return string.IsNullOrWhiteSpace(nickname) ? name : $"{name} ({nickname.Trim()})";
    }
}
