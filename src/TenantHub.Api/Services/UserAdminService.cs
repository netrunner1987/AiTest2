using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TenantHub.Api.Data;
using TenantHub.Api.Domain;
using TenantHub.Api.Errors;
using TenantHub.Contracts;

namespace TenantHub.Api.Services;

public sealed class UserAdminService(AppDbContext db, UserManager<ApplicationUser> users)
{
    public async Task<IReadOnlyList<UserListItem>> ListAsync(Guid tenantId, CancellationToken cancellationToken)
    {
        var people = await db.Users.AsNoTracking()
            .Where(user => user.TenantId == tenantId)
            .OrderBy(user => user.DisplayName)
            .ToListAsync(cancellationToken);

        var contacts = await db.People.AsNoTracking()
            .Include(person => person.Prefix)
            .Include(person => person.Suffix)
            .Include(person => person.Emails).ThenInclude(email => email.EmailType)
            .Include(person => person.Phones).ThenInclude(phone => phone.PhoneType)
            .Where(person => person.TenantId == tenantId)
            .ToListAsync(cancellationToken);
        var byUser = contacts.ToDictionary(person => person.UserId);

        var items = new List<UserListItem>(people.Count);
        foreach (var person in people)
        {
            var roles = await users.GetRolesAsync(person);
            byUser.TryGetValue(person.Id, out var contact);
            items.Add(ToItem(person, roles.SingleOrDefault() ?? "", contact));
        }

        return items;
    }

    public async Task<UserListItem> CreateAsync(Guid tenantId, CreateUserRequest request, CancellationToken cancellationToken)
    {
        if (request.Role is not (AppRoles.TenantAdmin or AppRoles.Member))
            throw new AppException(StatusCodes.Status400BadRequest, "Role must be TenantAdmin or Member.");

        var tenant = await db.Tenants.AsNoTracking().FirstOrDefaultAsync(item => item.Id == tenantId, cancellationToken)
            ?? throw new AppException(StatusCodes.Status404NotFound, "Tenant was not found.");
        if (!tenant.IsActive)
            throw new AppException(StatusCodes.Status403Forbidden, "This tenant is inactive.");

        var email = request.Email.Trim();
        if (await users.FindByEmailAsync(email) is not null)
            throw new AppException(StatusCodes.Status409Conflict, "That email is already in use.");

        var user = new ApplicationUser
        {
            Id = Guid.CreateVersion7(),
            UserName = email,
            Email = email,
            EmailConfirmed = true,
            DisplayName = request.DisplayName.Trim(),
            TenantId = tenantId,
            CreatedAt = DateTimeOffset.UtcNow,
            LockoutEnabled = true
        };

        var created = await users.CreateAsync(user, request.Password);
        if (!created.Succeeded)
            throw IdentityErrors.ToException(created);

        var roleResult = await users.AddToRoleAsync(user, request.Role);
        if (!roleResult.Succeeded)
            throw IdentityErrors.ToException(roleResult);

        await SavePersonAsync(
            user,
            request.FirstName,
            request.MiddleName,
            request.LastName,
            request.PrefixLookupId,
            request.SuffixLookupId,
            request.Nickname,
            request.FamilyName,
            request.Address1,
            request.Address2,
            request.City,
            request.State,
            request.PostalCode,
            request.Country,
            request.County,
            request.Emails,
            request.Phones,
            cancellationToken);
        return await ReloadItemAsync(user, request.Role, cancellationToken);
    }

    public async Task SetStatusAsync(Guid tenantId, Guid userId, bool isActive, Guid actorId, CancellationToken cancellationToken)
    {
        var user = await db.Users.FirstOrDefaultAsync(item => item.Id == userId && item.TenantId == tenantId, cancellationToken)
            ?? throw new AppException(StatusCodes.Status404NotFound, "User was not found.");

        if (user.Id == actorId && !isActive)
            throw new AppException(StatusCodes.Status400BadRequest, "You cannot deactivate your own account.");

        if (!isActive && await users.IsInRoleAsync(user, AppRoles.TenantAdmin))
        {
            var activeAdmins = await CountActiveAdminsAsync(tenantId, cancellationToken);
            if (user.IsActive && activeAdmins <= 1)
                throw new AppException(StatusCodes.Status400BadRequest, "A tenant must keep at least one active tenant admin.");
        }

        await users.SetLockoutEnabledAsync(user, true);
        var result = await users.SetLockoutEndDateAsync(user, isActive ? null : DateTimeOffset.MaxValue);
        if (!result.Succeeded)
            throw IdentityErrors.ToException(result);
    }

