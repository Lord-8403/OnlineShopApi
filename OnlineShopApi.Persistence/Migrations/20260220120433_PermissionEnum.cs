using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OnlineShopApi.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class PermissionEnum : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ShortCut",
                table: "Permissions");

            migrationBuilder.AddColumn<int>(
                name: "Enum",
                table: "Permissions",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Enum",
                table: "Permissions");

            migrationBuilder.AddColumn<string>(
                name: "ShortCut",
                table: "Permissions",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
