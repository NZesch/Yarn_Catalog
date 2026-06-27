using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace backend.Migrations
{
    /// <inheritdoc />
    public partial class addusertousersyarns : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_UsersYarn_Users_UserId",
                table: "UsersYarn");

            migrationBuilder.DropForeignKey(
                name: "FK_UsersYarn_Yarns_YarnId",
                table: "UsersYarn");

            migrationBuilder.DropPrimaryKey(
                name: "PK_UsersYarn",
                table: "UsersYarn");

            migrationBuilder.RenameTable(
                name: "UsersYarn",
                newName: "UsersYarns");

            migrationBuilder.RenameIndex(
                name: "IX_UsersYarn_YarnId",
                table: "UsersYarns",
                newName: "IX_UsersYarns_YarnId");

            migrationBuilder.RenameIndex(
                name: "IX_UsersYarn_UserId",
                table: "UsersYarns",
                newName: "IX_UsersYarns_UserId");

            migrationBuilder.AlterColumn<Guid>(
                name: "UserId",
                table: "UsersYarns",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldNullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_UsersYarns",
                table: "UsersYarns",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_UsersYarns_Users_UserId",
                table: "UsersYarns",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_UsersYarns_Yarns_YarnId",
                table: "UsersYarns",
                column: "YarnId",
                principalTable: "Yarns",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_UsersYarns_Users_UserId",
                table: "UsersYarns");

            migrationBuilder.DropForeignKey(
                name: "FK_UsersYarns_Yarns_YarnId",
                table: "UsersYarns");

            migrationBuilder.DropPrimaryKey(
                name: "PK_UsersYarns",
                table: "UsersYarns");

            migrationBuilder.RenameTable(
                name: "UsersYarns",
                newName: "UsersYarn");

            migrationBuilder.RenameIndex(
                name: "IX_UsersYarns_YarnId",
                table: "UsersYarn",
                newName: "IX_UsersYarn_YarnId");

            migrationBuilder.RenameIndex(
                name: "IX_UsersYarns_UserId",
                table: "UsersYarn",
                newName: "IX_UsersYarn_UserId");

            migrationBuilder.AlterColumn<Guid>(
                name: "UserId",
                table: "UsersYarn",
                type: "uuid",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uuid");

            migrationBuilder.AddPrimaryKey(
                name: "PK_UsersYarn",
                table: "UsersYarn",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_UsersYarn_Users_UserId",
                table: "UsersYarn",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_UsersYarn_Yarns_YarnId",
                table: "UsersYarn",
                column: "YarnId",
                principalTable: "Yarns",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
