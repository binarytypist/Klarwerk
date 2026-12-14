using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BusinessFlow.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261214184827_AddTenantAndCustomerOwnership : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_customers_Email",
            table: "customers");

        migrationBuilder.AddColumn<Guid>(
            name: "TenantId",
            table: "customers",
            type: "uuid",
            nullable: false);

        migrationBuilder.CreateTable(
            name: "tenants",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                Slug = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_tenants", x => x.Id);
            });

        migrationBuilder.CreateIndex(
            name: "IX_customers_TenantId_Email",
            table: "customers",
            columns: new[] { "TenantId", "Email" });

        migrationBuilder.CreateIndex(
            name: "IX_tenants_Slug",
            table: "tenants",
            column: "Slug",
            unique: true);

        migrationBuilder.AddForeignKey(
            name: "FK_customers_tenants_TenantId",
            table: "customers",
            column: "TenantId",
            principalTable: "tenants",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_customers_tenants_TenantId",
            table: "customers");

        migrationBuilder.DropTable(
            name: "tenants");

        migrationBuilder.DropIndex(
            name: "IX_customers_TenantId_Email",
            table: "customers");

        migrationBuilder.DropColumn(
            name: "TenantId",
            table: "customers");

        migrationBuilder.CreateIndex(
            name: "IX_customers_Email",
            table: "customers",
            column: "Email");
    }
}
