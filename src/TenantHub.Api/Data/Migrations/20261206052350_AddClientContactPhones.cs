using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TenantHub.Api.Data.Migrations;

/// <inheritdoc />
public partial class _20261206052350_AddClientContactPhones : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "ClientContactPhone",
            columns: table => new
            {
                PhoneId = table.Column<Guid>(type: "TEXT", nullable: false),
                ClientContactId = table.Column<Guid>(type: "TEXT", nullable: false),
                TenantId = table.Column<Guid>(type: "TEXT", nullable: false),
                PhoneTypeLookupId = table.Column<int>(type: "INTEGER", nullable: false),
                AreaCode = table.Column<string>(type: "TEXT", maxLength: 10, nullable: false),
                PhoneNumber = table.Column<string>(type: "TEXT", maxLength: 30, nullable: false),
                Extension = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                CreatedDate = table.Column<DateTimeOffset>(type: "TEXT", nullable: false),
                IsActive = table.Column<bool>(type: "INTEGER", nullable: false, defaultValue: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ClientContactPhone", x => x.PhoneId);
                table.ForeignKey(
                    name: "FK_ClientContactPhone_ClientContacts_ClientContactId",
                    column: x => x.ClientContactId,
                    principalTable: "ClientContacts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_ClientContactPhone_GlobalLookup_PhoneTypeLookupId",
                    column: x => x.PhoneTypeLookupId,
                    principalTable: "GlobalLookup",
                    principalColumn: "LookupId",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_ClientContactPhone_Tenants_TenantId",
                    column: x => x.TenantId,
                    principalTable: "Tenants",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "IX_ClientContactPhone_ClientContactId",
            table: "ClientContactPhone",
            column: "ClientContactId");

        migrationBuilder.CreateIndex(
            name: "IX_ClientContactPhone_PhoneTypeLookupId",
            table: "ClientContactPhone",
            column: "PhoneTypeLookupId");

        migrationBuilder.CreateIndex(
            name: "IX_ClientContactPhone_TenantId",
            table: "ClientContactPhone",
            column: "TenantId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "ClientContactPhone");
    }
}
