using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Scandinavian_Food.Migrations
{
    /// <inheritdoc />
    public partial class DeletedUsersKeepContent : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ForumPosts_AspNetUsers_PosterId",
                table: "ForumPosts");

            migrationBuilder.DropForeignKey(
                name: "FK_ForumRating_AspNetUsers_RaterId",
                table: "ForumRating");

            migrationBuilder.DropForeignKey(
                name: "FK_ForumReply_AspNetUsers_ReplierId",
                table: "ForumReply");

            migrationBuilder.AddForeignKey(
                name: "FK_ForumPosts_AspNetUsers_PosterId",
                table: "ForumPosts",
                column: "PosterId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_ForumRating_AspNetUsers_RaterId",
                table: "ForumRating",
                column: "RaterId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_ForumReply_AspNetUsers_ReplierId",
                table: "ForumReply",
                column: "ReplierId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ForumPosts_AspNetUsers_PosterId",
                table: "ForumPosts");

            migrationBuilder.DropForeignKey(
                name: "FK_ForumRating_AspNetUsers_RaterId",
                table: "ForumRating");

            migrationBuilder.DropForeignKey(
                name: "FK_ForumReply_AspNetUsers_ReplierId",
                table: "ForumReply");

            migrationBuilder.AddForeignKey(
                name: "FK_ForumPosts_AspNetUsers_PosterId",
                table: "ForumPosts",
                column: "PosterId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ForumRating_AspNetUsers_RaterId",
                table: "ForumRating",
                column: "RaterId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ForumReply_AspNetUsers_ReplierId",
                table: "ForumReply",
                column: "ReplierId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");
        }
    }
}
