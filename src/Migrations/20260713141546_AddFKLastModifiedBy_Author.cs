using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BookApi.Migrations
{
    /// <inheritdoc />
    public partial class AddFKLastModifiedBy_Author : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Authors_Users_LastModifiedByUserId",
                table: "Authors");

            migrationBuilder.DropIndex(
                name: "IX_Authors_LastModifiedByUserId",
                table: "Authors");

            migrationBuilder.DropColumn(
                name: "LastModifiedByUserId",
                table: "Authors");

            migrationBuilder.CreateIndex(
                name: "IX_Authors_LastModifiedBy",
                table: "Authors",
                column: "LastModifiedBy");

            migrationBuilder.AddForeignKey(
                name: "FK_Authors_Users_LastModifiedBy",
                table: "Authors",
                column: "LastModifiedBy",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Authors_Users_LastModifiedBy",
                table: "Authors");

            migrationBuilder.DropIndex(
                name: "IX_Authors_LastModifiedBy",
                table: "Authors");

            migrationBuilder.AddColumn<Guid>(
                name: "LastModifiedByUserId",
                table: "Authors",
                type: "TEXT",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_Authors_LastModifiedByUserId",
                table: "Authors",
                column: "LastModifiedByUserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Authors_Users_LastModifiedByUserId",
                table: "Authors",
                column: "LastModifiedByUserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
