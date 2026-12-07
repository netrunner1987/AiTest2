using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TenantHub.Api.Data.Migrations;

/// <inheritdoc />
public partial class _20261204170643_AddClientAddress : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "Address1",
            table: "Clients",
            type: "TEXT",
            maxLength: 160,
            nullable: false,
            defaultValue: "");

        migrationBuilder.AddColumn<string>(
            name: "Address2",
            table: "Clients",
            type: "TEXT",
            maxLength: 160,
            nullable: false,
            defaultValue: "");

        migrationBuilder.AddColumn<string>(
            name: "City",
            table: "Clients",
            type: "TEXT",
            maxLength: 80,
            nullable: false,
            defaultValue: "");

        migrationBuilder.AddColumn<string>(
            name: "Country",
            table: "Clients",
            type: "TEXT",
            maxLength: 80,
            nullable: false,
            defaultValue: "");

        migrationBuilder.AddColumn<string>(
            name: "County",
            table: "Clients",
            type: "TEXT",
            maxLength: 80,
            nullable: false,
            defaultValue: "");

        migrationBuilder.AddColumn<string>(
            name: "PostalCode",
            table: "Clients",
            type: "TEXT",
            maxLength: 20,
            nullable: false,
            defaultValue: "");

        migrationBuilder.AddColumn<string>(
            name: "State",
            table: "Clients",
            type: "TEXT",
            maxLength: 40,
            nullable: false,
            defaultValue: "");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "Address1",
            table: "Clients");

        migrationBuilder.DropColumn(
            name: "Address2",
            table: "Clients");

        migrationBuilder.DropColumn(
            name: "City",
            table: "Clients");

        migrationBuilder.DropColumn(
            name: "Country",
            table: "Clients");

        migrationBuilder.DropColumn(
            name: "County",
            table: "Clients");

        migrationBuilder.DropColumn(
            name: "PostalCode",
            table: "Clients");

        migrationBuilder.DropColumn(
            name: "State",
            table: "Clients");
    }
}
