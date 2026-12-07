using Microsoft.EntityFrameworkCore;
using TenantHub.Api.Domain;
using TenantHub.Api.Errors;

namespace TenantHub.Api.Data;

public sealed partial class AppDbContext
{
    private void ConfigureTalent(ModelBuilder builder)
    {
        builder.Entity<Client>(entity =>
        {
            entity.Property(client => client.Name).HasMaxLength(120).IsRequired();
            entity.Property(client => client.IsActive).HasDefaultValue(true);
            entity.Property(client => client.Status).HasMaxLength(20).IsRequired();
            entity.Property(client => client.Address1).HasMaxLength(160).IsRequired();
            entity.Property(client => client.Address2).HasMaxLength(160).IsRequired();
            entity.Property(client => client.City).HasMaxLength(80).IsRequired();
            entity.Property(client => client.State).HasMaxLength(40).IsRequired();
            entity.Property(client => client.PostalCode).HasMaxLength(20).IsRequired();
            entity.Property(client => client.Country).HasMaxLength(80).IsRequired();
            entity.Property(client => client.County).HasMaxLength(80).IsRequired();
            entity.Property(client => client.WorkStates).HasMaxLength(200).IsRequired();
            entity.Property(client => client.Industries).HasMaxLength(80).IsRequired();
            entity.Property(client => client.Alpha).HasMaxLength(20).IsRequired();
            entity.Property(client => client.Phone).HasMaxLength(40).IsRequired();
            entity.Property(client => client.Fax).HasMaxLength(40).IsRequired();
            entity.Property(client => client.Email).HasMaxLength(200).IsRequired();
            entity.Property(client => client.Website).HasMaxLength(200).IsRequired();
            entity.Property(client => client.Branch).HasMaxLength(40).IsRequired();
            entity.Property(client => client.Color).HasMaxLength(7).IsRequired();
            entity.Property(client => client.Notes).HasMaxLength(8000).IsRequired();
            entity.Property(client => client.LogoContentType).HasMaxLength(40).IsRequired();
            entity.HasIndex(client => client.TenantId);
            entity.HasOne(client => client.Tenant)
                .WithMany(tenant => tenant.Clients)
                .HasForeignKey(client => client.TenantId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasQueryFilter(client => client.TenantId == CurrentTenantId);
        });

        builder.Entity<Vendor>(entity =>
        {
            entity.Property(vendor => vendor.Name).HasMaxLength(120).IsRequired();
            entity.Property(vendor => vendor.IsActive).HasDefaultValue(true);
            entity.HasIndex(vendor => vendor.TenantId);
            entity.HasOne(vendor => vendor.Tenant)
                .WithMany(tenant => tenant.Vendors)
                .HasForeignKey(vendor => vendor.TenantId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasQueryFilter(vendor => vendor.TenantId == CurrentTenantId);
        });

        builder.Entity<Job>(entity =>
        {
            entity.Property(job => job.Title).HasMaxLength(160).IsRequired();
            entity.Property(job => job.ClientJobTitle).HasMaxLength(160).IsRequired();
            entity.Property(job => job.Description).HasMaxLength(16000).IsRequired();
            entity.Property(job => job.Status).HasMaxLength(20).IsRequired();
            entity.Property(job => job.Industry).HasMaxLength(20).IsRequired();
            entity.Property(job => job.City).HasMaxLength(80).IsRequired();
            entity.Property(job => job.State).HasMaxLength(40).IsRequired();
            entity.Property(job => job.Rate).HasMaxLength(80).IsRequired();
            entity.Property(job => job.JobNumber).HasMaxLength(20).IsRequired();
            entity.Property(job => job.Clearance).HasMaxLength(40).IsRequired();
            entity.Property(job => job.Duration).HasMaxLength(40).IsRequired();
            entity.Property(job => job.Openings).HasDefaultValue(1);
            entity.Property(job => job.RemainingQuantity);
            entity.Property(job => job.Sublimit);
            entity.Property(job => job.Positions).HasMaxLength(200).IsRequired();
            entity.Property(job => job.ReportToContactId);
            entity.Property(job => job.ReqNumber).HasMaxLength(40).IsRequired();
            entity.Property(job => job.CreateDate).HasMaxLength(20).IsRequired();
            entity.Property(job => job.DefaultPay).HasMaxLength(40).IsRequired();
            entity.Property(job => job.Pay2).HasMaxLength(40).IsRequired();
            entity.Property(job => job.MaxPay).HasMaxLength(40).IsRequired();
            entity.Property(job => job.Markup).HasMaxLength(40).IsRequired();
            entity.Property(job => job.ClientIndustry).HasMaxLength(20).IsRequired();
            entity.Property(job => job.Major).HasMaxLength(80).IsRequired();
            entity.Property(job => job.LocationCode).HasMaxLength(40).IsRequired();
            entity.Property(job => job.UsPerson);
            entity.Property(job => job.UsCitizen);
            entity.Property(job => job.BackgroundCheck);
            entity.Property(job => job.DrugScreen);
            entity.Property(job => job.OtExempt);
            entity.Property(job => job.NonBenefitted);
            entity.Property(job => job.TempOrPerm);
            entity.Property(job => job.JobType).HasMaxLength(40).IsRequired();
            entity.Property(job => job.PostToWeb);
            entity.Property(job => job.Skills).HasMaxLength(16000).IsRequired();
            entity.Property(job => job.Education).HasMaxLength(40).IsRequired();
            entity.Property(job => job.Experience).HasMaxLength(40).IsRequired();
            entity.Property(job => job.Details);
            entity.HasIndex(job => job.TenantId);
            entity.HasIndex(job => job.ClientId);
            entity.HasOne(job => job.Tenant)
                .WithMany()
                .HasForeignKey(job => job.TenantId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(job => job.Client)
                .WithMany(client => client.Jobs)
                .HasForeignKey(job => job.ClientId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasQueryFilter(job => job.TenantId == CurrentTenantId);
        });

        builder.Entity<ClientContact>(entity =>
        {
            ConfigurePerson(entity);
            entity.Property(contact => contact.MiddleName).HasMaxLength(80).IsRequired();
            entity.Property(contact => contact.FamilyName).HasMaxLength(80).IsRequired();
            entity.Property(contact => contact.Nickname).HasMaxLength(80).IsRequired();
            entity.HasOne(contact => contact.Prefix)
                .WithMany()
                .HasForeignKey(contact => contact.PrefixLookupId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(contact => contact.Suffix)
                .WithMany()
                .HasForeignKey(contact => contact.SuffixLookupId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(contact => contact.ClientId);
            entity.HasOne(contact => contact.Tenant)
                .WithMany()
                .HasForeignKey(contact => contact.TenantId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(contact => contact.Client)
                .WithMany(client => client.Contacts)
                .HasForeignKey(contact => contact.ClientId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasQueryFilter(contact => contact.TenantId == CurrentTenantId);
        });

        builder.Entity<ClientContactPhone>(entity =>
        {
            entity.ToTable("ClientContactPhone");
            entity.HasKey(phone => phone.PhoneId);
            entity.Property(phone => phone.AreaCode).HasMaxLength(10).IsRequired();
            entity.Property(phone => phone.PhoneNumber).HasMaxLength(30).IsRequired();
            entity.Property(phone => phone.Extension).HasMaxLength(20).IsRequired();
            entity.Property(phone => phone.IsActive).HasDefaultValue(true);
            entity.HasIndex(phone => phone.ClientContactId);
            entity.HasIndex(phone => phone.TenantId);
            entity.HasOne(phone => phone.ClientContact)
                .WithMany(contact => contact.Phones)
                .HasForeignKey(phone => phone.ClientContactId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(phone => phone.Tenant)
                .WithMany()
                .HasForeignKey(phone => phone.TenantId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(phone => phone.PhoneType)
                .WithMany()
                .HasForeignKey(phone => phone.PhoneTypeLookupId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasQueryFilter(phone => phone.TenantId == CurrentTenantId);
        });

        builder.Entity<VendorStaff>(entity =>
        {
            entity.ToTable("VendorStaff");
            ConfigurePerson(entity);
            entity.Property(person => person.Role).HasMaxLength(40).IsRequired();
            entity.HasIndex(person => person.VendorId);
            entity.HasIndex(person => new { person.VendorId, person.Role });
            entity.HasOne(person => person.Tenant)
                .WithMany()
                .HasForeignKey(person => person.TenantId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(person => person.Vendor)
                .WithMany(vendor => vendor.Staff)
                .HasForeignKey(person => person.VendorId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasQueryFilter(person => person.TenantId == CurrentTenantId);
        });

        builder.Entity<JobContact>(entity =>
        {
            entity.HasIndex(assignment => new { assignment.JobId, assignment.ClientContactId }).IsUnique();
            entity.HasIndex(assignment => assignment.TenantId);
            entity.HasIndex(assignment => assignment.ClientContactId);
            entity.HasOne(assignment => assignment.Tenant)
                .WithMany()
                .HasForeignKey(assignment => assignment.TenantId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(assignment => assignment.Job)
                .WithMany(job => job.Assignments)
                .HasForeignKey(assignment => assignment.JobId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(assignment => assignment.ClientContact)
                .WithMany(contact => contact.JobAssignments)
                .HasForeignKey(assignment => assignment.ClientContactId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasQueryFilter(assignment => assignment.TenantId == CurrentTenantId);
        });
    }

    private static void ConfigurePerson<TPerson>(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<TPerson> entity)
        where TPerson : class
    {
        entity.Property<string>("FirstName").HasMaxLength(80).IsRequired();
        entity.Property<string>("LastName").HasMaxLength(80).IsRequired();
        entity.Property<string>("Email").HasMaxLength(200).IsRequired();
        entity.Property<string>("Phone").HasMaxLength(40).IsRequired();
        entity.Property<string>("Title").HasMaxLength(80).IsRequired();
        entity.Property<bool>("IsActive").HasDefaultValue(true);
        entity.HasIndex("TenantId");
    }

    private void StampTalent(DateTimeOffset now)
    {
        StampTenantRows<Client>(now, "client");
        StampTenantRows<Vendor>(now, "vendor");
        StampTenantRows<Job>(now, "job");
        StampTenantRows<ClientContact>(now, "client contact");
        StampTenantRows<JobContact>(now, "job assignment");
        StampTenantRows<VendorStaff>(now, "vendor staff member");
        StampTenantRows<TenantLocation>(now, "location");
    }

    private void StampTenantRows<TEntity>(DateTimeOffset now, string noun) where TEntity : class
    {
        foreach (var entry in ChangeTracker.Entries<TEntity>())
        {
            var tenantProperty = entry.Property("TenantId");
            var tenantId = (Guid)tenantProperty.CurrentValue!;
            if (entry.State == EntityState.Added)
            {
                if (tenantContext.TenantId is Guid currentTenantId)
                {
                    if (tenantId != Guid.Empty && tenantId != currentTenantId)
                        throw new AppException(StatusCodes.Status403Forbidden, $"A {noun} cannot be saved outside the current tenant.");
                    tenantProperty.CurrentValue = currentTenantId;
                }
                else if (tenantId == Guid.Empty)
                {
                    throw new AppException(StatusCodes.Status403Forbidden, $"A tenant is required to save a {noun}.");
                }

                var idProperty = entry.Property("Id");
                if ((Guid)idProperty.CurrentValue! == Guid.Empty)
                    idProperty.CurrentValue = Guid.CreateVersion7();

                var createdProperty = entry.Property("CreatedAt");
                if ((DateTimeOffset)createdProperty.CurrentValue! == default)
                    createdProperty.CurrentValue = now;
            }
            else if (entry.State == EntityState.Modified)
            {
                if (tenantContext.TenantId is Guid currentTenantId && tenantId != currentTenantId)
                    throw new AppException(StatusCodes.Status403Forbidden, $"A {noun} cannot be saved outside the current tenant.");

                tenantProperty.IsModified = false;
                entry.Property("CreatedAt").IsModified = false;
            }
        }
    }
}
