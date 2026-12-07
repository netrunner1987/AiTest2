using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TenantHub.Api.Data.Migrations;

/// <inheritdoc />
public partial class _20261206223459_AddJobSublimit : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<int>(
            name: "Sublimit",
            table: "Jobs",
            type: "INTEGER",
            nullable: false,
            defaultValue: 0);

        migrationBuilder.Sql("UPDATE Jobs SET Sublimit = 5 WHERE JobNumber = '220014';");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "Sublimit",
            table: "Jobs");
    }
}
