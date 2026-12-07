using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TenantHub.Api.Data.Migrations;

/// <inheritdoc />
public partial class _20261206230136_AddJobPayAndClientIndustry : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "ClientIndustry",
            table: "Jobs",
            type: "TEXT",
            maxLength: 20,
            nullable: false,
            defaultValue: "");

        migrationBuilder.AddColumn<string>(
            name: "Markup",
            table: "Jobs",
            type: "TEXT",
            maxLength: 40,
            nullable: false,
            defaultValue: "");

        migrationBuilder.AddColumn<string>(
            name: "MaxPay",
            table: "Jobs",
            type: "TEXT",
            maxLength: 40,
            nullable: false,
            defaultValue: "");

        migrationBuilder.Sql("""
            UPDATE Jobs SET MaxPay = '$38/hr', Markup = '29%', ClientIndustry = 'PRO' WHERE JobNumber = '220014';
            UPDATE Jobs SET MaxPay = '$40/hr', Markup = '36%', ClientIndustry = 'MFG' WHERE JobNumber = '219993';
            UPDATE Jobs SET MaxPay = '$39.61/hr', Markup = '36%', ClientIndustry = 'GEN' WHERE JobNumber = '219994';
            UPDATE Jobs SET MaxPay = '$60,000/yr', Markup = '20%', ClientIndustry = 'GEN' WHERE JobNumber = '219995';
            UPDATE Jobs SET MaxPay = '$150,000/yr', Markup = '20%', ClientIndustry = 'MFG' WHERE JobNumber = '219998';
            UPDATE Jobs SET MaxPay = '$100,000/yr', Markup = '20%', ClientIndustry = 'MFG' WHERE JobNumber = '219999';
            UPDATE Jobs SET MaxPay = '$110,000/yr', Markup = '20%', ClientIndustry = 'PRO' WHERE JobNumber = '220001';
            UPDATE Jobs SET MaxPay = '$150,000/yr', Markup = '20%', ClientIndustry = 'ENG' WHERE JobNumber = '220005';
            UPDATE Jobs SET MaxPay = '$30/hr', Markup = '36%', ClientIndustry = 'GEN' WHERE JobNumber = '220006';
            UPDATE Jobs SET MaxPay = '$122,500/yr', Markup = '20%', ClientIndustry = 'MFG' WHERE JobNumber = '220077';
            UPDATE Jobs SET MaxPay = '$47/hr', Markup = '20%', ClientIndustry = 'LI' WHERE JobNumber = '219821';
            UPDATE Jobs SET MaxPay = '$20.50/hr', Markup = '36%', ClientIndustry = 'LI' WHERE JobNumber = '219720';
            UPDATE Jobs SET MaxPay = '$32/hr', Markup = '36%', ClientIndustry = 'LI' WHERE JobNumber = '219722';
            UPDATE Jobs SET MaxPay = '$40/hr', Markup = '36%', ClientIndustry = 'LI' WHERE JobNumber = '219723';
            """);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "ClientIndustry",
            table: "Jobs");

        migrationBuilder.DropColumn(
            name: "Markup",
            table: "Jobs");

        migrationBuilder.DropColumn(
            name: "MaxPay",
            table: "Jobs");
    }
}
