using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MFS.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddVoucherSeqAndConcurrency : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateSequence(
                name: "seq_voucher_no",
                schema: "accounting");

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                schema: "accounting",
                table: "JournalEntries",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                schema: "accounting",
                table: "ChartOfAccounts",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                schema: "accounting",
                table: "JournalEntries");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                schema: "accounting",
                table: "ChartOfAccounts");

            migrationBuilder.DropSequence(
                name: "seq_voucher_no",
                schema: "accounting");
        }
    }
}
