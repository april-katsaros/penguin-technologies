using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ITDesk.Migrations
{
    /// <inheritdoc />
    public partial class RouteResults : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RouteResult_Events_RemoteEventId",
                table: "RouteResult");

            migrationBuilder.DropPrimaryKey(
                name: "PK_RouteResult",
                table: "RouteResult");

            migrationBuilder.RenameTable(
                name: "RouteResult",
                newName: "RouteResults");

            migrationBuilder.RenameIndex(
                name: "IX_RouteResult_RemoteEventId",
                table: "RouteResults",
                newName: "IX_RouteResults_RemoteEventId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_RouteResults",
                table: "RouteResults",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_RouteResults_Events_RemoteEventId",
                table: "RouteResults",
                column: "RemoteEventId",
                principalTable: "Events",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RouteResults_Events_RemoteEventId",
                table: "RouteResults");

            migrationBuilder.DropPrimaryKey(
                name: "PK_RouteResults",
                table: "RouteResults");

            migrationBuilder.RenameTable(
                name: "RouteResults",
                newName: "RouteResult");

            migrationBuilder.RenameIndex(
                name: "IX_RouteResults_RemoteEventId",
                table: "RouteResult",
                newName: "IX_RouteResult_RemoteEventId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_RouteResult",
                table: "RouteResult",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_RouteResult_Events_RemoteEventId",
                table: "RouteResult",
                column: "RemoteEventId",
                principalTable: "Events",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
