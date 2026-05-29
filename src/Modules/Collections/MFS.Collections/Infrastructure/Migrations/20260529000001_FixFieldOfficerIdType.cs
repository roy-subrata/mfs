using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MFS.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class FixFieldOfficerIdType : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // FieldOfficerId stores a Keycloak subject claim (UUID string), not a DB integer.
            // Drop and re-add since SQL Server cannot implicitly ALTER COLUMN int -> nvarchar.
            migrationBuilder.DropColumn(
                name: "FieldOfficerId",
                schema: "collections",
                table: "CollectionSheets");

            migrationBuilder.AddColumn<string>(
                name: "FieldOfficerId",
                schema: "collections",
                table: "CollectionSheets",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FieldOfficerId",
                schema: "collections",
                table: "CollectionSheets");

            migrationBuilder.AddColumn<int>(
                name: "FieldOfficerId",
                schema: "collections",
                table: "CollectionSheets",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}
