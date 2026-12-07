using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TenantHub.Api.Data.Migrations;

/// <inheritdoc />
public partial class _20261204074103_AddVendorStaffAndJobContacts : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Applicants");

        migrationBuilder.DropTable(
            name: "Recruiters");

        migrationBuilder.CreateTable(
            name: "JobContacts",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "TEXT", nullable: false),
                TenantId = table.Column<Guid>(type: "TEXT", nullable: false),
                JobId = table.Column<Guid>(type: "TEXT", nullable: false),
                ClientContactId = table.Column<Guid>(type: "TEXT", nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_JobContacts", x => x.Id);
                table.ForeignKey(
                    name: "FK_JobContacts_ClientContacts_ClientContactId",
                    column: x => x.ClientContactId,
                    principalTable: "ClientContacts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_JobContacts_Jobs_JobId",
                    column: x => x.JobId,
                    principalTable: "Jobs",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_JobContacts_Tenants_TenantId",
                    column: x => x.TenantId,
                    principalTable: "Tenants",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "VendorStaff",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "TEXT", nullable: false),
                TenantId = table.Column<Guid>(type: "TEXT", nullable: false),
                VendorId = table.Column<Guid>(type: "TEXT", nullable: false),
                Role = table.Column<string>(type: "TEXT", maxLength: 40, nullable: false),
                FirstName = table.Column<string>(type: "TEXT", maxLength: 80, nullable: false),
                LastName = table.Column<string>(type: "TEXT", maxLength: 80, nullable: false),
                Email = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                Phone = table.Column<string>(type: "TEXT", maxLength: 40, nullable: false),
                Title = table.Column<string>(type: "TEXT", maxLength: 80, nullable: false),
                IsActive = table.Column<bool>(type: "INTEGER", nullable: false, defaultValue: true),
                CreatedAt = table.Column<DateTimeOffset>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_VendorStaff", x => x.Id);
                table.ForeignKey(
                    name: "FK_VendorStaff_Tenants_TenantId",
                    column: x => x.TenantId,
                    principalTable: "Tenants",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_VendorStaff_Vendors_VendorId",
                    column: x => x.VendorId,
                    principalTable: "Vendors",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_JobContacts_ClientContactId",
            table: "JobContacts",
            column: "ClientContactId");

        migrationBuilder.CreateIndex(
            name: "IX_JobContacts_JobId_ClientContactId",
            table: "JobContacts",
            columns: new[] { "JobId", "ClientContactId" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_JobContacts_TenantId",
            table: "JobContacts",
            column: "TenantId");

        migrationBuilder.CreateIndex(
            name: "IX_VendorStaff_TenantId",
            table: "VendorStaff",
            column: "TenantId");

        migrationBuilder.CreateIndex(
            name: "IX_VendorStaff_VendorId",
            table: "VendorStaff",
            column: "VendorId");

        migrationBuilder.CreateIndex(
            name: "IX_VendorStaff_VendorId_Role",
            table: "VendorStaff",
            columns: new[] { "VendorId", "Role" });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "JobContacts");

        migrationBuilder.DropTable(
            name: "VendorStaff");

        migrationBuilder.CreateTable(
            name: "Applicants",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "TEXT", nullable: false),
                TenantId = table.Column<Guid>(type: "TEXT", nullable: false),
                VendorId = table.Column<Guid>(type: "TEXT", nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "TEXT", nullable: false),
                Email = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                FirstName = table.Column<string>(type: "TEXT", maxLength: 80, nullable: false),
                IsActive = table.Column<bool>(type: "INTEGER", nullable: false, defaultValue: true),
                LastName = table.Column<string>(type: "TEXT", maxLength: 80, nullable: false),
                Phone = table.Column<string>(type: "TEXT", maxLength: 40, nullable: false),
                Title = table.Column<string>(type: "TEXT", maxLength: 80, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Applicants", x => x.Id);
                table.ForeignKey(
                    name: "FK_Applicants_Tenants_TenantId",
                    column: x => x.TenantId,
                    principalTable: "Tenants",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Applicants_Vendors_VendorId",
                    column: x => x.VendorId,
                    principalTable: "Vendors",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Recruiters",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "TEXT", nullable: false),
                TenantId = table.Column<Guid>(type: "TEXT", nullable: false),
                VendorId = table.Column<Guid>(type: "TEXT", nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "TEXT", nullable: false),
                Email = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                FirstName = table.Column<string>(type: "TEXT", maxLength: 80, nullable: false),
                IsActive = table.Column<bool>(type: "INTEGER", nullable: false, defaultValue: true),
                LastName = table.Column<string>(type: "TEXT", maxLength: 80, nullable: false),
                Phone = table.Column<string>(type: "TEXT", maxLength: 40, nullable: false),
                Title = table.Column<string>(type: "TEXT", maxLength: 80, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Recruiters", x => x.Id);
                table.ForeignKey(
                    name: "FK_Recruiters_Tenants_TenantId",
                    column: x => x.TenantId,
                    principalTable: "Tenants",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Recruiters_Vendors_VendorId",
                    column: x => x.VendorId,
                    principalTable: "Vendors",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Applicants_TenantId",
            table: "Applicants",
            column: "TenantId");

        migrationBuilder.CreateIndex(
            name: "IX_Applicants_VendorId",
            table: "Applicants",
            column: "VendorId");

        migrationBuilder.CreateIndex(
            name: "IX_Recruiters_TenantId",
            table: "Recruiters",
            column: "TenantId");

        migrationBuilder.CreateIndex(
            name: "IX_Recruiters_VendorId",
            table: "Recruiters",
            column: "VendorId");
    }
}
