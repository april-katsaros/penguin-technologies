using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ITDesk.Migrations
{
    /// <inheritdoc />
    public partial class PasswordFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<byte[]>(
                name: "Hash",
                table: "Passwords",
                type: "bytea",
                nullable: false,
                defaultValue: new byte[0]);

            migrationBuilder.AddColumn<byte[]>(
                name: "Salt",
                table: "Passwords",
                type: "bytea",
                nullable: false,
                defaultValue: new byte[0]);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Hash",
                table: "Passwords");

            migrationBuilder.DropColumn(
                name: "Salt",
                table: "Passwords");
        }
    }
}
