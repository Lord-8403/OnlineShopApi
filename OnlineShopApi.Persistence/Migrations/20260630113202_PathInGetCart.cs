using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OnlineShopApi.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class PathInGetCart : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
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
        }
    }
}
