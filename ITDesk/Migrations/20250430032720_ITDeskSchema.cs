using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ITDesk.Migrations
{
    /// <inheritdoc />
    public partial class ITDeskSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "itdesk");

            migrationBuilder.RenameTable(
                name: "WorkTime",
                newName: "WorkTime",
                newSchema: "itdesk");

            migrationBuilder.RenameTable(
                name: "Users",
                newName: "Users",
                newSchema: "itdesk");

            migrationBuilder.RenameTable(
                name: "Tasks",
                newName: "Tasks",
                newSchema: "itdesk");

            migrationBuilder.RenameTable(
                name: "RouteResults",
                newName: "RouteResults",
                newSchema: "itdesk");

            migrationBuilder.RenameTable(
                name: "Reviews",
                newName: "Reviews",
                newSchema: "itdesk");

            migrationBuilder.RenameTable(
                name: "ResourceWorkTime",
                newName: "ResourceWorkTime",
                newSchema: "itdesk");

            migrationBuilder.RenameTable(
                name: "Resources",
                newName: "Resources",
                newSchema: "itdesk");

            migrationBuilder.RenameTable(
                name: "ProductInfos",
                newName: "ProductInfos",
                newSchema: "itdesk");

            migrationBuilder.RenameTable(
                name: "Passwords",
                newName: "Passwords",
                newSchema: "itdesk");

            migrationBuilder.RenameTable(
                name: "Events",
                newName: "Events",
                newSchema: "itdesk");

            migrationBuilder.RenameTable(
                name: "EventResource",
                newName: "EventResource",
                newSchema: "itdesk");

            migrationBuilder.RenameTable(
                name: "EmployeeWorkTime",
                newName: "EmployeeWorkTime",
                newSchema: "itdesk");

            migrationBuilder.RenameTable(
                name: "EmployeeTask",
                newName: "EmployeeTask",
                newSchema: "itdesk");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameTable(
                name: "WorkTime",
                schema: "itdesk",
                newName: "WorkTime");

            migrationBuilder.RenameTable(
                name: "Users",
                schema: "itdesk",
                newName: "Users");

            migrationBuilder.RenameTable(
                name: "Tasks",
                schema: "itdesk",
                newName: "Tasks");

            migrationBuilder.RenameTable(
                name: "RouteResults",
                schema: "itdesk",
                newName: "RouteResults");

            migrationBuilder.RenameTable(
                name: "Reviews",
                schema: "itdesk",
                newName: "Reviews");

            migrationBuilder.RenameTable(
                name: "ResourceWorkTime",
                schema: "itdesk",
                newName: "ResourceWorkTime");

            migrationBuilder.RenameTable(
                name: "Resources",
                schema: "itdesk",
                newName: "Resources");

            migrationBuilder.RenameTable(
                name: "ProductInfos",
                schema: "itdesk",
                newName: "ProductInfos");

            migrationBuilder.RenameTable(
                name: "Passwords",
                schema: "itdesk",
                newName: "Passwords");

            migrationBuilder.RenameTable(
                name: "Events",
                schema: "itdesk",
                newName: "Events");

            migrationBuilder.RenameTable(
                name: "EventResource",
                schema: "itdesk",
                newName: "EventResource");

            migrationBuilder.RenameTable(
                name: "EmployeeWorkTime",
                schema: "itdesk",
                newName: "EmployeeWorkTime");

            migrationBuilder.RenameTable(
                name: "EmployeeTask",
                schema: "itdesk",
                newName: "EmployeeTask");
        }
    }
}
