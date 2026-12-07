using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TenantHub.Api.Data.Migrations;

/// <inheritdoc />
public partial class _20261204205153_AddTenantLocations : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "TenantLocations",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "TEXT", nullable: false),
                TenantId = table.Column<Guid>(type: "TEXT", nullable: false),
                Address1 = table.Column<string>(type: "TEXT", maxLength: 160, nullable: false),
                Address2 = table.Column<string>(type: "TEXT", maxLength: 160, nullable: false),
                City = table.Column<string>(type: "TEXT", maxLength: 80, nullable: false),
                State = table.Column<string>(type: "TEXT", maxLength: 40, nullable: false),
                PostalCode = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                Country = table.Column<string>(type: "TEXT", maxLength: 80, nullable: false),
                County = table.Column<string>(type: "TEXT", maxLength: 80, nullable: false),
                IsPrimary = table.Column<bool>(type: "INTEGER", nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_TenantLocations", x => x.Id);
                table.ForeignKey(
                    name: "FK_TenantLocations_Tenants_TenantId",
                    column: x => x.TenantId,
                    principalTable: "Tenants",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_TenantLocations_TenantId",
            table: "TenantLocations",
            column: "TenantId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "TenantLocations");
    }
}
