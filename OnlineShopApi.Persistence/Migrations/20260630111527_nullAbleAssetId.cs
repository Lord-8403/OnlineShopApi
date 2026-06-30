using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OnlineShopApi.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class nullAbleAssetId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Categories_Assets_AssetId",
                table: "Categories");

            migrationBuilder.AlterColumn<string>(
                name: "AssetId",
                table: "Categories",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AddForeignKey(
                name: "FK_Categories_Assets_AssetId",
                table: "Categories",
                column: "AssetId",
                principalTable: "Assets",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Categories_Assets_AssetId",
                table: "Categories");

            migrationBuilder.AlterColumn<string>(
                name: "AssetId",
                table: "Categories",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Categories_Assets_AssetId",
                table: "Categories",
                column: "AssetId",
                principalTable: "Assets",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
