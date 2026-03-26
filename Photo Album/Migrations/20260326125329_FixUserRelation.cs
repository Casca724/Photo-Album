using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Photo_Album.Migrations
{
    /// <inheritdoc />
    public partial class FixUserRelation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CreatedByUserId",
                table: "Photos",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "Albums",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "CreatedByUserId",
                table: "Albums",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Photos_CreatedByUserId",
                table: "Photos",
                column: "CreatedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Albums_CreatedByUserId",
                table: "Albums",
                column: "CreatedByUserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Albums_AspNetUsers_CreatedByUserId",
                table: "Albums",
                column: "CreatedByUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Photos_AspNetUsers_CreatedByUserId",
                table: "Photos",
                column: "CreatedByUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Albums_AspNetUsers_CreatedByUserId",
                table: "Albums");

            migrationBuilder.DropForeignKey(
                name: "FK_Photos_AspNetUsers_CreatedByUserId",
                table: "Photos");

            migrationBuilder.DropIndex(
                name: "IX_Photos_CreatedByUserId",
                table: "Photos");

            migrationBuilder.DropIndex(
                name: "IX_Albums_CreatedByUserId",
                table: "Albums");

            migrationBuilder.DropColumn(
                name: "CreatedByUserId",
                table: "Photos");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "Albums");

            migrationBuilder.DropColumn(
                name: "CreatedByUserId",
                table: "Albums");
        }
    }
}
