using System.ComponentModel.DataAnnotations;

namespace TenantHub.Contracts;

public sealed record LoginRequest(
    [param: Required, EmailAddress, StringLength(200)] string Email,
    [param: Required, StringLength(200)] string Password);

public sealed record LoginResponse(string AccessToken, DateTimeOffset ExpiresAt, UserProfile User);

public sealed record UserProfile(
    Guid Id,
    string Email,
    string DisplayName,
    string Role,
    TenantSummary? Tenant);

public sealed record TenantSummary(Guid Id, string Name, string Slug, bool IsActive);

public sealed record TenantListItem(
    Guid Id,
    string Name,
    string Slug,
    bool IsActive,
    int UserCount,
    DateTimeOffset CreatedAt);

public sealed record TenantDetail(
    Guid Id,
    string Name,
    string Slug,
    bool IsActive,
    DateTimeOffset CreatedAt,
    IReadOnlyList<UserListItem> Users,
    IReadOnlyList<TenantLocationDto> Locations);

public sealed record TenantLocationDto(
    Guid Id,
    string Address1,
    string Address2,
    string City,
    string State,
    string PostalCode,
    string Country,
    string County,
    bool IsPrimary,
    DateTimeOffset CreatedAt);

public sealed record SaveTenantLocationRequest(
    [param: StringLength(160)] string? Address1,
    [param: StringLength(160)] string? Address2,
    [param: StringLength(80)] string? City,
    [param: StringLength(40)] string? State,
    [param: StringLength(20)] string? PostalCode,
    [param: StringLength(80)] string? Country,
    [param: StringLength(80)] string? County,
    bool IsPrimary);

public sealed record CreateTenantRequest(
    [param: Required, StringLength(80, MinimumLength = 2)] string Name,
    [param: Required, StringLength(40, MinimumLength = 2)] string Slug,
    [param: Required, EmailAddress, StringLength(200)] string AdminEmail,
    [param: Required, StringLength(80, MinimumLength = 2)] string AdminDisplayName,
    [param: Required, StringLength(200, MinimumLength = 10)] string AdminPassword);

public sealed record UpdateTenantRequest(
    [param: Required, StringLength(80, MinimumLength = 2)] string Name,
    [param: Required, StringLength(40, MinimumLength = 2)] string Slug);

public sealed record UpdateStatusRequest(bool IsActive);

public sealed record ContactEmailDto(
    Guid EmailId,
    int EmailTypeLookupId,
    string EmailTypeName,
    string EmailAddress,
    bool IsActive);

public sealed record ContactPhoneDto(
    Guid PhoneId,
    int PhoneTypeLookupId,
    string PhoneTypeName,
    string AreaCode,
    string PhoneNumber,
    bool IsActive,
    string Extension = "");

public sealed record ContactEmailInput(
    Guid? EmailId,
    int EmailTypeLookupId,
    [param: Required, EmailAddress, StringLength(200)] string EmailAddress,
    bool IsActive);

public sealed record ContactPhoneInput(
    Guid? PhoneId,
    int PhoneTypeLookupId,
    [param: Required, StringLength(10, MinimumLength = 1)] string AreaCode,
    [param: Required, StringLength(30, MinimumLength = 1)] string PhoneNumber,
    bool IsActive,
    [param: StringLength(20)] string? Extension = null);

public sealed record LookupItem(
    int LookupId,
    string Category,
    string Code,
    string DisplayName);

public sealed record UserListItem(
    Guid Id,
    string Email,
    string DisplayName,
    string Role,
    bool IsActive,
    DateTimeOffset CreatedAt,
    IReadOnlyList<ContactEmailDto>? Emails = null,
    IReadOnlyList<ContactPhoneDto>? Phones = null,
    int? PrefixLookupId = null,
    string FirstName = "",
    string MiddleName = "",
    string LastName = "",
    int? SuffixLookupId = null,
    string Nickname = "",
    string Prefix = "",
    string Suffix = "",
    string FamilyName = "",
    string Address1 = "",
    string Address2 = "",
    string City = "",
    string State = "",
    string PostalCode = "",
    string Country = "",
    string County = "");

public sealed record CreateUserRequest(
    [param: Required, EmailAddress, StringLength(200)] string Email,
    [param: Required, StringLength(80, MinimumLength = 2)] string DisplayName,
    [param: Required, StringLength(200, MinimumLength = 10)] string Password,
    [param: Required, StringLength(40)] string Role,
    IReadOnlyList<ContactEmailInput>? Emails = null,
    IReadOnlyList<ContactPhoneInput>? Phones = null,
    int? PrefixLookupId = null,
    [param: StringLength(80)] string? FirstName = null,
    [param: StringLength(80)] string? MiddleName = null,
    [param: StringLength(80)] string? LastName = null,
    int? SuffixLookupId = null,
    [param: StringLength(80)] string? Nickname = null,
    [param: StringLength(80)] string? FamilyName = null,
    [param: StringLength(160)] string? Address1 = null,
    [param: StringLength(160)] string? Address2 = null,
    [param: StringLength(80)] string? City = null,
    [param: StringLength(40)] string? State = null,
    [param: StringLength(20)] string? PostalCode = null,
    [param: StringLength(80)] string? Country = null,
    [param: StringLength(80)] string? County = null);

