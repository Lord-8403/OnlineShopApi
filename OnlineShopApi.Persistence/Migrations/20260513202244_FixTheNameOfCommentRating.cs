using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OnlineShopApi.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class FixTheNameOfCommentRating : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_CommentRatings_UserId",
                table: "CommentRatings");

            migrationBuilder.RenameColumn(
                name: "Rating",
                table: "CommentRatings",
                newName: "Rate");

            migrationBuilder.RenameIndex(
                name: "IX_CommentRatings_ProductId_Rating",
                table: "CommentRatings",
                newName: "IX_CommentRatings_ProductId_Rate");

            migrationBuilder.AddColumn<DateTime>(
                name: "Updatetime",
                table: "CommentRatings",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.CreateIndex(
                name: "IX_CommentRatings_UserId",
                table: "CommentRatings",
                column: "UserId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_CommentRatings_UserId",
                table: "CommentRatings");

            migrationBuilder.DropColumn(
                name: "Updatetime",
                table: "CommentRatings");

            migrationBuilder.RenameColumn(
                name: "Rate",
                table: "CommentRatings",
                newName: "Rating");

            migrationBuilder.RenameIndex(
                name: "IX_CommentRatings_ProductId_Rate",
                table: "CommentRatings",
                newName: "IX_CommentRatings_ProductId_Rating");

            migrationBuilder.CreateIndex(
                name: "IX_CommentRatings_UserId",
                table: "CommentRatings",
                column: "UserId");
        }
    }
}
