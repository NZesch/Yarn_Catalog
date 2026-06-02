using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace backend.Migrations
{
    /// <inheritdoc />
    public partial class yarndetails : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Amount",
                table: "Yarns",
                newName: "Yards");

            migrationBuilder.AddColumn<string>(
                name: "Brand",
                table: "Yarns",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "Weight",
                table: "Yarns",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "YarnType",
                table: "Yarns",
                type: "text",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Brand",
                table: "Yarns");

            migrationBuilder.DropColumn(
                name: "Weight",
                table: "Yarns");

            migrationBuilder.DropColumn(
                name: "YarnType",
                table: "Yarns");

            migrationBuilder.RenameColumn(
                name: "Yards",
                table: "Yarns",
                newName: "Amount");
        }
    }
}
