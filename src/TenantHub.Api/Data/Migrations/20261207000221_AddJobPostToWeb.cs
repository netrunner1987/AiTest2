using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TenantHub.Api.Data.Migrations;

/// <inheritdoc />
public partial class _20261207000221_AddJobPostToWeb : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<bool>(
            name: "PostToWeb",
            table: "Jobs",
            type: "INTEGER",
            nullable: false,
            defaultValue: false);

        migrationBuilder.Sql("""
            UPDATE Jobs SET PostToWeb = 1
            WHERE JobNumber IN ('219720', '219722', '219723', '219821', '219993', '219994', '219995', '219998', '219999', '220001', '220005', '220006', '220014', '220077');
            """);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "PostToWeb",
            table: "Jobs");
    }
}
