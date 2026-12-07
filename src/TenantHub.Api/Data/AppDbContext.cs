using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TenantHub.Api.Domain;
using TenantHub.Api.Errors;
using TenantHub.Api.Tenancy;

namespace TenantHub.Api.Data;

public sealed partial class AppDbContext(DbContextOptions<AppDbContext> options, ITenantContext tenantContext)
    : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>(options)
{
    public DbSet<Tenant> Tenants => Set<Tenant>();
    public DbSet<TenantLocation> TenantLocations => Set<TenantLocation>();
    public DbSet<Note> Notes => Set<Note>();
    public DbSet<GlobalLookup> GlobalLookups => Set<GlobalLookup>();
    public DbSet<Person> People => Set<Person>();
    public DbSet<PersonEmail> Emails => Set<PersonEmail>();
    public DbSet<PersonPhone> Phones => Set<PersonPhone>();
    public DbSet<Client> Clients => Set<Client>();
    public DbSet<Vendor> Vendors => Set<Vendor>();
    public DbSet<Job> Jobs => Set<Job>();
    public DbSet<ClientContact> ClientContacts => Set<ClientContact>();
    public DbSet<ClientContactPhone> ClientContactPhones => Set<ClientContactPhone>();
    public DbSet<JobContact> JobContacts => Set<JobContact>();
    public DbSet<VendorStaff> VendorStaffMembers => Set<VendorStaff>();

    public Guid CurrentTenantId => tenantContext.TenantId ?? Guid.Empty;

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Tenant>(entity =>
        {
            entity.Property(tenant => tenant.Name).HasMaxLength(80).IsRequired();
            entity.Property(tenant => tenant.Slug).HasMaxLength(40).IsRequired();
            entity.HasIndex(tenant => tenant.Slug).IsUnique();
        });

        builder.Entity<TenantLocation>(entity =>
        {
            entity.Property(location => location.Address1).HasMaxLength(160).IsRequired();
            entity.Property(location => location.Address2).HasMaxLength(160).IsRequired();
            entity.Property(location => location.City).HasMaxLength(80).IsRequired();
            entity.Property(location => location.State).HasMaxLength(40).IsRequired();
            entity.Property(location => location.PostalCode).HasMaxLength(20).IsRequired();
            entity.Property(location => location.Country).HasMaxLength(80).IsRequired();
            entity.Property(location => location.County).HasMaxLength(80).IsRequired();
            entity.HasIndex(location => location.TenantId);
            entity.HasOne(location => location.Tenant)
                .WithMany(tenant => tenant.Locations)
                .HasForeignKey(location => location.TenantId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<ApplicationUser>(entity =>
        {
            entity.Property(user => user.DisplayName).HasMaxLength(80).IsRequired();
            entity.HasIndex(user => user.TenantId);
            entity.HasOne(user => user.Tenant)
                .WithMany(tenant => tenant.Users)
                .HasForeignKey(user => user.TenantId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<Note>(entity =>
        {
            entity.Property(note => note.Title).HasMaxLength(120).IsRequired();
            entity.Property(note => note.Body).HasMaxLength(8000).IsRequired();
            entity.Property(note => note.AuthorName).HasMaxLength(80).IsRequired();
            entity.HasIndex(note => note.TenantId);
            entity.HasOne<Tenant>()
                .WithMany()
                .HasForeignKey(note => note.TenantId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasQueryFilter(note => note.TenantId == CurrentTenantId);
        });

        builder.Entity<GlobalLookup>(entity =>
        {
            entity.ToTable("GlobalLookup");
            entity.HasKey(lookup => lookup.LookupId);
            entity.Property(lookup => lookup.LookupCategory).HasMaxLength(40).IsRequired();
            entity.Property(lookup => lookup.LookupCode).HasMaxLength(40).IsRequired();
            entity.Property(lookup => lookup.DisplayName).HasMaxLength(80).IsRequired();
            entity.Property(lookup => lookup.IsActive).HasDefaultValue(true);
            entity.HasIndex(lookup => new { lookup.LookupCategory, lookup.LookupCode }).IsUnique();
            entity.HasIndex(lookup => new { lookup.LookupCategory, lookup.SortOrder });
        });

        builder.Entity<Person>(entity =>
        {
            entity.ToTable("Person");
            entity.HasKey(person => person.PersonId);
            entity.HasIndex(person => person.UserId).IsUnique();
            entity.HasIndex(person => person.TenantId);
            entity.HasOne(person => person.Tenant)
                .WithMany()
                .HasForeignKey(person => person.TenantId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(person => person.User)
                .WithMany()
                .HasForeignKey(person => person.UserId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.Property(person => person.FirstName).HasMaxLength(80).IsRequired();
            entity.Property(person => person.MiddleName).HasMaxLength(80).IsRequired();
            entity.Property(person => person.LastName).HasMaxLength(80).IsRequired();
            entity.Property(person => person.FamilyName).HasMaxLength(80).IsRequired();
            entity.Property(person => person.Nickname).HasMaxLength(80).IsRequired();
            entity.Property(person => person.Address1).HasMaxLength(160).IsRequired();
            entity.Property(person => person.Address2).HasMaxLength(160).IsRequired();
            entity.Property(person => person.City).HasMaxLength(80).IsRequired();
            entity.Property(person => person.State).HasMaxLength(40).IsRequired();
            entity.Property(person => person.PostalCode).HasMaxLength(20).IsRequired();
            entity.Property(person => person.Country).HasMaxLength(80).IsRequired();
            entity.Property(person => person.County).HasMaxLength(80).IsRequired();
            entity.HasOne(person => person.Prefix)
                .WithMany()
                .HasForeignKey(person => person.PrefixLookupId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(person => person.Suffix)
                .WithMany()
                .HasForeignKey(person => person.SuffixLookupId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<PersonEmail>(entity =>
        {
            entity.ToTable("Email");
            entity.HasKey(email => email.EmailId);
            entity.Property(email => email.EmailAddress).HasMaxLength(200).IsRequired();
            entity.Property(email => email.IsActive).HasDefaultValue(true);
            entity.HasIndex(email => email.PersonId);
            entity.HasOne(email => email.Person)
                .WithMany(person => person.Emails)
                .HasForeignKey(email => email.PersonId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(email => email.EmailType)
                .WithMany()
                .HasForeignKey(email => email.EmailTypeLookupId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<PersonPhone>(entity =>
        {
            entity.ToTable("Phone");
            entity.HasKey(phone => phone.PhoneId);
            entity.Property(phone => phone.AreaCode).HasMaxLength(10).IsRequired();
            entity.Property(phone => phone.PhoneNumber).HasMaxLength(30).IsRequired();
            entity.Property(phone => phone.Extension).HasMaxLength(20).IsRequired();
            entity.Property(phone => phone.IsActive).HasDefaultValue(true);
            entity.HasIndex(phone => phone.PersonId);
            entity.HasOne(phone => phone.Person)
                .WithMany(person => person.Phones)
                .HasForeignKey(phone => phone.PersonId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(phone => phone.PhoneType)
                .WithMany()
                .HasForeignKey(phone => phone.PhoneTypeLookupId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        ConfigureTalent(builder);
    }

    public override int SaveChanges(bool acceptAllChangesOnSuccess)
    {
        ApplyTenantRules();
        return base.SaveChanges(acceptAllChangesOnSuccess);
    }

    public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
    {
        ApplyTenantRules();
        return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
    }

    private void ApplyTenantRules()
    {
        var now = DateTimeOffset.UtcNow;
        StampContactRows(now);
        StampTalent(now);
        foreach (var entry in ChangeTracker.Entries<Note>())
        {
            if (entry.State == EntityState.Added)
            {
                if (tenantContext.TenantId is Guid tenantId)
                {
                    if (entry.Entity.TenantId != Guid.Empty && entry.Entity.TenantId != tenantId)
                        throw new AppException(StatusCodes.Status403Forbidden, "A note cannot be saved outside the current tenant.");
                    entry.Entity.TenantId = tenantId;
                }
                else if (entry.Entity.TenantId == Guid.Empty)
                {
                    throw new AppException(StatusCodes.Status403Forbidden, "A tenant is required to save a note.");
                }

                if (entry.Entity.Id == Guid.Empty)
                    entry.Entity.Id = Guid.CreateVersion7();
                entry.Entity.CreatedAt = now;
                entry.Entity.UpdatedAt = now;
            }
            else if (entry.State == EntityState.Modified)
            {
                if (tenantContext.TenantId is Guid tenantId && entry.Entity.TenantId != tenantId)
                    throw new AppException(StatusCodes.Status403Forbidden, "A note cannot be saved outside the current tenant.");

                entry.Property(note => note.TenantId).IsModified = false;
                entry.Property(note => note.CreatedAt).IsModified = false;
                entry.Property(note => note.CreatedByUserId).IsModified = false;
                entry.Property(note => note.AuthorName).IsModified = false;
                entry.Entity.UpdatedAt = now;
            }
        }

        foreach (var entry in ChangeTracker.Entries<Tenant>())
        {
            if (entry.State != EntityState.Added)
                continue;
            if (entry.Entity.Id == Guid.Empty)
                entry.Entity.Id = Guid.CreateVersion7();
            if (entry.Entity.CreatedAt == default)
                entry.Entity.CreatedAt = now;
        }
    }

    private void StampContactRows(DateTimeOffset now)
    {
        foreach (var entry in ChangeTracker.Entries<GlobalLookup>())
        {
            if (entry.State == EntityState.Added)
            {
                entry.Entity.CreatedDate = now;
                entry.Entity.ModifiedDate = now;
            }
            else if (entry.State == EntityState.Modified)
            {
                entry.Property(lookup => lookup.CreatedDate).IsModified = false;
                entry.Entity.ModifiedDate = now;
            }
        }

        foreach (var entry in ChangeTracker.Entries<Person>())
        {
            if (entry.State == EntityState.Added && entry.Entity.PersonId == Guid.Empty)
                entry.Entity.PersonId = Guid.CreateVersion7();
        }

        foreach (var entry in ChangeTracker.Entries<PersonEmail>())
        {
            if (entry.State == EntityState.Added)
            {
                if (entry.Entity.EmailId == Guid.Empty)
                    entry.Entity.EmailId = Guid.CreateVersion7();
                entry.Entity.CreatedDate = now;
            }
            else if (entry.State == EntityState.Modified)
            {
                entry.Property(email => email.CreatedDate).IsModified = false;
            }
        }

        foreach (var entry in ChangeTracker.Entries<PersonPhone>())
        {
            if (entry.State == EntityState.Added)
            {
                if (entry.Entity.PhoneId == Guid.Empty)
                    entry.Entity.PhoneId = Guid.CreateVersion7();
                entry.Entity.CreatedDate = now;
            }
            else if (entry.State == EntityState.Modified)
            {
                entry.Property(phone => phone.CreatedDate).IsModified = false;
            }
        }

        foreach (var entry in ChangeTracker.Entries<ClientContactPhone>())
        {
            if (entry.State == EntityState.Added)
            {
                if (entry.Entity.PhoneId == Guid.Empty)
                    entry.Entity.PhoneId = Guid.CreateVersion7();
                entry.Entity.CreatedDate = now;
                if (tenantContext.TenantId is Guid tenantId)
                {
                    if (entry.Entity.TenantId != Guid.Empty && entry.Entity.TenantId != tenantId)
                        throw new AppException(StatusCodes.Status403Forbidden, "A client contact phone cannot be saved outside the current tenant.");
                    entry.Entity.TenantId = tenantId;
                }
                else if (entry.Entity.TenantId == Guid.Empty)
                {
                    throw new AppException(StatusCodes.Status403Forbidden, "A tenant is required to save a client contact phone.");
                }
            }
            else if (entry.State == EntityState.Modified)
            {
                if (tenantContext.TenantId is Guid tenantId && entry.Entity.TenantId != tenantId)
                    throw new AppException(StatusCodes.Status403Forbidden, "A client contact phone cannot be saved outside the current tenant.");
                entry.Property(phone => phone.TenantId).IsModified = false;
                entry.Property(phone => phone.CreatedDate).IsModified = false;
            }
        }
    }
}
