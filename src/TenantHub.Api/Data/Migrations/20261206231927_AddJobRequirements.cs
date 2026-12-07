using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TenantHub.Api.Data.Migrations;

/// <inheritdoc />
public partial class _20261206231927_AddJobRequirements : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<bool>(
            name: "BackgroundCheck",
            table: "Jobs",
            type: "INTEGER",
            nullable: false,
            defaultValue: false);

        migrationBuilder.AddColumn<bool>(
            name: "DrugScreen",
            table: "Jobs",
            type: "INTEGER",
            nullable: false,
            defaultValue: false);

        migrationBuilder.AddColumn<string>(
            name: "LocationCode",
            table: "Jobs",
            type: "TEXT",
            maxLength: 40,
            nullable: false,
            defaultValue: "");

        migrationBuilder.AddColumn<string>(
            name: "Major",
            table: "Jobs",
            type: "TEXT",
            maxLength: 80,
            nullable: false,
            defaultValue: "");

        migrationBuilder.AddColumn<bool>(
            name: "NonBenefitted",
            table: "Jobs",
            type: "INTEGER",
            nullable: false,
            defaultValue: false);

        migrationBuilder.AddColumn<bool>(
            name: "OtExempt",
            table: "Jobs",
            type: "INTEGER",
            nullable: false,
            defaultValue: false);

        migrationBuilder.AddColumn<bool>(
            name: "TempOrPerm",
            table: "Jobs",
            type: "INTEGER",
            nullable: false,
            defaultValue: false);

        migrationBuilder.AddColumn<bool>(
            name: "UsCitizen",
            table: "Jobs",
            type: "INTEGER",
            nullable: false,
            defaultValue: false);

        migrationBuilder.AddColumn<bool>(
            name: "UsPerson",
            table: "Jobs",
            type: "INTEGER",
            nullable: false,
            defaultValue: false);

        migrationBuilder.Sql("""
            UPDATE Jobs SET LocationCode = 'CALA', Major = '', UsPerson = 0, UsCitizen = 1, BackgroundCheck = 1, DrugScreen = 1, OtExempt = 0, NonBenefitted = 1, TempOrPerm = 0
            WHERE JobNumber IN ('219720', '219722', '219723', '219994', '219999', '220006', '220014');
            UPDATE Jobs SET LocationCode = 'CALA', Major = '', UsPerson = 0, UsCitizen = 1, BackgroundCheck = 0, DrugScreen = 0, OtExempt = 0, NonBenefitted = 0, TempOrPerm = 1
            WHERE JobNumber = '219821';
            UPDATE Jobs SET LocationCode = 'CALA', Major = '', UsPerson = 0, UsCitizen = 0, BackgroundCheck = 0, DrugScreen = 0, OtExempt = 0, NonBenefitted = 0, TempOrPerm = 1
            WHERE JobNumber = '219993';
            UPDATE Jobs SET LocationCode = 'CALA', Major = '', UsPerson = 0, UsCitizen = 1, BackgroundCheck = 1, DrugScreen = 1, OtExempt = 0, NonBenefitted = 1, TempOrPerm = 1
            WHERE JobNumber IN ('219995', '219998');
            UPDATE Jobs SET LocationCode = 'CALA', Major = '', UsPerson = 0, UsCitizen = 1, BackgroundCheck = 1, DrugScreen = 1, OtExempt = 0, NonBenefitted = 0, TempOrPerm = 0
            WHERE JobNumber = '220001';
            UPDATE Jobs SET LocationCode = 'CALA', Major = '', UsPerson = 0, UsCitizen = 1, BackgroundCheck = 1, DrugScreen = 1, OtExempt = 0, NonBenefitted = 0, TempOrPerm = 1
            WHERE JobNumber IN ('220005', '220077');
            """);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "BackgroundCheck",
            table: "Jobs");

        migrationBuilder.DropColumn(
            name: "DrugScreen",
            table: "Jobs");

        migrationBuilder.DropColumn(
            name: "LocationCode",
            table: "Jobs");

        migrationBuilder.DropColumn(
            name: "Major",
            table: "Jobs");

        migrationBuilder.DropColumn(
            name: "NonBenefitted",
            table: "Jobs");

        migrationBuilder.DropColumn(
            name: "OtExempt",
            table: "Jobs");

        migrationBuilder.DropColumn(
            name: "TempOrPerm",
            table: "Jobs");

        migrationBuilder.DropColumn(
            name: "UsCitizen",
            table: "Jobs");

        migrationBuilder.DropColumn(
            name: "UsPerson",
            table: "Jobs");
    }
}
