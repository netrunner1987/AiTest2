using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TenantHub.Api.Data.Migrations;

/// <inheritdoc />
public partial class _20261206224756_AddJobReportAndPositions : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "Positions",
            table: "Jobs",
            type: "TEXT",
            maxLength: 200,
            nullable: false,
            defaultValue: "");

        migrationBuilder.AddColumn<Guid>(
            name: "ReportToContactId",
            table: "Jobs",
            type: "TEXT",
            nullable: true);

        migrationBuilder.Sql("""
            UPDATE Jobs SET Positions = 'ADMNHR' WHERE JobNumber = '220014';
            UPDATE Jobs SET Positions = 'INSP' WHERE JobNumber = '219993';
            UPDATE Jobs SET Positions = 'ANSTIC' WHERE JobNumber = '219994';
            UPDATE Jobs SET Positions = 'EXPEDITOR' WHERE JobNumber = '219995';
            UPDATE Jobs SET Positions = 'MGROPS' WHERE JobNumber = '219998';
            UPDATE Jobs SET Positions = 'PLANPRDN' WHERE JobNumber = '219999';
            UPDATE Jobs SET Positions = 'BUY' WHERE JobNumber = '220001';
            UPDATE Jobs SET Positions = 'ENGMANUF' WHERE JobNumber = '220005';
            UPDATE Jobs SET Positions = 'WAREHSE' WHERE JobNumber = '220006';
            UPDATE Jobs SET Positions = 'SPECCOM' WHERE JobNumber = '220077';
            UPDATE Jobs SET Positions = 'MACHCNC' WHERE JobNumber IN ('219821', '219720', '219722', '219723');
            UPDATE Jobs SET ReportToContactId = '694BC4FD-3A95-4E10-A316-ADE869A81D55'
            WHERE JobNumber IN ('220014', '219993', '219994', '219995', '219998', '219999', '220001', '220005', '220006', '220077', '219821', '219720', '219722', '219723');
            """);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "Positions",
            table: "Jobs");

        migrationBuilder.DropColumn(
            name: "ReportToContactId",
            table: "Jobs");
    }
}
