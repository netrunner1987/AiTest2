using System.ComponentModel.DataAnnotations;
using TenantHub.Api.Errors;
using TenantHub.Contracts;

namespace TenantHub.Api.Services;

internal readonly record struct OrganizationPersonValues(
    string FirstName,
    string LastName,
    string Email,
    string Phone,
    string Title,
    bool IsActive,
    int? PrefixLookupId,
    string MiddleName,
    int? SuffixLookupId,
    string Nickname,
    string FamilyName);

internal static class OrganizationPersonRules
{
    public static OrganizationPersonValues Normalize(SaveOrganizationPersonRequest request)
    {
        var email = request.Email?.Trim() ?? "";
        if (email.Length > 0 && !new EmailAddressAttribute().IsValid(email))
            throw new AppException(StatusCodes.Status400BadRequest, "Enter a valid email address.");

        return new OrganizationPersonValues(
            request.FirstName.Trim(),
            request.LastName.Trim(),
            email,
            request.Phone?.Trim() ?? "",
            request.Title?.Trim() ?? "",
            request.IsActive,
            request.PrefixLookupId is > 0 ? request.PrefixLookupId : null,
            request.MiddleName?.Trim() ?? "",
            request.SuffixLookupId is > 0 ? request.SuffixLookupId : null,
            request.Nickname?.Trim() ?? "",
            request.FamilyName?.Trim() ?? "");
    }
}
