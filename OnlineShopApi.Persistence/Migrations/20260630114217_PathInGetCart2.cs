using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OnlineShopApi.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class PathInGetCart2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CartItems_Assets_AssetId",
                table: "CartItems");

            migrationBuilder.DropIndex(
                name: "IX_CartItems_AssetId",
                table: "CartItems");

            migrationBuilder.DropColumn(
                name: "AssetId",
                table: "CartItems");

            migrationBuilder.AddColumn<string>(
                name: "Path",
                table: "CartItems",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Path",
                table: "CartItems");

            migrationBuilder.AddColumn<string>(
                name: "AssetId",
                table: "CartItems",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_CartItems_AssetId",
                table: "CartItems",
                column: "AssetId");

            migrationBuilder.AddForeignKey(
                name: "FK_CartItems_Assets_AssetId",
                table: "CartItems",
                column: "AssetId",
                principalTable: "Assets",
                principalColumn: "Id");
        }
    }
}
