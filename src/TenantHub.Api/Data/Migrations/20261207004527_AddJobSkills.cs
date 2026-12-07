using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TenantHub.Api.Data.Migrations;

/// <inheritdoc />
public partial class _20261207004527_AddJobSkills : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "Skills",
            table: "Jobs",
            type: "TEXT",
            maxLength: 16000,
            nullable: false,
            defaultValue: "");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "Skills",
            table: "Jobs");
    }
}