public sealed record UpdateUserRequest(
    [param: Required, EmailAddress, StringLength(200)] string Email,
    [param: Required, StringLength(80, MinimumLength = 2)] string DisplayName,
    [param: StringLength(200)] string? Password,
    [param: Required, StringLength(40)] string Role,
    bool IsActive,
    IReadOnlyList<ContactEmailInput>? Emails = null,
    IReadOnlyList<ContactPhoneInput>? Phones = null,
    int? PrefixLookupId = null,
    [param: StringLength(80)] string? FirstName = null,
    [param: StringLength(80)] string? MiddleName = null,
    [param: StringLength(80)] string? LastName = null,
    int? SuffixLookupId = null,
    [param: StringLength(80)] string? Nickname = null,
    [param: StringLength(80)] string? FamilyName = null,
    [param: StringLength(160)] string? Address1 = null,
    [param: StringLength(160)] string? Address2 = null,
    [param: StringLength(80)] string? City = null,
    [param: StringLength(40)] string? State = null,
    [param: StringLength(20)] string? PostalCode = null,
    [param: StringLength(80)] string? Country = null,
    [param: StringLength(80)] string? County = null);

public sealed record NoteDto(
    Guid Id,
    string Title,
    string Body,
    string AuthorName,
    Guid AuthorId,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt);

public sealed record SaveNoteRequest(
    [param: Required, StringLength(120, MinimumLength = 1)] string Title,
    [param: Required, StringLength(8000, MinimumLength = 1)] string Body);

public sealed record DashboardDto(
    string TenantName,
    string TenantSlug,
    int NoteCount,
    int? UserCount,
    int ClientCount,
    int VendorCount);

public sealed record ClientListItem(
    Guid Id,
    string Name,
    bool IsActive,
    int JobCount,
    int ContactCount,
    DateTimeOffset CreatedAt,
    string Status = ClientStatuses.Active);

public sealed record ClientDetail(
    Guid Id,
    string Name,
    bool IsActive,
    DateTimeOffset CreatedAt,
    string Address1,
    string Address2,
    string City,
    string State,
    string PostalCode,
    string Country,
    string County,
    IReadOnlyList<JobDto> Jobs,
    IReadOnlyList<OrganizationPersonDto> Contacts,
    IReadOnlyList<string>? WorkStates = null,
    IReadOnlyList<string>? Industries = null,
    string Status = ClientStatuses.Active,
    string Alpha = "",
    string Phone = "",
    string Fax = "",
    string Email = "",
    string Website = "",
    bool CreditApproved = false,
    bool Temp = false,
    bool TempToHire = false,
    bool DirectHire = false,
    string Branch = "",
    string LogoContentType = "",
    string? LogoBase64 = null,
    Guid? ContactPersonId = null,
    string Color = "",
    string Notes = "");

public sealed record SaveClientRequest(
    [param: Required, StringLength(120, MinimumLength = 2)] string Name,
    bool IsActive,
    [param: StringLength(160)] string? Address1 = null,
    [param: StringLength(160)] string? Address2 = null,
    [param: StringLength(80)] string? City = null,
    [param: StringLength(40)] string? State = null,
    [param: StringLength(20)] string? PostalCode = null,
    [param: StringLength(80)] string? Country = null,
    [param: StringLength(80)] string? County = null,
    IReadOnlyList<string>? WorkStates = null,
    IReadOnlyList<string>? Industries = null,
    [param: StringLength(20)] string? Status = null,
    [param: StringLength(20)] string? Alpha = null,
    [param: StringLength(40)] string? Phone = null,
    [param: StringLength(40)] string? Fax = null,
    [param: StringLength(200)] string? Email = null,
    [param: StringLength(200)] string? Website = null,
    bool? CreditApproved = null,
    bool? Temp = null,
    bool? TempToHire = null,
    bool? DirectHire = null,
    [param: StringLength(40)] string? Branch = null,
    [param: StringLength(2_100_000)] string? LogoBase64 = null,
    bool RemoveLogo = false,
    Guid? ContactPersonId = null,
    [param: StringLength(7)] string? Color = null,
    [param: StringLength(8000)] string? Notes = null);

public sealed record VendorListItem(
    Guid Id,
    string Name,
    bool IsActive,
    int AdminCount,
    int ManagerCount,
    int RecruiterCount,
    DateTimeOffset CreatedAt);

public sealed record VendorDetail(
    Guid Id,
    string Name,
    bool IsActive,
    DateTimeOffset CreatedAt,
    IReadOnlyList<OrganizationPersonDto> Admins,
    IReadOnlyList<OrganizationPersonDto> Managers,
    IReadOnlyList<OrganizationPersonDto> Recruiters);

public sealed record SaveVendorRequest(
    [param: Required, StringLength(120, MinimumLength = 2)] string Name,
    bool IsActive);

