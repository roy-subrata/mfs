using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MFS.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddNidUniqueIndex : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Drop the old non-unique NationalId index
            migrationBuilder.DropIndex(
                name: "IX_Members_NationalId",
                schema: "members",
                table: "Members");

            // Add composite unique index: one NID per tenant
            migrationBuilder.CreateIndex(
                name: "UX_Members_TenantId_NationalId",
                schema: "members",
                table: "Members",
                columns: new[] { "TenantId", "NationalId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "UX_Members_TenantId_NationalId",
                schema: "members",
                table: "Members");

            migrationBuilder.CreateIndex(
                name: "IX_Members_NationalId",
                schema: "members",
                table: "Members",
                column: "NationalId");
        }
    }
}
