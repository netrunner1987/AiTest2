using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TenantHub.Api.Data.Migrations;

/// <inheritdoc />
public partial class _20261206033122_AddClientContactAndColor : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "Color",
            table: "Clients",
            type: "TEXT",
            maxLength: 7,
            nullable: false,
            defaultValue: "");

        migrationBuilder.AddColumn<Guid>(
            name: "ContactPersonId",
            table: "Clients",
            type: "TEXT",
            nullable: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "Color",
            table: "Clients");

        migrationBuilder.DropColumn(
            name: "ContactPersonId",
            table: "Clients");
    }
}
