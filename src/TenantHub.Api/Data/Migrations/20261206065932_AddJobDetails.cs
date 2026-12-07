using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TenantHub.Api.Data.Migrations;

/// <inheritdoc />
public partial class _20261206065932_AddJobDetails : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "Details",
            table: "Jobs",
            type: "TEXT",
            nullable: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "Details",
            table: "Jobs");
    }
}
