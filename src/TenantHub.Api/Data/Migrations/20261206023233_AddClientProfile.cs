using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TenantHub.Api.Data.Migrations;

/// <inheritdoc />
public partial class _20261206023233_AddClientProfile : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "Alpha",
            table: "Clients",
            type: "TEXT",
            maxLength: 20,
            nullable: false,
            defaultValue: "");

        migrationBuilder.AddColumn<string>(
            name: "Branch",
            table: "Clients",
            type: "TEXT",
            maxLength: 40,
            nullable: false,
            defaultValue: "");

        migrationBuilder.AddColumn<bool>(
            name: "CreditApproved",
            table: "Clients",
            type: "INTEGER",
            nullable: false,
            defaultValue: false);

        migrationBuilder.AddColumn<bool>(
            name: "DirectHire",
            table: "Clients",
            type: "INTEGER",
            nullable: false,
            defaultValue: false);

        migrationBuilder.AddColumn<string>(
            name: "Email",
            table: "Clients",
            type: "TEXT",
            maxLength: 200,
            nullable: false,
            defaultValue: "");

        migrationBuilder.AddColumn<string>(
            name: "Fax",
            table: "Clients",
            type: "TEXT",
            maxLength: 40,
            nullable: false,
            defaultValue: "");

        migrationBuilder.AddColumn<byte[]>(
            name: "Logo",
            table: "Clients",
            type: "BLOB",
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "LogoContentType",
            table: "Clients",
            type: "TEXT",
            maxLength: 40,
            nullable: false,
            defaultValue: "");

        migrationBuilder.AddColumn<string>(
            name: "Phone",
            table: "Clients",
            type: "TEXT",
            maxLength: 40,
            nullable: false,
            defaultValue: "");

        migrationBuilder.AddColumn<bool>(
            name: "Temp",
            table: "Clients",
            type: "INTEGER",
            nullable: false,
            defaultValue: false);

        migrationBuilder.AddColumn<bool>(
            name: "TempToHire",
            table: "Clients",
            type: "INTEGER",
            nullable: false,
            defaultValue: false);

        migrationBuilder.AddColumn<string>(
            name: "Website",
            table: "Clients",
            type: "TEXT",
            maxLength: 200,
            nullable: false,
            defaultValue: "");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "Alpha",
            table: "Clients");

        migrationBuilder.DropColumn(
            name: "Branch",
            table: "Clients");

        migrationBuilder.DropColumn(
            name: "CreditApproved",
            table: "Clients");

        migrationBuilder.DropColumn(
            name: "DirectHire",
            table: "Clients");

        migrationBuilder.DropColumn(
            name: "Email",
            table: "Clients");

        migrationBuilder.DropColumn(
            name: "Fax",
            table: "Clients");

        migrationBuilder.DropColumn(
            name: "Logo",
            table: "Clients");

        migrationBuilder.DropColumn(
            name: "LogoContentType",
            table: "Clients");

        migrationBuilder.DropColumn(
            name: "Phone",
            table: "Clients");

        migrationBuilder.DropColumn(
            name: "Temp",
            table: "Clients");

        migrationBuilder.DropColumn(
            name: "TempToHire",
            table: "Clients");

        migrationBuilder.DropColumn(
            name: "Website",
            table: "Clients");
    }
}
