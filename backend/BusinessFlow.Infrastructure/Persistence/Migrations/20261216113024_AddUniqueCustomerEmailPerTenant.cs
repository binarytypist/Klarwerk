
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BusinessFlow.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261216113024_AddUniqueCustomerEmailPerTenant : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_customers_TenantId_Email",
            table: "customers");

        // Normalize existing email addresses before enforcing uniqueness.
        migrationBuilder.Sql(
            """
            UPDATE customers
            SET "Email" = LOWER(BTRIM("Email"));
            """);

        migrationBuilder.CreateIndex(
            name: "IX_customers_TenantId_Email",
            table: "customers",
            columns: new[] { "TenantId", "Email" },
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_customers_TenantId_Email",
            table: "customers");

        migrationBuilder.CreateIndex(
            name: "IX_customers_TenantId_Email",
            table: "customers",
            columns: new[] { "TenantId", "Email" });
    }
}
