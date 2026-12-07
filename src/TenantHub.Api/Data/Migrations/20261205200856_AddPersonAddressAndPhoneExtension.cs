using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TenantHub.Api.Data.Migrations;

/// <inheritdoc />
public partial class _20261205200856_AddPersonAddressAndPhoneExtension : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "Extension",
            table: "Phone",
            type: "TEXT",
            maxLength: 20,
            nullable: false,
            defaultValue: "");

        migrationBuilder.AddColumn<string>(
            name: "Address1",
            table: "Person",
            type: "TEXT",
            maxLength: 160,
            nullable: false,
            defaultValue: "");

        migrationBuilder.AddColumn<string>(
            name: "Address2",
            table: "Person",
            type: "TEXT",
            maxLength: 160,
            nullable: false,
            defaultValue: "");

        migrationBuilder.AddColumn<string>(
            name: "City",
            table: "Person",
            type: "TEXT",
            maxLength: 80,
            nullable: false,
            defaultValue: "");

        migrationBuilder.AddColumn<string>(
            name: "Country",
            table: "Person",
            type: "TEXT",
            maxLength: 80,
            nullable: false,
            defaultValue: "");

        migrationBuilder.AddColumn<string>(
            name: "County",
            table: "Person",
            type: "TEXT",
            maxLength: 80,
            nullable: false,
            defaultValue: "");

        migrationBuilder.AddColumn<string>(
            name: "PostalCode",
            table: "Person",
            type: "TEXT",
            maxLength: 20,
            nullable: false,
            defaultValue: "");

        migrationBuilder.AddColumn<string>(
            name: "State",
            table: "Person",
            type: "TEXT",
            maxLength: 40,
            nullable: false,
            defaultValue: "");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "Extension",
            table: "Phone");

        migrationBuilder.DropColumn(
            name: "Address1",
            table: "Person");

        migrationBuilder.DropColumn(
            name: "Address2",
            table: "Person");

        migrationBuilder.DropColumn(
            name: "City",
            table: "Person");

        migrationBuilder.DropColumn(
            name: "Country",
            table: "Person");

        migrationBuilder.DropColumn(
            name: "County",
            table: "Person");

        migrationBuilder.DropColumn(
            name: "PostalCode",
            table: "Person");

        migrationBuilder.DropColumn(
            name: "State",
            table: "Person");
    }
}
