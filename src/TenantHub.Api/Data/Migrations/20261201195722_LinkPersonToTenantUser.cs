using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TenantHub.Api.Data.Migrations;

/// <inheritdoc />
public partial class _20261201195722_LinkPersonToTenantUser : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<Guid>(
            name: "TenantId",
            table: "Person",
            type: "TEXT",
            nullable: false,
            defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

        migrationBuilder.AddColumn<Guid>(
            name: "UserId",
            table: "Person",
            type: "TEXT",
            nullable: false,
            defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

        migrationBuilder.CreateIndex(
            name: "IX_Person_TenantId",
            table: "Person",
            column: "TenantId");

        migrationBuilder.CreateIndex(
            name: "IX_Person_UserId",
            table: "Person",
            column: "UserId",
            unique: true);

        migrationBuilder.AddForeignKey(
            name: "FK_Person_AspNetUsers_UserId",
            table: "Person",
            column: "UserId",
            principalTable: "AspNetUsers",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "FK_Person_Tenants_TenantId",
            table: "Person",
            column: "TenantId",
            principalTable: "Tenants",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Person_AspNetUsers_UserId",
            table: "Person");

        migrationBuilder.DropForeignKey(
            name: "FK_Person_Tenants_TenantId",
            table: "Person");

        migrationBuilder.DropIndex(
            name: "IX_Person_TenantId",
            table: "Person");

        migrationBuilder.DropIndex(
            name: "IX_Person_UserId",
            table: "Person");

        migrationBuilder.DropColumn(
            name: "TenantId",
            table: "Person");

        migrationBuilder.DropColumn(
            name: "UserId",
            table: "Person");
    }
}
