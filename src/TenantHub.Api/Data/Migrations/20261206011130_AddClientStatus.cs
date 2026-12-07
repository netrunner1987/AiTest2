using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TenantHub.Api.Data.Migrations;

/// <inheritdoc />
public partial class _20261206011130_AddClientStatus : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "Status",
            table: "Clients",
            type: "TEXT",
            maxLength: 20,
            nullable: false,
            defaultValue: "Active");

        migrationBuilder.Sql("UPDATE Clients SET Status = 'Inactive' WHERE IsActive = 0;");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "Status",
            table: "Clients");
    }
}
