using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OnlineShopApi.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddShortCutToPermissionTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ShortCut",
                table: "Permissions",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ShortCut",
                table: "Permissions");
        }
    }
}