    public async Task<UserListItem> UpdateAsync(
        Guid tenantId,
        Guid userId,
        UpdateUserRequest request,
        Guid actorId,
        CancellationToken cancellationToken)
    {
        if (request.Role is not (AppRoles.TenantAdmin or AppRoles.Member))
            throw new AppException(StatusCodes.Status400BadRequest, "Role must be TenantAdmin or Member.");

        var password = string.IsNullOrWhiteSpace(request.Password) ? null : request.Password;
        if (password is not null && password.Length < 10)
            throw new AppException(StatusCodes.Status400BadRequest, "Password must be at least 10 characters.");

        var user = await db.Users.FirstOrDefaultAsync(item => item.Id == userId && item.TenantId == tenantId, cancellationToken)
            ?? throw new AppException(StatusCodes.Status404NotFound, "User was not found.");

        var email = request.Email.Trim();
        var existing = await users.FindByEmailAsync(email);
        if (existing is not null && existing.Id != user.Id)
            throw new AppException(StatusCodes.Status409Conflict, "That email is already in use.");

        var keepsAdmin = request.Role == AppRoles.TenantAdmin && request.IsActive;
        if (user.IsActive && await users.IsInRoleAsync(user, AppRoles.TenantAdmin) && !keepsAdmin)
        {
            if (await CountActiveAdminsAsync(tenantId, cancellationToken) <= 1)
                throw new AppException(StatusCodes.Status400BadRequest, "A tenant must keep at least one active tenant admin.");
        }

        if (!string.Equals(user.Email, email, StringComparison.OrdinalIgnoreCase))
        {
            var emailResult = await users.SetEmailAsync(user, email);
            if (!emailResult.Succeeded)
                throw IdentityErrors.ToException(emailResult);
            var userNameResult = await users.SetUserNameAsync(user, email);
            if (!userNameResult.Succeeded)
                throw IdentityErrors.ToException(userNameResult);
        }

        user.DisplayName = request.DisplayName.Trim();
        var updated = await users.UpdateAsync(user);
        if (!updated.Succeeded)
            throw IdentityErrors.ToException(updated);

        var currentRoles = await users.GetRolesAsync(user);
        if (currentRoles.Count != 1 || currentRoles[0] != request.Role)
        {
            if (currentRoles.Count > 0)
            {
                var removed = await users.RemoveFromRolesAsync(user, currentRoles);
                if (!removed.Succeeded)
                    throw IdentityErrors.ToException(removed);
            }

            var added = await users.AddToRoleAsync(user, request.Role);
            if (!added.Succeeded)
                throw IdentityErrors.ToException(added);
        }

        if (password is not null)
        {
            var token = await users.GeneratePasswordResetTokenAsync(user);
            var reset = await users.ResetPasswordAsync(user, token, password);
            if (!reset.Succeeded)
                throw IdentityErrors.ToException(reset);
        }

        if (user.IsActive != request.IsActive)
            await SetStatusAsync(tenantId, userId, request.IsActive, actorId, cancellationToken);

        await SavePersonAsync(
            user,
            request.FirstName,
            request.MiddleName,
            request.LastName,
            request.PrefixLookupId,
            request.SuffixLookupId,
            request.Nickname,
            request.FamilyName,
            request.Address1,
            request.Address2,
            request.City,
            request.State,
            request.PostalCode,
            request.Country,
            request.County,
            request.Emails,
            request.Phones,
            cancellationToken);
        return await ReloadItemAsync(user, request.Role, cancellationToken);
    }

