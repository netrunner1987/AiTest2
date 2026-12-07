using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TenantHub.Api.Data.Migrations;

/// <inheritdoc />
public partial class _20261205092726_AddJobPostingFields : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "City",
            table: "Jobs",
            type: "TEXT",
            maxLength: 80,
            nullable: false,
            defaultValue: "");

        migrationBuilder.AddColumn<string>(
            name: "Clearance",
            table: "Jobs",
            type: "TEXT",
            maxLength: 40,
            nullable: false,
            defaultValue: "");

        migrationBuilder.AddColumn<string>(
            name: "Duration",
            table: "Jobs",
            type: "TEXT",
            maxLength: 40,
            nullable: false,
            defaultValue: "");

        migrationBuilder.AddColumn<string>(
            name: "Education",
            table: "Jobs",
            type: "TEXT",
            maxLength: 40,
            nullable: false,
            defaultValue: "");

        migrationBuilder.AddColumn<string>(
            name: "Experience",
            table: "Jobs",
            type: "TEXT",
            maxLength: 40,
            nullable: false,
            defaultValue: "");

        migrationBuilder.AddColumn<string>(
            name: "Industry",
            table: "Jobs",
            type: "TEXT",
            maxLength: 20,
            nullable: false,
            defaultValue: "");

        migrationBuilder.AddColumn<string>(
            name: "JobNumber",
            table: "Jobs",
            type: "TEXT",
            maxLength: 20,
            nullable: false,
            defaultValue: "");

        migrationBuilder.AddColumn<int>(
            name: "Openings",
            table: "Jobs",
            type: "INTEGER",
            nullable: false,
            defaultValue: 1);

        migrationBuilder.AddColumn<DateTimeOffset>(
            name: "PostedAt",
            table: "Jobs",
            type: "TEXT",
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "Rate",
            table: "Jobs",
            type: "TEXT",
            maxLength: 80,
            nullable: false,
            defaultValue: "");

        migrationBuilder.AddColumn<string>(
            name: "State",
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
            name: "City",
            table: "Jobs");

        migrationBuilder.DropColumn(
            name: "Clearance",
            table: "Jobs");

        migrationBuilder.DropColumn(
            name: "Duration",
            table: "Jobs");

        migrationBuilder.DropColumn(
            name: "Education",
            table: "Jobs");

        migrationBuilder.DropColumn(
            name: "Experience",
            table: "Jobs");

        migrationBuilder.DropColumn(
            name: "Industry",
            table: "Jobs");

        migrationBuilder.DropColumn(
            name: "JobNumber",
            table: "Jobs");

        migrationBuilder.DropColumn(
            name: "Openings",
            table: "Jobs");

        migrationBuilder.DropColumn(
            name: "PostedAt",
            table: "Jobs");

        migrationBuilder.DropColumn(
            name: "Rate",
            table: "Jobs");

        migrationBuilder.DropColumn(
            name: "State",
            table: "Jobs");
    }
}
