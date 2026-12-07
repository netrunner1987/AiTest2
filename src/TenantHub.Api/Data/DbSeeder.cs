using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TenantHub.Api.Domain;
using TenantHub.Api.Tenancy;
using TenantHub.Contracts;

namespace TenantHub.Api.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider services, IConfiguration configuration, CancellationToken cancellationToken = default)
    {
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole<Guid>>>();
        foreach (var role in new[] { AppRoles.PlatformAdmin, AppRoles.TenantAdmin, AppRoles.Member })
        {
            if (await roleManager.RoleExistsAsync(role))
                continue;

            var created = await roleManager.CreateAsync(new IdentityRole<Guid>(role) { Id = Guid.CreateVersion7() });
            if (!created.Succeeded)
                throw new InvalidOperationException(string.Join(' ', created.Errors.Select(error => error.Description)));
        }

        var db = services.GetRequiredService<AppDbContext>();
        await SeedLookupsAsync(db, cancellationToken);

        if (!configuration.GetValue("Seed:Enabled", false))
            return;

        var users = services.GetRequiredService<UserManager<ApplicationUser>>();
        var tenantContext = services.GetRequiredService<ITenantContext>();
        if (!await users.Users.AnyAsync(cancellationToken))
        {
            var password = configuration["Seed:Password"]
                ?? throw new InvalidOperationException("Seed:Password is required when seeding is enabled.");
            var platformEmail = configuration["Seed:PlatformAdminEmail"] ?? "admin@tenanthub.local";

            await CreateUserAsync(users, platformEmail, "Platform Admin", password, AppRoles.PlatformAdmin, tenantId: null);

            var acme = await CreateTenantAsync(db, "Acme", "acme", cancellationToken);
            await CreateUserAsync(users, "ada@acme.local", "Ada Okonkwo", password, AppRoles.TenantAdmin, acme.Id);
            var mia = await CreateUserAsync(users, "mia@acme.local", "Mia Chen", password, AppRoles.Member, acme.Id);
            await AddNoteAsync(db, tenantContext, acme, mia, "Welcome to Acme", "This note belongs to Acme. Northwind cannot see it.", cancellationToken);

            var northwind = await CreateTenantAsync(db, "Northwind", "northwind", cancellationToken);
            var noah = await CreateUserAsync(users, "noah@northwind.local", "Noah Berg", password, AppRoles.TenantAdmin, northwind.Id);
            await AddNoteAsync(db, tenantContext, northwind, noah, "Northwind board", "Visible only inside Northwind.", cancellationToken);
        }

        await SeedSampleTalentAsync(db, tenantContext, cancellationToken);
    }

    private static async Task SeedLookupsAsync(AppDbContext db, CancellationToken cancellationToken)
    {
        var existing = await db.GlobalLookups
            .Select(lookup => new { lookup.LookupCategory, lookup.LookupCode })
            .ToListAsync(cancellationToken);
        var known = existing.Select(lookup => (lookup.LookupCategory, lookup.LookupCode)).ToHashSet();

        (string Category, string Code, string DisplayName, int SortOrder)[] rows =
        [
            (LookupCategories.Prefix, "MR", "Mr", 1),
            (LookupCategories.Prefix, "MRS", "Mrs", 2),
            (LookupCategories.Prefix, "MS", "Ms", 3),
            (LookupCategories.Prefix, "MISS", "Miss", 4),
            (LookupCategories.Prefix, "MX", "Mx", 5),
            (LookupCategories.Prefix, "DR", "Dr", 6),
            (LookupCategories.Prefix, "PROF", "Prof", 7),
            (LookupCategories.Suffix, "JR", "Jr", 1),
            (LookupCategories.Suffix, "SR", "Sr", 2),
            (LookupCategories.Suffix, "II", "II", 3),
            (LookupCategories.Suffix, "III", "III", 4),
            (LookupCategories.Suffix, "IV", "IV", 5),
            (LookupCategories.Suffix, "PHD", "PhD", 6),
            (LookupCategories.Suffix, "MD", "MD", 7),
            (LookupCategories.Suffix, "ESQ", "Esq", 8),
            (LookupCategories.EmailType, "PERSONAL", "Personal", 1),
            (LookupCategories.EmailType, "WORK", "Work", 2),
            (LookupCategories.EmailType, "OTHER", "Other", 3),
            (LookupCategories.PhoneType, "DESK", "Desk", 0),
            (LookupCategories.PhoneType, "MOBILE", "Mobile", 1),
            (LookupCategories.PhoneType, "HOME", "Home", 2),
            (LookupCategories.PhoneType, "WORK", "Work", 3),
            (LookupCategories.PhoneType, "FAX", "Fax", 4),
            (LookupCategories.PhoneType, "OTHER", "Other", 5)
        ];

        var added = false;
        foreach (var row in rows)
        {
            if (!known.Add((row.Category, row.Code)))
                continue;

            db.GlobalLookups.Add(new GlobalLookup
            {
                LookupCategory = row.Category,
                LookupCode = row.Code,
                DisplayName = row.DisplayName,
                SortOrder = row.SortOrder,
                IsActive = true
            });
            added = true;
        }

        if (added)
            await db.SaveChangesAsync(cancellationToken);
    }

    private static async Task<Tenant> CreateTenantAsync(AppDbContext db, string name, string slug, CancellationToken cancellationToken)
    {
        var tenant = new Tenant
        {
            Id = Guid.CreateVersion7(),
            Name = name,
            Slug = slug,
            IsActive = true,
            CreatedAt = DateTimeOffset.UtcNow
        };
        db.Tenants.Add(tenant);
        await db.SaveChangesAsync(cancellationToken);
        return tenant;
    }

    private static async Task<ApplicationUser> CreateUserAsync(
        UserManager<ApplicationUser> users,
        string email,
        string displayName,
        string password,
        string role,
        Guid? tenantId)
    {
        var user = new ApplicationUser
        {
            Id = Guid.CreateVersion7(),
            UserName = email,
            Email = email,
            EmailConfirmed = true,
            DisplayName = displayName,
            TenantId = tenantId,
            CreatedAt = DateTimeOffset.UtcNow,
            LockoutEnabled = true
        };

        var created = await users.CreateAsync(user, password);
        if (!created.Succeeded)
            throw new InvalidOperationException(string.Join(' ', created.Errors.Select(error => error.Description)));

        var roleResult = await users.AddToRoleAsync(user, role);
        if (!roleResult.Succeeded)
            throw new InvalidOperationException(string.Join(' ', roleResult.Errors.Select(error => error.Description)));

        return user;
    }

    private static async Task AddNoteAsync(
        AppDbContext db,
        ITenantContext tenantContext,
        Tenant tenant,
        ApplicationUser author,
        string title,
        string body,
        CancellationToken cancellationToken)
    {
        tenantContext.Set(tenant.Id, tenant.Slug);
        db.Notes.Add(new Note
        {
            Title = title,
            Body = body,
            AuthorName = author.DisplayName,
            CreatedByUserId = author.Id
        });
        await db.SaveChangesAsync(cancellationToken);
    }

    private static async Task SeedSampleTalentAsync(AppDbContext db, ITenantContext tenantContext, CancellationToken cancellationToken)
    {
        await SeedTenantTalentAsync(
            db,
            tenantContext,
            "acme",
            new ClientSeed(
                "Contoso Manufacturing",
                new JobSeed("Plant Electrician", "Maintain line equipment on second shift.", JobStatuses.Open),
                new PersonSeed("Jordan", "Hale", "jordan.hale@contoso.example", "3125550148", "Hiring manager")),
            new VendorSeed(
                "Apex Staffing",
                new PersonSeed("Avery", "Chen", "avery.chen@apex.example", "3125550101", "Vendor admin"),
                new PersonSeed("Morgan", "Ellis", "morgan.ellis@apex.example", "3125550102", "Vendor manager"),
                new PersonSeed("Priya", "Shah", "priya.shah@apex.example", "3125550172", "Lead recruiter")),
            cancellationToken);

        await SeedTenantTalentAsync(
            db,
            tenantContext,
            "northwind",
            new ClientSeed(
                "Fabrikam Health",
                new JobSeed("Night Nurse", "Twelve-hour night rotation on the medical floor.", JobStatuses.Open),
                new PersonSeed("Elena", "Vos", "elena.vos@fabrikam.example", "2065550184", "Talent partner")),
            new VendorSeed(
                "Harbor Talent",
                new PersonSeed("Riley", "Cho", "riley.cho@harbor.example", "2065550101", "Vendor admin"),
                new PersonSeed("Quinn", "Adler", "quinn.adler@harbor.example", "2065550102", "Vendor manager"),
                new PersonSeed("Owen", "Price", "owen.price@harbor.example", "2065550160", "Recruiter")),
            cancellationToken);
    }

    private static async Task SeedTenantTalentAsync(
        AppDbContext db,
        ITenantContext tenantContext,
        string slug,
        ClientSeed clientSeed,
        VendorSeed vendorSeed,
        CancellationToken cancellationToken)
    {
        var tenant = await db.Tenants.AsNoTracking().FirstOrDefaultAsync(item => item.Slug == slug, cancellationToken);
        if (tenant is null)
            return;

        tenantContext.Set(tenant.Id, tenant.Slug);
        if (!await db.Clients.AnyAsync(cancellationToken))
            await CreateSampleTalentAsync(db, clientSeed, vendorSeed, cancellationToken);

        await EnsureSampleLinksAsync(db, clientSeed, vendorSeed, cancellationToken);
    }

    private static async Task CreateSampleTalentAsync(
        AppDbContext db,
        ClientSeed clientSeed,
        VendorSeed vendorSeed,
        CancellationToken cancellationToken)
    {
        var client = new Client { Name = clientSeed.Name, IsActive = true };
        var vendor = new Vendor { Name = vendorSeed.Name, IsActive = true };
        var job = new Job
        {
            Client = client,
            Title = clientSeed.Job.Title,
            Description = clientSeed.Job.Description,
            Status = clientSeed.Job.Status
        };
        var contact = new ClientContact
        {
            Client = client,
            FirstName = clientSeed.Contact.FirstName,
            LastName = clientSeed.Contact.LastName,
            Email = clientSeed.Contact.Email,
            Phone = clientSeed.Contact.Phone,
            Title = clientSeed.Contact.Title,
            IsActive = true
        };
        db.Clients.Add(client);
        db.Vendors.Add(vendor);
        db.Jobs.Add(job);
        db.ClientContacts.Add(contact);
        db.JobContacts.Add(new JobContact { Job = job, ClientContact = contact });
        AddStaff(db, vendor, VendorStaffRoles.VendorAdmin, vendorSeed.Admin);
        AddStaff(db, vendor, VendorStaffRoles.VendorManager, vendorSeed.Manager);
        AddStaff(db, vendor, VendorStaffRoles.Recruiter, vendorSeed.Recruiter);
        await db.SaveChangesAsync(cancellationToken);
    }

    private static async Task EnsureSampleLinksAsync(
        AppDbContext db,
        ClientSeed clientSeed,
        VendorSeed vendorSeed,
        CancellationToken cancellationToken)
    {
        var client = await db.Clients
            .Include(item => item.Jobs).ThenInclude(job => job.Assignments)
            .Include(item => item.Contacts)
            .FirstOrDefaultAsync(item => item.Name == clientSeed.Name, cancellationToken);
        if (client is not null)
        {
            var job = client.Jobs.FirstOrDefault(item => item.Title == clientSeed.Job.Title);
            var contact = client.Contacts.FirstOrDefault(item => item.Email == clientSeed.Contact.Email);
            if (job is not null && contact is not null && job.Assignments.All(item => item.ClientContactId != contact.Id))
                db.JobContacts.Add(new JobContact { JobId = job.Id, ClientContactId = contact.Id });
        }

        var vendor = await db.Vendors.Include(item => item.Staff)
            .FirstOrDefaultAsync(item => item.Name == vendorSeed.Name, cancellationToken);
        if (vendor is not null)
        {
            AddStaffIfMissing(db, vendor, VendorStaffRoles.VendorAdmin, vendorSeed.Admin);
            AddStaffIfMissing(db, vendor, VendorStaffRoles.VendorManager, vendorSeed.Manager);
            AddStaffIfMissing(db, vendor, VendorStaffRoles.Recruiter, vendorSeed.Recruiter);
        }

        await db.SaveChangesAsync(cancellationToken);
    }

    private static void AddStaff(AppDbContext db, Vendor vendor, string role, PersonSeed person) =>
        db.VendorStaffMembers.Add(NewStaff(vendor, role, person));

    private static void AddStaffIfMissing(AppDbContext db, Vendor vendor, string role, PersonSeed person)
    {
        if (vendor.Staff.Any(item => item.Role == role && item.Email == person.Email))
            return;
        db.VendorStaffMembers.Add(NewStaff(vendor, role, person));
    }

    private static VendorStaff NewStaff(Vendor vendor, string role, PersonSeed person) =>
        new()
        {
            Vendor = vendor,
            Role = role,
            FirstName = person.FirstName,
            LastName = person.LastName,
            Email = person.Email,
            Phone = person.Phone,
            Title = person.Title,
            IsActive = true
        };

    private sealed record PersonSeed(string FirstName, string LastName, string Email, string Phone, string Title);
    private sealed record JobSeed(string Title, string Description, string Status);
    private sealed record ClientSeed(string Name, JobSeed Job, PersonSeed Contact);
    private sealed record VendorSeed(string Name, PersonSeed Admin, PersonSeed Manager, PersonSeed Recruiter);
}