    private async Task SavePersonAsync(
        ApplicationUser user,
        string? firstName,
        string? middleName,
        string? lastName,
        int? prefixLookupId,
        int? suffixLookupId,
        string? nickname,
        string? familyName,
        string? address1,
        string? address2,
        string? city,
        string? state,
        string? postalCode,
        string? country,
        string? county,
        IReadOnlyList<ContactEmailInput>? emails,
        IReadOnlyList<ContactPhoneInput>? phones,
        CancellationToken cancellationToken)
    {
        var hasProfile = firstName is not null;
        if (!hasProfile && emails is null && phones is null)
            return;

        if (user.TenantId is not Guid tenantId)
            throw new AppException(StatusCodes.Status400BadRequest, "A tenant is required.");

        var person = await db.People
            .Include(item => item.Emails)
            .Include(item => item.Phones)
            .FirstOrDefaultAsync(item => item.UserId == user.Id, cancellationToken);

        var hasEmails = emails is { Count: > 0 };
        var hasPhones = phones is { Count: > 0 };
        if (person is null && !hasProfile && !hasEmails && !hasPhones)
            return;

        if (person is null)
        {
            person = new Person
            {
                TenantId = tenantId,
                UserId = user.Id,
                FirstName = user.DisplayName,
                MiddleName = "",
                LastName = "",
                FamilyName = "",
                Nickname = ""
            };
            db.People.Add(person);
        }
        else if (person.TenantId != tenantId)
        {
            throw new AppException(StatusCodes.Status403Forbidden, "You can only edit contacts in your tenant.");
        }

        if (hasProfile)
            await ApplyProfileAsync(person, firstName, middleName, lastName, prefixLookupId, suffixLookupId, nickname, familyName, address1, address2, city, state, postalCode, country, county, cancellationToken);
        if (emails is not null)
            await ReplaceEmailsAsync(person, emails, cancellationToken);
        if (phones is not null)
            await ReplacePhonesAsync(person, phones, cancellationToken);

        if (hasProfile)
        {
            user.DisplayName = await FormatDisplayNameAsync(person, cancellationToken);
            var renamed = await users.UpdateAsync(user);
            if (!renamed.Succeeded)
                throw IdentityErrors.ToException(renamed);
        }

        await db.SaveChangesAsync(cancellationToken);
    }

    private async Task ApplyProfileAsync(
        Person person,
        string? firstName,
        string? middleName,
        string? lastName,
        int? prefixLookupId,
        int? suffixLookupId,
        string? nickname,
        string? familyName,
        string? address1,
        string? address2,
        string? city,
        string? state,
        string? postalCode,
        string? country,
        string? county,
        CancellationToken cancellationToken)
    {
        var first = RequiredName(firstName, "Enter a first name.");
        var last = RequiredName(lastName, "Enter a last name.");
        var prefix = prefixLookupId is > 0 ? prefixLookupId : null;
        var suffix = suffixLookupId is > 0 ? suffixLookupId : null;
        if (prefix is int prefixId)
            await EnsureLookupsAsync([prefixId], LookupCategories.Prefix, "Choose a prefix.", cancellationToken);
        if (suffix is int suffixId)
            await EnsureLookupsAsync([suffixId], LookupCategories.Suffix, "Choose a suffix.", cancellationToken);

        person.PrefixLookupId = prefix;
        person.FirstName = first;
        person.MiddleName = Limited(middleName, 80, "Enter a shorter middle name.");
        person.LastName = last;
        person.SuffixLookupId = suffix;
        person.FamilyName = Limited(familyName, 80, "Enter a shorter family name.");
        person.Nickname = Limited(nickname, 80, "Enter a shorter nickname.");
        person.Address1 = Limited(address1, 160, "Enter a shorter address.");
        person.Address2 = Limited(address2, 160, "Enter a shorter address.");
        person.City = Limited(city, 80, "Enter a shorter city.");
        person.State = NormalizeState(state);
        person.PostalCode = Limited(postalCode, 20, "Enter a shorter postal code.");
        person.Country = NormalizeCountry(country);
        person.County = Limited(county, 80, "Enter a shorter county.");
    }

    private async Task<string> FormatDisplayNameAsync(Person person, CancellationToken cancellationToken)
    {
        var name = PersonName(
            await LookupNameAsync(person.PrefixLookupId, cancellationToken),
            person.FirstName,
            person.MiddleName,
            person.LastName,
            await LookupNameAsync(person.SuffixLookupId, cancellationToken),
            person.FamilyName,
            person.Nickname);
        if (name.Length > 80)
            name = name[..80].TrimEnd();
        if (name.Length < 2)
            throw new AppException(StatusCodes.Status400BadRequest, "Enter a first and last name.");
        return name;
    }

    private async Task<string> LookupNameAsync(int? lookupId, CancellationToken cancellationToken)
    {
        if (lookupId is not int id)
            return "";

        return await db.GlobalLookups.AsNoTracking()
            .Where(item => item.LookupId == id)
            .Select(item => item.DisplayName)
            .FirstOrDefaultAsync(cancellationToken) ?? "";
    }

