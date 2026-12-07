using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TenantHub.Api.Data.Migrations;

/// <inheritdoc />
public partial class _20261201190536_AddPersonContacts : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "GlobalLookup",
            columns: table => new
            {
                LookupId = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                LookupCategory = table.Column<string>(type: "TEXT", maxLength: 40, nullable: false),
                LookupCode = table.Column<string>(type: "TEXT", maxLength: 40, nullable: false),
                DisplayName = table.Column<string>(type: "TEXT", maxLength: 80, nullable: false),
                SortOrder = table.Column<int>(type: "INTEGER", nullable: false),
                IsActive = table.Column<bool>(type: "INTEGER", nullable: false, defaultValue: true),
                CreatedDate = table.Column<DateTimeOffset>(type: "TEXT", nullable: false),
                ModifiedDate = table.Column<DateTimeOffset>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_GlobalLookup", x => x.LookupId);
            });

        migrationBuilder.CreateTable(
            name: "Person",
            columns: table => new
            {
                PersonId = table.Column<Guid>(type: "TEXT", nullable: false),
                PrefixLookupId = table.Column<int>(type: "INTEGER", nullable: true),
                FirstName = table.Column<string>(type: "TEXT", maxLength: 80, nullable: false),
                MiddleName = table.Column<string>(type: "TEXT", maxLength: 80, nullable: false),
                LastName = table.Column<string>(type: "TEXT", maxLength: 80, nullable: false),
                SuffixLookupId = table.Column<int>(type: "INTEGER", nullable: true),
                FamilyName = table.Column<string>(type: "TEXT", maxLength: 80, nullable: false),
                Nickname = table.Column<string>(type: "TEXT", maxLength: 80, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Person", x => x.PersonId);
                table.ForeignKey(
                    name: "FK_Person_GlobalLookup_PrefixLookupId",
                    column: x => x.PrefixLookupId,
                    principalTable: "GlobalLookup",
                    principalColumn: "LookupId",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Person_GlobalLookup_SuffixLookupId",
                    column: x => x.SuffixLookupId,
                    principalTable: "GlobalLookup",
                    principalColumn: "LookupId",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "Email",
            columns: table => new
            {
                EmailId = table.Column<Guid>(type: "TEXT", nullable: false),
                PersonId = table.Column<Guid>(type: "TEXT", nullable: false),
                EmailTypeLookupId = table.Column<int>(type: "INTEGER", nullable: false),
                EmailAddress = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                CreatedDate = table.Column<DateTimeOffset>(type: "TEXT", nullable: false),
                IsActive = table.Column<bool>(type: "INTEGER", nullable: false, defaultValue: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Email", x => x.EmailId);
                table.ForeignKey(
                    name: "FK_Email_GlobalLookup_EmailTypeLookupId",
                    column: x => x.EmailTypeLookupId,
                    principalTable: "GlobalLookup",
                    principalColumn: "LookupId",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Email_Person_PersonId",
                    column: x => x.PersonId,
                    principalTable: "Person",
                    principalColumn: "PersonId",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Phone",
            columns: table => new
            {
                PhoneId = table.Column<Guid>(type: "TEXT", nullable: false),
                PersonId = table.Column<Guid>(type: "TEXT", nullable: false),
                PhoneTypeLookupId = table.Column<int>(type: "INTEGER", nullable: false),
                AreaCode = table.Column<string>(type: "TEXT", maxLength: 10, nullable: false),
                PhoneNumber = table.Column<string>(type: "TEXT", maxLength: 30, nullable: false),
                CreatedDate = table.Column<DateTimeOffset>(type: "TEXT", nullable: false),
                IsActive = table.Column<bool>(type: "INTEGER", nullable: false, defaultValue: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Phone", x => x.PhoneId);
                table.ForeignKey(
                    name: "FK_Phone_GlobalLookup_PhoneTypeLookupId",
                    column: x => x.PhoneTypeLookupId,
                    principalTable: "GlobalLookup",
                    principalColumn: "LookupId",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Phone_Person_PersonId",
                    column: x => x.PersonId,
                    principalTable: "Person",
                    principalColumn: "PersonId",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Email_EmailTypeLookupId",
            table: "Email",
            column: "EmailTypeLookupId");

        migrationBuilder.CreateIndex(
            name: "IX_Email_PersonId",
            table: "Email",
            column: "PersonId");

        migrationBuilder.CreateIndex(
            name: "IX_GlobalLookup_LookupCategory_LookupCode",
            table: "GlobalLookup",
            columns: new[] { "LookupCategory", "LookupCode" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_GlobalLookup_LookupCategory_SortOrder",
            table: "GlobalLookup",
            columns: new[] { "LookupCategory", "SortOrder" });

        migrationBuilder.CreateIndex(
            name: "IX_Person_PrefixLookupId",
            table: "Person",
            column: "PrefixLookupId");

        migrationBuilder.CreateIndex(
            name: "IX_Person_SuffixLookupId",
            table: "Person",
            column: "SuffixLookupId");

        migrationBuilder.CreateIndex(
            name: "IX_Phone_PersonId",
            table: "Phone",
            column: "PersonId");

        migrationBuilder.CreateIndex(
            name: "IX_Phone_PhoneTypeLookupId",
            table: "Phone",
            column: "PhoneTypeLookupId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Email");

        migrationBuilder.DropTable(
            name: "Phone");

        migrationBuilder.DropTable(
            name: "Person");

        migrationBuilder.DropTable(
            name: "GlobalLookup");
    }
}
