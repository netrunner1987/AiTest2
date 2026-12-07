using TenantHub.Contracts;

namespace TenantHub.Web.Components;

public sealed class EmailDraft
{
    public Guid? EmailId { get; set; }
    public int EmailTypeLookupId { get; set; }
    public string EmailAddress { get; set; } = "";
    public bool IsActive { get; set; } = true;
}

public sealed class PhoneDraft
{
    public Guid? PhoneId { get; set; }
    public int PhoneTypeLookupId { get; set; }
    public string AreaCode { get; set; } = "";
    public string PhoneNumber { get; set; } = "";
    public string Extension { get; set; } = "";
    public bool IsActive { get; set; } = true;
}

public static class ContactDrafts
{
    public static List<EmailDraft> FromEmails(IReadOnlyList<ContactEmailDto>? emails) =>
        emails?.Select(email => new EmailDraft
        {
            EmailId = email.EmailId,
            EmailTypeLookupId = email.EmailTypeLookupId,
            EmailAddress = email.EmailAddress,
            IsActive = email.IsActive
        }).ToList() ?? [];

    public static List<PhoneDraft> FromPhones(IReadOnlyList<ContactPhoneDto>? phones) =>
        phones?.Select(phone => new PhoneDraft
        {
            PhoneId = phone.PhoneId,
            PhoneTypeLookupId = phone.PhoneTypeLookupId,
            AreaCode = phone.AreaCode,
            PhoneNumber = phone.PhoneNumber,
            Extension = phone.Extension,
            IsActive = phone.IsActive
        }).ToList() ?? [];

    public static IReadOnlyList<ContactEmailInput> EmailInputs(IEnumerable<EmailDraft> emails) =>
        emails
            .Where(email => !string.IsNullOrWhiteSpace(email.EmailAddress))
            .Select(email => new ContactEmailInput(email.EmailId, email.EmailTypeLookupId, email.EmailAddress.Trim(), email.IsActive))
            .ToList();

    public static IReadOnlyList<ContactPhoneInput> PhoneInputs(IEnumerable<PhoneDraft> phones) =>
        phones
            .Where(phone => !string.IsNullOrWhiteSpace(phone.AreaCode) || !string.IsNullOrWhiteSpace(phone.PhoneNumber))
            .Select(phone => new ContactPhoneInput(
                phone.PhoneId,
                phone.PhoneTypeLookupId,
                phone.AreaCode.Trim(),
                phone.PhoneNumber.Trim(),
                phone.IsActive,
                phone.Extension.Trim()))
            .ToList();

    public static string PhoneSummary(IReadOnlyList<ContactPhoneDto>? phones)
    {
        if (phones is null || phones.Count == 0)
            return "\u2014";

        var active = phones.Where(phone => phone.IsActive).ToList();
        var shown = active.Count > 0 ? active : phones;
        return string.Join(", ", shown.Select(FormatPhone));
    }

    private static string FormatPhone(ContactPhoneDto phone)
    {
        var number = $"{phone.AreaCode} {phone.PhoneNumber}".Trim();
        return string.IsNullOrWhiteSpace(phone.Extension) ? number : $"{number} x{phone.Extension.Trim()}";
    }
}
