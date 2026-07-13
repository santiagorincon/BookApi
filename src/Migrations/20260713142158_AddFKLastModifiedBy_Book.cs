using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BookApi.Migrations
{
    /// <inheritdoc />
    public partial class AddFKLastModifiedBy_Book : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Books_Users_LastModifiedByUserId",
                table: "Books");

            migrationBuilder.DropIndex(
                name: "IX_Books_LastModifiedByUserId",
                table: "Books");

            migrationBuilder.DropColumn(
                name: "LastModifiedByUserId",
                table: "Books");

            migrationBuilder.CreateIndex(
                name: "IX_Books_LastModifiedBy",
                table: "Books",
                column: "LastModifiedBy");

            migrationBuilder.AddForeignKey(
                name: "FK_Books_Users_LastModifiedBy",
                table: "Books",
                column: "LastModifiedBy",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Books_Users_LastModifiedBy",
                table: "Books");

            migrationBuilder.DropIndex(
                name: "IX_Books_LastModifiedBy",
                table: "Books");

            migrationBuilder.AddColumn<Guid>(
                name: "LastModifiedByUserId",
                table: "Books",
                type: "TEXT",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_Books_LastModifiedByUserId",
                table: "Books",
                column: "LastModifiedByUserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Books_Users_LastModifiedByUserId",
                table: "Books",
                column: "LastModifiedByUserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
