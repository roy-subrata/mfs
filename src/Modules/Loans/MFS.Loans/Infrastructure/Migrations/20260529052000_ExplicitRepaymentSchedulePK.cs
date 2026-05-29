using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MFS.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class ExplicitRepaymentSchedulePK : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Change RepaymentSchedule PK from shadow IDENTITY (LoanAccountId, Id)
            // to explicit business key (LoanAccountId, InstallmentNo).
            // SQL Server requires drop + recreate when removing IDENTITY from a column.

            migrationBuilder.DropForeignKey(
                name: "FK_RepaymentSchedule_LoanAccounts_LoanAccountId",
                schema: "loans",
                table: "RepaymentSchedule");

            migrationBuilder.DropPrimaryKey(
                name: "PK_RepaymentSchedule",
                schema: "loans",
                table: "RepaymentSchedule");

            migrationBuilder.DropColumn(
                name: "Id",
                schema: "loans",
                table: "RepaymentSchedule");

            migrationBuilder.AddPrimaryKey(
                name: "PK_RepaymentSchedule",
                schema: "loans",
                table: "RepaymentSchedule",
                columns: new[] { "LoanAccountId", "InstallmentNo" });

            migrationBuilder.AddForeignKey(
                name: "FK_RepaymentSchedule_LoanAccounts_LoanAccountId",
                schema: "loans",
                table: "RepaymentSchedule",
                column: "LoanAccountId",
                principalSchema: "loans",
                principalTable: "LoanAccounts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RepaymentSchedule_LoanAccounts_LoanAccountId",
                schema: "loans",
                table: "RepaymentSchedule");

            migrationBuilder.DropPrimaryKey(
                name: "PK_RepaymentSchedule",
                schema: "loans",
                table: "RepaymentSchedule");

            migrationBuilder.AddColumn<int>(
                name: "Id",
                schema: "loans",
                table: "RepaymentSchedule",
                type: "int",
                nullable: false,
                defaultValue: 0)
                .Annotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AddPrimaryKey(
                name: "PK_RepaymentSchedule",
                schema: "loans",
                table: "RepaymentSchedule",
                columns: new[] { "LoanAccountId", "Id" });

            migrationBuilder.AddForeignKey(
                name: "FK_RepaymentSchedule_LoanAccounts_LoanAccountId",
                schema: "loans",
                table: "RepaymentSchedule",
                column: "LoanAccountId",
                principalSchema: "loans",
                principalTable: "LoanAccounts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
