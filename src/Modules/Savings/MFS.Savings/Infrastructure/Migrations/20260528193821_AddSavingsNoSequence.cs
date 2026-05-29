using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MFS.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddSavingsNoSequence : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateSequence(
                name: "seq_savings_no",
                schema: "savings");

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                schema: "savings",
                table: "SavingsAccounts",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                schema: "savings",
                table: "SavingsAccounts");

            migrationBuilder.DropSequence(
                name: "seq_savings_no",
                schema: "savings");
        }
    }
}
