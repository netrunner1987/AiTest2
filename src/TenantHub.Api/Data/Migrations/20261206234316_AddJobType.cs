using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TenantHub.Api.Data.Migrations;

/// <inheritdoc />
public partial class _20261206234316_AddJobType : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "JobType",
            table: "Jobs",
            type: "TEXT",
            maxLength: 40,
            nullable: false,
            defaultValue: "");

        migrationBuilder.Sql("""
            UPDATE Jobs SET JobType = 'Temporary'
            WHERE JobNumber IN ('220014', '219993', '219994', '219995', '219998', '219999', '220001', '220005', '220006', '220077', '219821', '219720', '219722', '219723');
            """);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "JobType",
            table: "Jobs");
    }
}