    private static string PersonName(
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

    private static string RequiredName(string? value, string message)
    {
        var trimmed = value?.Trim() ?? "";
        if (trimmed.Length is < 1 or > 80)
            throw new AppException(StatusCodes.Status400BadRequest, message);
        return trimmed;
    }

    private static string Limited(string? value, int max, string message)
    {
        var trimmed = value?.Trim() ?? "";
        if (trimmed.Length > max)
            throw new AppException(StatusCodes.Status400BadRequest, message);
        return trimmed;
    }

    private static string NormalizeState(string? value)
    {
        var trimmed = value?.Trim() ?? "";
        if (trimmed.Length == 0)
            return "";

        var match = UsStateCatalog.All.FirstOrDefault(state =>
            state.Code.Equals(trimmed, StringComparison.OrdinalIgnoreCase)
            || state.Name.Equals(trimmed, StringComparison.OrdinalIgnoreCase));
        if (match is null)
            throw new AppException(StatusCodes.Status400BadRequest, "Choose a state.");
        return match.Code;
    }

    private static string NormalizeCountry(string? value)
    {
        var trimmed = value?.Trim() ?? "";
        if (trimmed.Length == 0)
            return "US";
        if (trimmed.Length > 80)
            throw new AppException(StatusCodes.Status400BadRequest, "Choose a country.");
        return trimmed.Length == 2 ? trimmed.ToUpperInvariant() : trimmed;
    }

    private async Task ReplaceEmailsAsync(Person person, IReadOnlyList<ContactEmailInput> inputs, CancellationToken cancellationToken)
    {
        if (inputs.Count > 8)
            throw new AppException(StatusCodes.Status400BadRequest, "A person can have at most 8 email addresses.");

        var ids = inputs.Where(item => item.EmailId is Guid).Select(item => item.EmailId!.Value).ToList();
        if (ids.Count != ids.Distinct().Count())
            throw new AppException(StatusCodes.Status400BadRequest, "Each email can only be saved once.");
        if (inputs.Any(item => item.EmailTypeLookupId <= 0))
            throw new AppException(StatusCodes.Status400BadRequest, "Choose an email type.");

        await EnsureLookupsAsync(inputs.Select(item => item.EmailTypeLookupId), LookupCategories.EmailType, "Choose an email type.", cancellationToken);

        var keep = new HashSet<Guid>();
        foreach (var input in inputs)
        {
            var address = input.EmailAddress.Trim();
            if (input.EmailId is Guid emailId)
            {
                var existing = person.Emails.FirstOrDefault(item => item.EmailId == emailId)
                    ?? throw new AppException(StatusCodes.Status400BadRequest, "That email does not belong to this person.");
                existing.EmailTypeLookupId = input.EmailTypeLookupId;
                existing.EmailAddress = address;
                existing.IsActive = input.IsActive;
                keep.Add(emailId);
            }
            else
            {
                person.Emails.Add(new PersonEmail
                {
                    EmailTypeLookupId = input.EmailTypeLookupId,
                    EmailAddress = address,
                    IsActive = input.IsActive
                });
            }
        }

        foreach (var email in person.Emails.Where(item => item.EmailId != Guid.Empty && !keep.Contains(item.EmailId)).ToList())
            db.Emails.Remove(email);
    }

    private async Task ReplacePhonesAsync(Person person, IReadOnlyList<ContactPhoneInput> inputs, CancellationToken cancellationToken)
    {
        if (inputs.Count > 8)
            throw new AppException(StatusCodes.Status400BadRequest, "A person can have at most 8 phone numbers.");

        var ids = inputs.Where(item => item.PhoneId is Guid).Select(item => item.PhoneId!.Value).ToList();
        if (ids.Count != ids.Distinct().Count())
            throw new AppException(StatusCodes.Status400BadRequest, "Each phone number can only be saved once.");
        if (inputs.Any(item => item.PhoneTypeLookupId <= 0))
            throw new AppException(StatusCodes.Status400BadRequest, "Choose a phone type.");

        await EnsureLookupsAsync(inputs.Select(item => item.PhoneTypeLookupId), LookupCategories.PhoneType, "Choose a phone type.", cancellationToken);

        var keep = new HashSet<Guid>();
        foreach (var input in inputs)
        {
            if (input.PhoneId is Guid phoneId)
            {
                var existing = person.Phones.FirstOrDefault(item => item.PhoneId == phoneId)
                    ?? throw new AppException(StatusCodes.Status400BadRequest, "That phone number does not belong to this person.");
                existing.PhoneTypeLookupId = input.PhoneTypeLookupId;
                existing.AreaCode = input.AreaCode.Trim();
                existing.PhoneNumber = input.PhoneNumber.Trim();
                existing.Extension = input.Extension?.Trim() ?? "";
                existing.IsActive = input.IsActive;
                keep.Add(phoneId);
            }
            else
            {
                person.Phones.Add(new PersonPhone
                {
                    PhoneTypeLookupId = input.PhoneTypeLookupId,
                    AreaCode = input.AreaCode.Trim(),
                    PhoneNumber = input.PhoneNumber.Trim(),
                    Extension = input.Extension?.Trim() ?? "",
                    IsActive = input.IsActive
                });
            }
        }

        foreach (var phone in person.Phones.Where(item => item.PhoneId != Guid.Empty && !keep.Contains(item.PhoneId)).ToList())
            db.Phones.Remove(phone);
    }

    private async Task EnsureLookupsAsync(
        IEnumerable<int> lookupIds,
        string category,
        string message,
        CancellationToken cancellationToken)
    {
        var ids = lookupIds.Distinct().ToList();
        if (ids.Count == 0)
            return;

        var found = await db.GlobalLookups.AsNoTracking()
            .CountAsync(item => ids.Contains(item.LookupId) && item.LookupCategory == category, cancellationToken);
        if (found != ids.Count)
            throw new AppException(StatusCodes.Status400BadRequest, message);
    }

    private async Task<UserListItem> ReloadItemAsync(ApplicationUser user, string role, CancellationToken cancellationToken)
    {
        var person = await db.People.AsNoTracking()
            .Include(item => item.Prefix)
            .Include(item => item.Suffix)
            .Include(item => item.Emails).ThenInclude(email => email.EmailType)
            .Include(item => item.Phones).ThenInclude(phone => phone.PhoneType)
            .FirstOrDefaultAsync(item => item.UserId == user.Id, cancellationToken);
        return ToItem(user, role, person);
    }

    private async Task<int> CountActiveAdminsAsync(Guid tenantId, CancellationToken cancellationToken)
    {
        var adminRoleId = await db.Roles
            .Where(role => role.Name == AppRoles.TenantAdmin)
            .Select(role => role.Id)
            .SingleAsync(cancellationToken);

        var admins = await (
            from user in db.Users.AsNoTracking()
            join userRole in db.UserRoles on user.Id equals userRole.UserId
            where user.TenantId == tenantId && userRole.RoleId == adminRoleId
            select user.LockoutEnd).ToListAsync(cancellationToken);

        var now = DateTimeOffset.UtcNow;
        return admins.Count(lockoutEnd => lockoutEnd is null || lockoutEnd <= now);
    }

    private static UserListItem ToItem(ApplicationUser user, string role, Person? person) =>
        new(
            user.Id,
            user.Email ?? "",
            user.DisplayName,
            role,
            user.IsActive,
            user.CreatedAt,
            MapEmails(person),
            MapPhones(person),
            person?.PrefixLookupId,
            person?.FirstName ?? "",
            person?.MiddleName ?? "",
            person?.LastName ?? "",
            person?.SuffixLookupId,
            person?.Nickname ?? "",
            person?.Prefix?.DisplayName ?? "",
            person?.Suffix?.DisplayName ?? "",
            person?.FamilyName ?? "",
            person?.Address1 ?? "",
            person?.Address2 ?? "",
            person?.City ?? "",
            person?.State ?? "",
            person?.PostalCode ?? "",
            person?.Country ?? "",
            person?.County ?? "");

    private static IReadOnlyList<ContactEmailDto> MapEmails(Person? person) =>
        person is null
            ? []
            : person.Emails
                .OrderBy(email => email.EmailType?.SortOrder ?? 0)
                .ThenBy(email => email.EmailAddress)
                .Select(email => new ContactEmailDto(
                    email.EmailId,
                    email.EmailTypeLookupId,
                    email.EmailType?.DisplayName ?? "",
                    email.EmailAddress,
                    email.IsActive))
                .ToList();

    private static IReadOnlyList<ContactPhoneDto> MapPhones(Person? person) =>
        person is null
            ? []
            : person.Phones
                .OrderBy(phone => phone.PhoneType?.SortOrder ?? 0)
                .ThenBy(phone => phone.AreaCode)
                .ThenBy(phone => phone.PhoneNumber)
                .Select(phone => new ContactPhoneDto(
                    phone.PhoneId,
                    phone.PhoneTypeLookupId,
                    phone.PhoneType?.DisplayName ?? "",
                    phone.AreaCode,
                    phone.PhoneNumber,
                    phone.IsActive,
                    phone.Extension))
                .ToList();
}