public sealed record JobDto(
    Guid Id,
    Guid ClientId,
    string ClientName,
    string Title,
    string Description,
    string Status,
    DateTimeOffset CreatedAt,
    IReadOnlyList<AssignedContactDto> Contacts,
    string Industry = "",
    string City = "",
    string State = "",
    string Rate = "",
    string JobNumber = "",
    string Clearance = "",
    string Duration = "",
    int Openings = 1,
    string Education = "",
    string Experience = "",
    DateTimeOffset? PostedAt = null,
    IReadOnlyList<JobDetailItem>? Details = null,
    string ClientJobTitle = "",
    string ReqNumber = "",
    string CreateDate = "",
    int RemainingQuantity = 0,
    string DefaultPay = "",
    string Pay2 = "",
    int Sublimit = 0,
    Guid? ReportToContactId = null,
    string Positions = "",
    string MaxPay = "",
    string Markup = "",
    string ClientIndustry = "",
    string Major = "",
    string LocationCode = "",
    bool UsPerson = false,
    bool UsCitizen = false,
    bool BackgroundCheck = false,
    bool DrugScreen = false,
    bool OtExempt = false,
    bool NonBenefitted = false,
    bool TempOrPerm = false,
    string JobType = "",
    bool PostToWeb = false,
    IReadOnlyList<string>? Skills = null);

public sealed record JobDetailItem(string Label, string Value);

public sealed record AssignedContactDto(
    Guid ContactId,
    string FirstName,
    string LastName,
    string Title);

public sealed record AssignJobContactsRequest(
    IReadOnlyList<Guid>? ContactIds);

public sealed record SaveJobRequest(
    [param: Required, StringLength(160, MinimumLength = 2)] string Title,
    [param: StringLength(16000)] string? Description,
    [param: Required, StringLength(20)] string Status,
    [param: StringLength(20)] string? Industry = null,
    [param: StringLength(80)] string? City = null,
    [param: StringLength(40)] string? State = null,
    [param: StringLength(80)] string? Rate = null,
    [param: StringLength(20)] string? JobNumber = null,
    [param: StringLength(40)] string? Clearance = null,
    [param: StringLength(40)] string? Duration = null,
    [param: Range(0, 999)] int Openings = 1,
    [param: StringLength(40)] string? Education = null,
    [param: StringLength(40)] string? Experience = null,
    DateTimeOffset? PostedAt = null,
    [param: StringLength(160)] string? ClientJobTitle = null,
    [param: StringLength(40)] string? ReqNumber = null,
    [param: StringLength(20)] string? CreateDate = null,
    int? RemainingQuantity = null,
    [param: StringLength(40)] string? DefaultPay = null,
    [param: StringLength(40)] string? Pay2 = null,
    int? Sublimit = null,
    Guid? ReportToContactId = null,
    [param: StringLength(200)] string? Positions = null,
    [param: StringLength(40)] string? MaxPay = null,
    [param: StringLength(40)] string? Markup = null,
    [param: StringLength(20)] string? ClientIndustry = null,
    [param: StringLength(80)] string? Major = null,
    [param: StringLength(40)] string? LocationCode = null,
    bool? UsPerson = null,
    bool? UsCitizen = null,
    bool? BackgroundCheck = null,
    bool? DrugScreen = null,
    bool? OtExempt = null,
    bool? NonBenefitted = null,
    bool? TempOrPerm = null,
    [param: StringLength(40)] string? JobType = null,
    bool? PostToWeb = null,
    IReadOnlyList<string>? Skills = null);

public sealed record OrganizationPersonDto(
    Guid Id,
    Guid OrganizationId,
    string FirstName,
    string LastName,
    string Email,
    string Phone,
    string Title,
    bool IsActive,
    int? PrefixLookupId = null,
    string MiddleName = "",
    int? SuffixLookupId = null,
    string Nickname = "",
    string Prefix = "",
    string Suffix = "",
    string FamilyName = "",
    IReadOnlyList<ContactPhoneDto>? Phones = null);

public sealed record SaveOrganizationPersonRequest(
    [param: Required, StringLength(80, MinimumLength = 1)] string FirstName,
    [param: Required, StringLength(80, MinimumLength = 1)] string LastName,
    [param: StringLength(200)] string? Email,
    [param: StringLength(40)] string? Phone,
    [param: StringLength(80)] string? Title,
    bool IsActive,
    int? PrefixLookupId = null,
    [param: StringLength(80)] string? MiddleName = null,
    int? SuffixLookupId = null,
    [param: StringLength(80)] string? Nickname = null,
    [param: StringLength(80)] string? FamilyName = null,
    IReadOnlyList<ContactPhoneInput>? Phones = null);

public sealed record SaveVendorStaffRequest(
    [param: Required, StringLength(40)] string Role,
    [param: Required, StringLength(80, MinimumLength = 1)] string FirstName,
    [param: Required, StringLength(80, MinimumLength = 1)] string LastName,
    [param: StringLength(200)] string? Email,
    [param: StringLength(40)] string? Phone,
    [param: StringLength(80)] string? Title,
    bool IsActive);
