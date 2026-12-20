using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PerFac.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddPasswordRequest : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "PasswordRequestedAt",
                table: "Users",
                type: "datetime(6)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PasswordRequestedAt",
                table: "Users");
        }
    }
}
