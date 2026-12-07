using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TenantHub.Api.Data.Migrations;

/// <inheritdoc />
public partial class _20261205065914_AddClientContactNameParts : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "MiddleName",
            table: "ClientContacts",
            type: "TEXT",
            maxLength: 80,
            nullable: false,
            defaultValue: "");

        migrationBuilder.AddColumn<string>(
            name: "Nickname",
            table: "ClientContacts",
            type: "TEXT",
            maxLength: 80,
            nullable: false,
            defaultValue: "");

        migrationBuilder.AddColumn<int>(
            name: "PrefixLookupId",
            table: "ClientContacts",
            type: "INTEGER",
            nullable: true);

        migrationBuilder.AddColumn<int>(
            name: "SuffixLookupId",
            table: "ClientContacts",
            type: "INTEGER",
            nullable: true);

        migrationBuilder.CreateIndex(
            name: "IX_ClientContacts_PrefixLookupId",
            table: "ClientContacts",
            column: "PrefixLookupId");

        migrationBuilder.CreateIndex(
            name: "IX_ClientContacts_SuffixLookupId",
            table: "ClientContacts",
            column: "SuffixLookupId");

        migrationBuilder.AddForeignKey(
            name: "FK_ClientContacts_GlobalLookup_PrefixLookupId",
            table: "ClientContacts",
            column: "PrefixLookupId",
            principalTable: "GlobalLookup",
            principalColumn: "LookupId",
            onDelete: ReferentialAction.Restrict);

        migrationBuilder.AddForeignKey(
            name: "FK_ClientContacts_GlobalLookup_SuffixLookupId",
            table: "ClientContacts",
            column: "SuffixLookupId",
            principalTable: "GlobalLookup",
            principalColumn: "LookupId",
            onDelete: ReferentialAction.Restrict);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_ClientContacts_GlobalLookup_PrefixLookupId",
            table: "ClientContacts");

        migrationBuilder.DropForeignKey(
            name: "FK_ClientContacts_GlobalLookup_SuffixLookupId",
            table: "ClientContacts");

        migrationBuilder.DropIndex(
            name: "IX_ClientContacts_PrefixLookupId",
            table: "ClientContacts");

        migrationBuilder.DropIndex(
            name: "IX_ClientContacts_SuffixLookupId",
            table: "ClientContacts");

        migrationBuilder.DropColumn(
            name: "MiddleName",
            table: "ClientContacts");

        migrationBuilder.DropColumn(
            name: "Nickname",
            table: "ClientContacts");

        migrationBuilder.DropColumn(
            name: "PrefixLookupId",
            table: "ClientContacts");

        migrationBuilder.DropColumn(
            name: "SuffixLookupId",
            table: "ClientContacts");
    }
}
