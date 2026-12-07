using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TenantHub.Api.Data.Migrations;

/// <inheritdoc />
public partial class _20261206071345_AddJobOrderFields : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "CreateDate",
            table: "Jobs",
            type: "TEXT",
            maxLength: 20,
            nullable: false,
            defaultValue: "");

        migrationBuilder.AddColumn<string>(
            name: "DefaultPay",
            table: "Jobs",
            type: "TEXT",
            maxLength: 40,
            nullable: false,
            defaultValue: "");

        migrationBuilder.AddColumn<string>(
            name: "Pay2",
            table: "Jobs",
            type: "TEXT",
            maxLength: 40,
            nullable: false,
            defaultValue: "");

        migrationBuilder.AddColumn<int>(
            name: "RemainingQuantity",
            table: "Jobs",
            type: "INTEGER",
            nullable: false,
            defaultValue: 0);

        migrationBuilder.AddColumn<string>(
            name: "ReqNumber",
            table: "Jobs",
            type: "TEXT",
            maxLength: 40,
            nullable: false,
            defaultValue: "");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "CreateDate",
            table: "Jobs");

        migrationBuilder.DropColumn(
            name: "DefaultPay",
            table: "Jobs");

        migrationBuilder.DropColumn(
            name: "Pay2",
            table: "Jobs");

        migrationBuilder.DropColumn(
            name: "RemainingQuantity",
            table: "Jobs");

        migrationBuilder.DropColumn(
            name: "ReqNumber",
            table: "Jobs");
    }
}
