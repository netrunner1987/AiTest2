using System.Net.Mail;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using TenantHub.Api.Data;
using TenantHub.Api.Domain;
using TenantHub.Api.Errors;
using TenantHub.Contracts;

namespace TenantHub.Api.Services;

public sealed class ClientService(AppDbContext db)
{
    public async Task<IReadOnlyList<ClientListItem>> ListAsync(CancellationToken cancellationToken)
    {
        var clients = await db.Clients.AsNoTracking()
            .OrderBy(client => client.Name)
            .Select(client => new ClientListItem(
                client.Id,
                client.Name,
                client.IsActive,
                client.Jobs.Count,
                client.Contacts.Count,
                client.CreatedAt,
                client.Status))
            .ToListAsync(cancellationToken);
        return clients;
    }

    public async Task<ClientDetail> GetAsync(Guid id, CancellationToken cancellationToken)
    {
        var client = await db.Clients.AsNoTracking()
            .Include(item => item.Jobs).ThenInclude(job => job.Assignments).ThenInclude(assignment => assignment.ClientContact)
            .Include(item => item.Contacts).ThenInclude(contact => contact.Prefix)
            .Include(item => item.Contacts).ThenInclude(contact => contact.Suffix)
            .Include(item => item.Contacts).ThenInclude(contact => contact.Phones).ThenInclude(phone => phone.PhoneType)
            .FirstOrDefaultAsync(item => item.Id == id, cancellationToken)
            ?? throw new AppException(StatusCodes.Status404NotFound, "Client was not found.");
        return ToDetail(client);
    }

    public async Task<ClientDetail> CreateAsync(SaveClientRequest request, CancellationToken cancellationToken)
    {
        var client = new Client();
        ApplyClient(client, request);
        db.Clients.Add(client);
        await db.SaveChangesAsync(cancellationToken);
        return ToDetail(client);
    }

