using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MFS.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddSeqAndUniqueSheetIndex : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateSequence(
                name: "seq_sheet_no",
                schema: "collections");

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                schema: "collections",
                table: "CollectionSheets",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "UX_CollectionSheets_TenantId_CenterId_Date",
                schema: "collections",
                table: "CollectionSheets",
                columns: new[] { "TenantId", "CenterId", "CollectionDate" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "UX_CollectionSheets_TenantId_CenterId_Date",
                schema: "collections",
                table: "CollectionSheets");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                schema: "collections",
                table: "CollectionSheets");

            migrationBuilder.DropSequence(
                name: "seq_sheet_no",
                schema: "collections");
        }
    }
}
