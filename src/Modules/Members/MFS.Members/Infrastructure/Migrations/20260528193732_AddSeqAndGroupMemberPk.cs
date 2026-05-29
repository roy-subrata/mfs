using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MFS.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddSeqAndGroupMemberPk : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Members_NationalId",
                schema: "members",
                table: "Members");

            migrationBuilder.DropPrimaryKey(
                name: "PK_GroupMembers",
                schema: "members",
                table: "GroupMembers");

            migrationBuilder.DropColumn(
                name: "Id",
                schema: "members",
                table: "GroupMembers");

            migrationBuilder.CreateSequence(
                name: "seq_member_code",
                schema: "members");

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                schema: "members",
                table: "Members",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                schema: "members",
                table: "Groups",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                schema: "members",
                table: "Centers",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddPrimaryKey(
                name: "PK_GroupMembers",
                schema: "members",
                table: "GroupMembers",
                columns: new[] { "GroupId", "MemberId" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_GroupMembers",
                schema: "members",
                table: "GroupMembers");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                schema: "members",
                table: "Members");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                schema: "members",
                table: "Groups");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                schema: "members",
                table: "Centers");

            migrationBuilder.DropSequence(
                name: "seq_member_code",
                schema: "members");

            migrationBuilder.AddColumn<int>(
                name: "Id",
                schema: "members",
                table: "GroupMembers",
                type: "int",
                nullable: false,
                defaultValue: 0)
                .Annotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AddPrimaryKey(
                name: "PK_GroupMembers",
                schema: "members",
                table: "GroupMembers",
                columns: new[] { "GroupId", "Id" });

            migrationBuilder.CreateIndex(
                name: "IX_Members_NationalId",
                schema: "members",
                table: "Members",
                column: "NationalId");
        }
    }
}