    public async Task<ClientDetail> UpdateAsync(Guid id, SaveClientRequest request, CancellationToken cancellationToken)
    {
        var client = await db.Clients
            .Include(item => item.Jobs).ThenInclude(job => job.Assignments).ThenInclude(assignment => assignment.ClientContact)
            .Include(item => item.Contacts).ThenInclude(contact => contact.Prefix)
            .Include(item => item.Contacts).ThenInclude(contact => contact.Suffix)
            .Include(item => item.Contacts).ThenInclude(contact => contact.Phones).ThenInclude(phone => phone.PhoneType)
            .FirstOrDefaultAsync(item => item.Id == id, cancellationToken)
            ?? throw new AppException(StatusCodes.Status404NotFound, "Client was not found.");
        ApplyClient(client, request);
        await db.SaveChangesAsync(cancellationToken);
        return ToDetail(client);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var client = await db.Clients.FirstOrDefaultAsync(item => item.Id == id, cancellationToken)
            ?? throw new AppException(StatusCodes.Status404NotFound, "Client was not found.");
        db.Clients.Remove(client);
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<JobDto>> ListJobsAsync(
        string? query,
        string? industry,
        string? status,
        Guid? clientId,
        CancellationToken cancellationToken)
    {
        var jobs = await db.Jobs.AsNoTracking()
            .Include(item => item.Client)
            .Include(item => item.Assignments).ThenInclude(assignment => assignment.ClientContact)
            .ToListAsync(cancellationToken);

        IEnumerable<Job> filtered = jobs;
        if (clientId is Guid id)
            filtered = filtered.Where(job => job.ClientId == id);
        if (!string.IsNullOrWhiteSpace(industry))
            filtered = filtered.Where(job => job.Industry.Equals(industry.Trim(), StringComparison.OrdinalIgnoreCase));
        if (!string.IsNullOrWhiteSpace(status))
            filtered = filtered.Where(job => job.Status.Equals(status.Trim(), StringComparison.OrdinalIgnoreCase));
        if (!string.IsNullOrWhiteSpace(query))
        {
            var term = query.Trim();
            filtered = filtered.Where(job => MatchesJob(job, term));
        }

        return filtered
            .OrderBy(job => job.Title, StringComparer.OrdinalIgnoreCase)
            .ThenBy(job => job.JobNumber, StringComparer.OrdinalIgnoreCase)
            .Select(job => ToJob(job))
            .ToList();
    }

    public async Task<JobDto> GetJobAsync(Guid id, CancellationToken cancellationToken)
    {
        var job = await LoadJobAsync(id, tracking: false, cancellationToken);
        return ToJob(job);
    }

    public async Task<JobDto> CreateJobAsync(Guid clientId, SaveJobRequest request, CancellationToken cancellationToken)
    {
        var client = await db.Clients.FirstOrDefaultAsync(item => item.Id == clientId, cancellationToken)
            ?? throw new AppException(StatusCodes.Status404NotFound, "Client was not found.");
        var job = new Job { ClientId = client.Id };
        await ApplyJobAsync(job, request, cancellationToken);
        db.Jobs.Add(job);
        await db.SaveChangesAsync(cancellationToken);
        job.Client = client;
        return ToJob(job);
    }

    public async Task<JobDto> UpdateJobAsync(Guid id, SaveJobRequest request, CancellationToken cancellationToken)
    {
        var job = await LoadJobAsync(id, tracking: true, cancellationToken);
        await ApplyJobAsync(job, request, cancellationToken);
        await db.SaveChangesAsync(cancellationToken);
        return ToJob(job);
    }

    public async Task DeleteJobAsync(Guid id, CancellationToken cancellationToken)
    {
        var job = await db.Jobs.FirstOrDefaultAsync(item => item.Id == id, cancellationToken)
            ?? throw new AppException(StatusCodes.Status404NotFound, "Job was not found.");
        db.Jobs.Remove(job);
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task<JobDto> AssignContactsAsync(Guid jobId, AssignJobContactsRequest request, CancellationToken cancellationToken)
    {
        var job = await db.Jobs
            .Include(item => item.Assignments)
            .FirstOrDefaultAsync(item => item.Id == jobId, cancellationToken)
            ?? throw new AppException(StatusCodes.Status404NotFound, "Job was not found.");

        var ids = (request.ContactIds ?? [])
            .Where(id => id != Guid.Empty)
            .Distinct()
            .ToList();

        if (ids.Count > 0)
        {
            var matches = await db.ClientContacts
                .Where(contact => ids.Contains(contact.Id) && contact.ClientId == job.ClientId)
                .Select(contact => contact.Id)
                .ToListAsync(cancellationToken);
            if (matches.Count != ids.Count)
                throw new AppException(StatusCodes.Status400BadRequest, "Assign only contacts from this client.");
        }

        var keep = ids.ToHashSet();
        foreach (var assignment in job.Assignments.Where(item => !keep.Contains(item.ClientContactId)).ToList())
            db.JobContacts.Remove(assignment);

        var existing = job.Assignments.Select(item => item.ClientContactId).ToHashSet();
        foreach (var contactId in ids.Where(id => !existing.Contains(id)))
        {
            db.JobContacts.Add(new JobContact
            {
                JobId = job.Id,
                ClientContactId = contactId
            });
        }

        await db.SaveChangesAsync(cancellationToken);
        return await GetJobAsync(job.Id, cancellationToken);
    }

    public async Task<OrganizationPersonDto> GetContactAsync(Guid id, CancellationToken cancellationToken)
    {
        var contact = await db.ClientContacts.AsNoTracking()
            .Include(item => item.Prefix)
            .Include(item => item.Suffix)
            .Include(item => item.Phones).ThenInclude(phone => phone.PhoneType)
            .FirstOrDefaultAsync(item => item.Id == id, cancellationToken)
            ?? throw new AppException(StatusCodes.Status404NotFound, "Client contact was not found.");
        return ToPerson(contact);
    }

    public async Task<OrganizationPersonDto> CreateContactAsync(
        Guid clientId,
        SaveOrganizationPersonRequest request,
        CancellationToken cancellationToken)
    {
        var client = await db.Clients.FirstOrDefaultAsync(item => item.Id == clientId, cancellationToken)
            ?? throw new AppException(StatusCodes.Status404NotFound, "Client was not found.");
        var values = OrganizationPersonRules.Normalize(request);
        await EnsureNameLookupsAsync(values, cancellationToken);
        var contact = new ClientContact { ClientId = client.Id };
        Apply(contact, values);
        await ApplyPhonesAsync(contact, request.Phones, cancellationToken);
        db.ClientContacts.Add(contact);
        await db.SaveChangesAsync(cancellationToken);
        return await GetContactAsync(contact.Id, cancellationToken);
    }

    public async Task<OrganizationPersonDto> UpdateContactAsync(
        Guid id,
        SaveOrganizationPersonRequest request,
        CancellationToken cancellationToken)
    {
        var contact = await db.ClientContacts
            .Include(item => item.Phones)
            .FirstOrDefaultAsync(item => item.Id == id, cancellationToken)
            ?? throw new AppException(StatusCodes.Status404NotFound, "Client contact was not found.");
        var values = OrganizationPersonRules.Normalize(request);
        await EnsureNameLookupsAsync(values, cancellationToken);
        Apply(contact, values);
        await ApplyPhonesAsync(contact, request.Phones, cancellationToken);
        await db.SaveChangesAsync(cancellationToken);
        return await GetContactAsync(contact.Id, cancellationToken);
    }

    public async Task DeleteContactAsync(Guid id, CancellationToken cancellationToken)
    {
        var contact = await db.ClientContacts.FirstOrDefaultAsync(item => item.Id == id, cancellationToken)
            ?? throw new AppException(StatusCodes.Status404NotFound, "Client contact was not found.");
        var owners = await db.Clients.Where(item => item.ContactPersonId == contact.Id).ToListAsync(cancellationToken);
        foreach (var owner in owners)
            owner.ContactPersonId = null;
        var reports = await db.Jobs.Where(job => job.ReportToContactId == contact.Id).ToListAsync(cancellationToken);
        foreach (var job in reports)
            job.ReportToContactId = null;
        db.ClientContacts.Remove(contact);
        await db.SaveChangesAsync(cancellationToken);
    }

    private async Task<Job> LoadJobAsync(Guid id, bool tracking, CancellationToken cancellationToken)
    {
        var query = tracking ? db.Jobs : db.Jobs.AsNoTracking();
        return await query
            .Include(item => item.Client)
            .Include(item => item.Assignments).ThenInclude(assignment => assignment.ClientContact)
            .FirstOrDefaultAsync(item => item.Id == id, cancellationToken)
            ?? throw new AppException(StatusCodes.Status404NotFound, "Job was not found.");
    }

    private static string RequireStatus(string status)
    {
        if (!JobStatuses.IsKnown(status))
            throw new AppException(StatusCodes.Status400BadRequest, "Job status must be Open, On hold, Filled, or Closed.");
        return status;
    }

    private async Task ApplyJobAsync(Job job, SaveJobRequest request, CancellationToken cancellationToken)
    {
        if (request.Openings is < 0 or > 999)
            throw new AppException(StatusCodes.Status400BadRequest, "Openings must be between 0 and 999.");
        if (request.RemainingQuantity is < 0 or > 999)
            throw new AppException(StatusCodes.Status400BadRequest, "Remaining quantity must be between 0 and 999.");
        if (request.Sublimit is < 0 or > 999)
            throw new AppException(StatusCodes.Status400BadRequest, "Sublimit must be between 0 and 999.");

        var industry = MatchCode(request.Industry, WorkIndustries.All.Select(item => item.Code), "Choose an industry.");
        var state = NormalizeState(request.State);
        var clearance = MatchCode(request.Clearance, JobClearances.All, "Choose a clearance.");
        var education = MatchCode(request.Education, JobEducation.All, "Choose an education level.");
        var jobNumber = request.JobNumber?.Trim() ?? "";
        await EnsureJobNumberAsync(job.Id == Guid.Empty ? null : job.Id, jobNumber, cancellationToken);

        job.Title = request.Title.Trim();
        if (request.ClientJobTitle is not null || job.Id == Guid.Empty)
            job.ClientJobTitle = request.ClientJobTitle?.Trim() ?? "";
        job.Description = request.Description?.Trim() ?? "";
        job.Status = RequireStatus(request.Status);
        job.Industry = industry;
        job.City = request.City?.Trim() ?? "";
        job.State = state;
        job.Rate = request.Rate?.Trim() ?? "";
        job.JobNumber = jobNumber;
        job.Clearance = clearance;
        job.Duration = request.Duration?.Trim() ?? "";
        job.Openings = request.Openings;
        if (request.ReqNumber is not null || job.Id == Guid.Empty)
            job.ReqNumber = request.ReqNumber?.Trim() ?? "";
        if (request.CreateDate is not null || job.Id == Guid.Empty)
            job.CreateDate = request.CreateDate?.Trim() ?? "";
        if (request.RemainingQuantity is int remaining)
            job.RemainingQuantity = remaining;
        else if (job.Id == Guid.Empty)
            job.RemainingQuantity = request.Openings;
        if (request.Sublimit is int sublimit)
            job.Sublimit = sublimit;
        else if (job.Id == Guid.Empty)
            job.Sublimit = 0;
        if (request.Positions is not null || job.Id == Guid.Empty)
            job.Positions = CanonicalPositions(request.Positions);
        if (request.ReportToContactId is Guid reportTo)
        {
            if (reportTo == Guid.Empty)
                job.ReportToContactId = null;
            else if (await db.ClientContacts.AnyAsync(
                contact => contact.Id == reportTo && contact.ClientId == job.ClientId, cancellationToken))
                job.ReportToContactId = reportTo;
            else
                throw new AppException(StatusCodes.Status400BadRequest, "Choose a report-to contact.");
        }
        else if (job.Id == Guid.Empty)
            job.ReportToContactId = null;
        if (request.DefaultPay is not null || job.Id == Guid.Empty)
            job.DefaultPay = request.DefaultPay?.Trim() ?? "";
        if (request.Pay2 is not null || job.Id == Guid.Empty)
            job.Pay2 = request.Pay2?.Trim() ?? "";
        if (request.MaxPay is not null || job.Id == Guid.Empty)
            job.MaxPay = request.MaxPay?.Trim() ?? "";
        if (request.Markup is not null || job.Id == Guid.Empty)
            job.Markup = request.Markup?.Trim() ?? "";
        if (request.ClientIndustry is not null || job.Id == Guid.Empty)
            job.ClientIndustry = MatchCode(request.ClientIndustry, ClientIndustries.All.Select(item => item.Code), "Choose a client industry.");
        if (request.Major is not null || job.Id == Guid.Empty)
            job.Major = request.Major?.Trim() ?? "";
        if (request.LocationCode is not null || job.Id == Guid.Empty)
            job.LocationCode = request.LocationCode?.Trim() ?? "";
        job.UsPerson = request.UsPerson ?? (job.Id == Guid.Empty ? false : job.UsPerson);
        job.UsCitizen = request.UsCitizen ?? (job.Id == Guid.Empty ? false : job.UsCitizen);
        job.BackgroundCheck = request.BackgroundCheck ?? (job.Id == Guid.Empty ? false : job.BackgroundCheck);
        job.DrugScreen = request.DrugScreen ?? (job.Id == Guid.Empty ? false : job.DrugScreen);
        job.OtExempt = request.OtExempt ?? (job.Id == Guid.Empty ? false : job.OtExempt);
        job.NonBenefitted = request.NonBenefitted ?? (job.Id == Guid.Empty ? false : job.NonBenefitted);
        job.TempOrPerm = request.TempOrPerm ?? (job.Id == Guid.Empty ? false : job.TempOrPerm);
        if (request.JobType is not null || job.Id == Guid.Empty)
            job.JobType = MatchCode(request.JobType, JobTypes.All, "Choose a job type.");
        job.PostToWeb = request.PostToWeb ?? (job.Id == Guid.Empty ? false : job.PostToWeb);
        if (request.Skills is not null || job.Id == Guid.Empty)
            job.Skills = CanonicalSkills(request.Skills);
        job.Education = education;
        job.Experience = request.Experience?.Trim() ?? "";
        if (request.PostedAt is DateTimeOffset posted)
            job.PostedAt = posted;
        else if (job.PostedAt is null)
            job.PostedAt = DateTimeOffset.UtcNow;
    }

    private async Task EnsureJobNumberAsync(Guid? jobId, string jobNumber, CancellationToken cancellationToken)
    {
        if (jobNumber.Length == 0)
            return;

        var taken = jobId is Guid current
            ? await db.Jobs.AnyAsync(job => job.JobNumber == jobNumber && job.Id != current, cancellationToken)
            : await db.Jobs.AnyAsync(job => job.JobNumber == jobNumber, cancellationToken);
        if (taken)
            throw new AppException(StatusCodes.Status400BadRequest, "That job number is already used.");
    }

    private static string MatchCode(string? value, IEnumerable<string> allowed, string message)
    {
        var trimmed = value?.Trim() ?? "";
        if (trimmed.Length == 0)
            return "";

        var match = allowed.FirstOrDefault(item => item.Equals(trimmed, StringComparison.OrdinalIgnoreCase));
        if (match is null)
            throw new AppException(StatusCodes.Status400BadRequest, message);
        return match;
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

    private static bool MatchesJob(Job job, string term)
    {
        var industry = WorkIndustries.All.FirstOrDefault(item => item.Code == job.Industry)?.Name ?? job.Industry;
        var state = UsStateCatalog.All.FirstOrDefault(item => item.Code == job.State)?.Name ?? job.State;
        var posted = (job.PostedAt ?? job.CreatedAt).ToString("MMM d, yyyy");
        return Contains(job.Title, term)
            || Contains(job.JobNumber, term)
            || Contains(job.City, term)
            || Contains(job.State, term)
            || Contains(state, term)
            || Contains(job.Rate, term)
            || Contains(job.Clearance, term)
            || Contains(job.Duration, term)
            || Contains(job.Education, term)
            || Contains(job.Experience, term)
            || Contains(job.Description, term)
            || Contains(job.Client?.Name, term)
            || Contains(industry, term)
            || Contains(posted, term);
    }

    private static bool Contains(string? value, string term) =>
        !string.IsNullOrWhiteSpace(value) && value.Contains(term, StringComparison.OrdinalIgnoreCase);

    private async Task EnsureNameLookupsAsync(OrganizationPersonValues values, CancellationToken cancellationToken)
    {
        await EnsureNameLookupAsync(values.PrefixLookupId, LookupCategories.Prefix, "Choose a prefix.", cancellationToken);
        await EnsureNameLookupAsync(values.SuffixLookupId, LookupCategories.Suffix, "Choose a suffix.", cancellationToken);
    }

    private async Task EnsureNameLookupAsync(int? lookupId, string category, string message, CancellationToken cancellationToken)
    {
        if (lookupId is not int id)
            return;

        var found = await db.GlobalLookups.AsNoTracking()
            .AnyAsync(item => item.LookupId == id && item.LookupCategory == category, cancellationToken);
        if (!found)
            throw new AppException(StatusCodes.Status400BadRequest, message);
    }

    private static void Apply(ClientContact contact, OrganizationPersonValues values)
    {
        contact.PrefixLookupId = values.PrefixLookupId;
        contact.FirstName = values.FirstName;
        contact.MiddleName = values.MiddleName;
        contact.LastName = values.LastName;
        contact.SuffixLookupId = values.SuffixLookupId;
        contact.FamilyName = values.FamilyName;
        contact.Nickname = values.Nickname;
        contact.Email = values.Email;
        contact.Phone = values.Phone;
        contact.Title = values.Title;
        contact.IsActive = values.IsActive;
    }

    private async Task ApplyPhonesAsync(ClientContact contact, IReadOnlyList<ContactPhoneInput>? phones, CancellationToken cancellationToken)
    {
        if (phones is null)
            return;

        if (phones.Count > 8)
            throw new AppException(StatusCodes.Status400BadRequest, "A contact can have at most 8 phone numbers.");

        var ids = phones.Where(item => item.PhoneId is Guid).Select(item => item.PhoneId!.Value).ToList();
        if (ids.Count != ids.Distinct().Count())
            throw new AppException(StatusCodes.Status400BadRequest, "Each phone number can only be saved once.");
        if (phones.Any(item => item.PhoneTypeLookupId <= 0))
            throw new AppException(StatusCodes.Status400BadRequest, "Choose a phone type.");

        var typeIds = phones.Select(item => item.PhoneTypeLookupId).Distinct().ToList();
        if (typeIds.Count > 0)
        {
            var found = await db.GlobalLookups.AsNoTracking()
                .CountAsync(item => typeIds.Contains(item.LookupId) && item.LookupCategory == LookupCategories.PhoneType, cancellationToken);
            if (found != typeIds.Count)
                throw new AppException(StatusCodes.Status400BadRequest, "Choose a phone type.");
        }

        var keep = new HashSet<Guid>();
        var ordered = new List<ClientContactPhone>();
        foreach (var input in phones)
        {
            var extension = input.Extension?.Trim() ?? "";
            if (input.PhoneId is Guid phoneId)
            {
                var existing = contact.Phones.FirstOrDefault(item => item.PhoneId == phoneId)
                    ?? throw new AppException(StatusCodes.Status400BadRequest, "That phone number does not belong to this contact.");
                existing.PhoneTypeLookupId = input.PhoneTypeLookupId;
                existing.AreaCode = input.AreaCode.Trim();
                existing.PhoneNumber = input.PhoneNumber.Trim();
                existing.Extension = extension;
                existing.IsActive = input.IsActive;
                keep.Add(phoneId);
                ordered.Add(existing);
            }
            else
            {
                var created = new ClientContactPhone
                {
                    PhoneTypeLookupId = input.PhoneTypeLookupId,
                    AreaCode = input.AreaCode.Trim(),
                    PhoneNumber = input.PhoneNumber.Trim(),
                    Extension = extension,
                    IsActive = input.IsActive
                };
                contact.Phones.Add(created);
                ordered.Add(created);
            }
        }

        foreach (var phone in contact.Phones.Where(item => item.PhoneId != Guid.Empty && !keep.Contains(item.PhoneId)).ToList())
        {
            contact.Phones.Remove(phone);
            db.ClientContactPhones.Remove(phone);
        }

        contact.Phone = PhoneSummary(ordered);
    }

    private static string PhoneSummary(IReadOnlyList<ClientContactPhone> phones)
    {
        var chosen = phones.FirstOrDefault(phone => phone.IsActive) ?? phones.FirstOrDefault();
        if (chosen is null)
            return "";

        var number = $"{chosen.AreaCode} {chosen.PhoneNumber}".Trim();
        if (!string.IsNullOrWhiteSpace(chosen.Extension))
            number = $"{number} x{chosen.Extension.Trim()}";
        return number.Length <= 40 ? number : number[..40];
    }

    private static void ApplyClient(Client client, SaveClientRequest request)
    {
        client.Name = request.Name.Trim();
        var status = ClientStatuses.Resolve(request.Status, request.IsActive);
        if (status.Length == 0)
            throw new AppException(StatusCodes.Status400BadRequest, "Choose a client status.");
        client.Status = status;
        client.IsActive = ClientStatuses.CountsAsActive(status);
        client.Address1 = Clean(request.Address1);
        client.Address2 = Clean(request.Address2);
        client.City = Clean(request.City);
        client.State = Clean(request.State);
        client.PostalCode = Clean(request.PostalCode);
        client.Country = Clean(request.Country);
        client.County = Clean(request.County);
        client.WorkStates = JoinCodes(request.WorkStates, UsStateCatalog.All, "Choose a state where this client has work.");
        client.Industries = JoinCodes(request.Industries, WorkIndustries.All, "Choose an industry.");
        ApplyProfile(client, request);
    }

    private static void ApplyProfile(Client client, SaveClientRequest request)
    {
        if (request.Alpha is not null)
            client.Alpha = request.Alpha.Trim();
        if (request.Phone is not null)
            client.Phone = request.Phone.Trim();
        if (request.Fax is not null)
            client.Fax = request.Fax.Trim();
        if (request.Website is not null)
            client.Website = request.Website.Trim();
        if (request.Email is not null)
        {
            var email = request.Email.Trim();
            if (email.Length > 0 && !IsMailbox(email))
                throw new AppException(StatusCodes.Status400BadRequest, "Enter a valid email address.");
            client.Email = email;
        }

        if (request.CreditApproved is bool creditApproved)
            client.CreditApproved = creditApproved;
        if (request.Temp is bool temp)
            client.Temp = temp;
        if (request.TempToHire is bool tempToHire)
            client.TempToHire = tempToHire;
        if (request.DirectHire is bool directHire)
            client.DirectHire = directHire;

        if (request.Branch is not null)
        {
            var branch = ClientBranches.Canonical(request.Branch);
            if (branch is null)
                throw new AppException(StatusCodes.Status400BadRequest, "Choose a branch.");
            client.Branch = branch;
        }

        if (request.Color is not null)
        {
            var color = ClientColors.Canonical(request.Color);
            if (color is null)
                throw new AppException(StatusCodes.Status400BadRequest, "Enter a hex color such as #1D4E89.");
            client.Color = color;
        }

        if (request.Notes is not null)
            client.Notes = request.Notes.Trim();

        if (request.ContactPersonId is Guid contactPersonId)
        {
            if (contactPersonId == Guid.Empty)
                client.ContactPersonId = null;
            else if (client.Contacts.Any(contact => contact.Id == contactPersonId))
                client.ContactPersonId = contactPersonId;
            else
                throw new AppException(StatusCodes.Status400BadRequest, "Choose a contact for this client.");
        }

        ApplyLogo(client, request);
    }

    private static void ApplyLogo(Client client, SaveClientRequest request)
    {
        if (request.RemoveLogo && string.IsNullOrWhiteSpace(request.LogoBase64))
        {
            client.Logo = null;
            client.LogoContentType = "";
            return;
        }

        if (string.IsNullOrWhiteSpace(request.LogoBase64))
            return;

        byte[] bytes;
        try
        {
            bytes = Convert.FromBase64String(request.LogoBase64);
        }
        catch (FormatException)
        {
            throw new AppException(StatusCodes.Status400BadRequest, "The logo file could not be read.");
        }

        if (bytes.Length == 0 || bytes.Length > ClientLogo.MaxBytes)
            throw new AppException(StatusCodes.Status400BadRequest, "Choose a logo image up to 1.5 MB.");

        var type = ClientLogo.DetectContentType(bytes);
        if (type is null)
            throw new AppException(StatusCodes.Status400BadRequest, "Choose a PNG, JPEG, GIF, or WebP logo.");

        client.Logo = bytes;
        client.LogoContentType = type;
    }

    private static bool IsMailbox(string value)
    {
        try
        {
            var parsed = new MailAddress(value);
            return parsed.Address.Equals(value, StringComparison.OrdinalIgnoreCase);
        }
        catch (FormatException)
        {
            return false;
        }
    }

    private static string JoinCodes(IReadOnlyList<string>? values, IReadOnlyList<LabeledCode> catalog, string message)
    {
        var selected = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var value in values ?? [])
        {
            var trimmed = value?.Trim();
            if (string.IsNullOrEmpty(trimmed))
                continue;

            var match = catalog.FirstOrDefault(item => item.Code.Equals(trimmed, StringComparison.OrdinalIgnoreCase));
            if (match is null)
                throw new AppException(StatusCodes.Status400BadRequest, message);
            selected.Add(match.Code);
        }

        return string.Join(',', catalog.Where(item => selected.Contains(item.Code)).Select(item => item.Code));
    }

    private static IReadOnlyList<string> SplitCodes(string value) =>
        string.IsNullOrWhiteSpace(value)
            ? []
            : value.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

    private static string Clean(string? value) => value?.Trim() ?? "";

    private static ClientDetail ToDetail(Client client) =>
        new(
            client.Id,
            client.Name,
            client.IsActive,
            client.CreatedAt,
            client.Address1,
            client.Address2,
            client.City,
            client.State,
            client.PostalCode,
            client.Country,
            client.County,
            client.Jobs
                .OrderBy(job => job.Title)
                .Select(job => ToJob(job, client.Name))
                .ToList(),
            client.Contacts
                .OrderBy(contact => contact.LastName)
                .ThenBy(contact => contact.FirstName)
                .ThenBy(contact => contact.MiddleName)
                .Select(ToPerson)
                .ToList(),
            SplitCodes(client.WorkStates),
            SplitCodes(client.Industries),
            string.IsNullOrWhiteSpace(client.Status) ? ClientStatuses.Active : client.Status,
            client.Alpha,
            client.Phone,
            client.Fax,
            client.Email,
            client.Website,
            client.CreditApproved,
            client.Temp,
            client.TempToHire,
            client.DirectHire,
            client.Branch,
            client.Logo is { Length: > 0 } ? client.LogoContentType : "",
            client.Logo is { Length: > 0 } logo ? Convert.ToBase64String(logo) : null,
            client.ContactPersonId,
            client.Color,
            client.Notes);

    private static JobDto ToJob(Job job) => ToJob(job, job.Client?.Name ?? "");

    private static JobDto ToJob(Job job, string clientName) =>
        new(
            job.Id,
            job.ClientId,
            clientName,
            job.Title,
            job.Description,
            job.Status,
            job.CreatedAt,
            (job.Assignments ?? [])
                .Where(assignment => assignment.ClientContact is not null)
                .OrderBy(assignment => assignment.ClientContact.LastName)
                .ThenBy(assignment => assignment.ClientContact.FirstName)
                .Select(assignment => new AssignedContactDto(
                    assignment.ClientContactId,
                    assignment.ClientContact.FirstName,
                    assignment.ClientContact.LastName,
                    assignment.ClientContact.Title))
                .ToList(),
            job.Industry,
            job.City,
            job.State,
            job.Rate,
            job.JobNumber,
            job.Clearance,
            job.Duration,
            job.Openings,
            job.Education,
            job.Experience,
            job.PostedAt ?? job.CreatedAt,
            ReadDetails(job.Details),
            job.ClientJobTitle,
            job.ReqNumber,
            job.CreateDate,
            job.RemainingQuantity,
            job.DefaultPay,
            job.Pay2,
            job.Sublimit,
            job.ReportToContactId,
            job.Positions,
            job.MaxPay,
            job.Markup,
            job.ClientIndustry,
            job.Major,
            job.LocationCode,
            job.UsPerson,
            job.UsCitizen,
            job.BackgroundCheck,
            job.DrugScreen,
            job.OtExempt,
            job.NonBenefitted,
            job.TempOrPerm,
            job.JobType,
            job.PostToWeb,
            ReadSkills(job.Skills));

    private static string CanonicalPositions(string? value)
    {
        var codes = (value ?? "")
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToArray();
        if (codes.Length > 8)
            throw new AppException(StatusCodes.Status400BadRequest, "A job can have at most 8 positions.");

        var chosen = new List<string>();
        foreach (var code in codes)
        {
            var match = JobPositions.All.FirstOrDefault(item => item.Equals(code, StringComparison.OrdinalIgnoreCase));
            if (match is null)
                throw new AppException(StatusCodes.Status400BadRequest, "Choose a position.");
            chosen.Add(match);
        }

        return string.Join(',', JobPositions.All.Where(chosen.Contains));
    }

    private static string CanonicalSkills(IReadOnlyList<string>? skills)
    {
        var chosen = new List<string>();
        foreach (var skill in skills ?? [])
        {
            var trimmed = skill?.Trim() ?? "";
            if (trimmed.Length == 0)
                continue;
            var match = JobSkills.All.FirstOrDefault(item => item.Equals(trimmed, StringComparison.OrdinalIgnoreCase));
            if (match is null)
                throw new AppException(StatusCodes.Status400BadRequest, "Choose a skill.");
            if (chosen.Contains(match, StringComparer.OrdinalIgnoreCase))
                continue;
            chosen.Add(match);
        }

        if (chosen.Count > 40)
            throw new AppException(StatusCodes.Status400BadRequest, "A job can have at most 40 skills.");

        return chosen.Count == 0 ? "" : JsonSerializer.Serialize(chosen, DetailJson);
    }

    private static IReadOnlyList<string> ReadSkills(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
            return [];
        try
        {
            return JsonSerializer.Deserialize<List<string>>(json, DetailJson) ?? [];
        }
        catch (JsonException)
        {
            return [];
        }
    }

    private static readonly JsonSerializerOptions DetailJson = new(JsonSerializerDefaults.Web);

    private static IReadOnlyList<JobDetailItem> ReadDetails(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
            return [];
        try
        {
            return JsonSerializer.Deserialize<List<JobDetailItem>>(json, DetailJson) ?? [];
        }
        catch (JsonException)
        {
            return [];
        }
    }

    private static OrganizationPersonDto ToPerson(ClientContact contact) =>
        new(
            contact.Id,
            contact.ClientId,
            contact.FirstName,
            contact.LastName,
            contact.Email,
            contact.Phone,
            contact.Title,
            contact.IsActive,
            contact.PrefixLookupId,
            contact.MiddleName,
            contact.SuffixLookupId,
            contact.Nickname,
            contact.Prefix?.DisplayName ?? "",
            contact.Suffix?.DisplayName ?? "",
            contact.FamilyName,
            (contact.Phones ?? [])
                .OrderBy(phone => phone.CreatedDate)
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
                .ToList());
}
