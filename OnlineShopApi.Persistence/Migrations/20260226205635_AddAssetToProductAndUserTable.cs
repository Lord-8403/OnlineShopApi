using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OnlineShopApi.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddAssetToProductAndUserTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AssetId",
                table: "Users",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "AssetId",
                table: "Products",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_Users_AssetId",
                table: "Users",
                column: "AssetId");

            migrationBuilder.CreateIndex(
                name: "IX_Products_AssetId",
                table: "Products",
                column: "AssetId");

            migrationBuilder.AddForeignKey(
                name: "FK_Products_Assets_AssetId",
                table: "Products",
                column: "AssetId",
                principalTable: "Assets",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Users_Assets_AssetId",
                table: "Users",
                column: "AssetId",
                principalTable: "Assets",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Products_Assets_AssetId",
                table: "Products");

            migrationBuilder.DropForeignKey(
                name: "FK_Users_Assets_AssetId",
                table: "Users");

            migrationBuilder.DropIndex(
                name: "IX_Users_AssetId",
                table: "Users");

            migrationBuilder.DropIndex(
                name: "IX_Products_AssetId",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "AssetId",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "AssetId",
                table: "Products");
        }
    }
}
