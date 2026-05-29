using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MFS.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "collections");

            migrationBuilder.CreateTable(
                name: "CollectionSheets",
                schema: "collections",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SheetNo = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    CenterId = table.Column<int>(type: "int", nullable: false),
                    FieldOfficerId = table.Column<int>(type: "int", nullable: false),
                    CollectionDate = table.Column<DateOnly>(type: "date", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Version = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CollectionSheets", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CollectionEntries",
                schema: "collections",
                columns: table => new
                {
                    CollectionSheetId = table.Column<int>(type: "int", nullable: false),
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MemberId = table.Column<int>(type: "int", nullable: false),
                    LoanAccountId = table.Column<int>(type: "int", nullable: false),
                    LoanInstallment = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    SavingsDeposit = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    IsPresent = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CollectionEntries", x => new { x.CollectionSheetId, x.Id });
                    table.ForeignKey(
                        name: "FK_CollectionEntries_CollectionSheets_CollectionSheetId",
                        column: x => x.CollectionSheetId,
                        principalSchema: "collections",
                        principalTable: "CollectionSheets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CollectionEntries",
                schema: "collections");

            migrationBuilder.DropTable(
                name: "CollectionSheets",
                schema: "collections");
        }
    }
}
