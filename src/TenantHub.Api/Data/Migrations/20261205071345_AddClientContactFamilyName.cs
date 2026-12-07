using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TenantHub.Api.Data.Migrations;

/// <inheritdoc />
public partial class _20261205071345_AddClientContactFamilyName : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "FamilyName",
            table: "ClientContacts",
            type: "TEXT",
            maxLength: 80,
            nullable: false,
            defaultValue: "");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "FamilyName",
            table: "ClientContacts");
    }
}
