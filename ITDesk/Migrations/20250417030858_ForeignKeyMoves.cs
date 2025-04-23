using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ITDesk.Migrations
{
    /// <inheritdoc />
    public partial class ForeignKeyMoves : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Events_RouteResult_RouteResultId",
                table: "Events");

            migrationBuilder.DropForeignKey(
                name: "FK_WorkTime_Resource_ResourceId",
                table: "WorkTime");

            migrationBuilder.DropForeignKey(
                name: "FK_WorkTime_Users_EmployeeId",
                table: "WorkTime");

            migrationBuilder.DropIndex(
                name: "IX_WorkTime_EmployeeId",
                table: "WorkTime");

            migrationBuilder.DropIndex(
                name: "IX_WorkTime_ResourceId",
                table: "WorkTime");

            migrationBuilder.DropIndex(
                name: "IX_Events_RouteResultId",
                table: "Events");

            migrationBuilder.DropColumn(
                name: "EmployeeId",
                table: "WorkTime");

            migrationBuilder.DropColumn(
                name: "ResourceId",
                table: "WorkTime");

            migrationBuilder.DropColumn(
                name: "RouteResultId",
                table: "Events");

            migrationBuilder.AddColumn<string>(
                name: "RemoteEventId",
                table: "RouteResult",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "EmployeeWorkTime",
                columns: table => new
                {
                    EmployeesId = table.Column<string>(type: "text", nullable: false),
                    WorkingHoursId = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmployeeWorkTime", x => new { x.EmployeesId, x.WorkingHoursId });
                    table.ForeignKey(
                        name: "FK_EmployeeWorkTime_Users_EmployeesId",
                        column: x => x.EmployeesId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_EmployeeWorkTime_WorkTime_WorkingHoursId",
                        column: x => x.WorkingHoursId,
                        principalTable: "WorkTime",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ResourceWorkTime",
                columns: table => new
                {
                    ResourcesId = table.Column<string>(type: "text", nullable: false),
                    WorkTimesId = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ResourceWorkTime", x => new { x.ResourcesId, x.WorkTimesId });
                    table.ForeignKey(
                        name: "FK_ResourceWorkTime_Resource_ResourcesId",
                        column: x => x.ResourcesId,
                        principalTable: "Resource",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ResourceWorkTime_WorkTime_WorkTimesId",
                        column: x => x.WorkTimesId,
                        principalTable: "WorkTime",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_RouteResult_RemoteEventId",
                table: "RouteResult",
                column: "RemoteEventId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeWorkTime_WorkingHoursId",
                table: "EmployeeWorkTime",
                column: "WorkingHoursId");

            migrationBuilder.CreateIndex(
                name: "IX_ResourceWorkTime_WorkTimesId",
                table: "ResourceWorkTime",
                column: "WorkTimesId");

            migrationBuilder.AddForeignKey(
                name: "FK_RouteResult_Events_RemoteEventId",
                table: "RouteResult",
                column: "RemoteEventId",
                principalTable: "Events",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RouteResult_Events_RemoteEventId",
                table: "RouteResult");

            migrationBuilder.DropTable(
                name: "EmployeeWorkTime");

            migrationBuilder.DropTable(
                name: "ResourceWorkTime");

            migrationBuilder.DropIndex(
                name: "IX_RouteResult_RemoteEventId",
                table: "RouteResult");

            migrationBuilder.DropColumn(
                name: "RemoteEventId",
                table: "RouteResult");

            migrationBuilder.AddColumn<string>(
                name: "EmployeeId",
                table: "WorkTime",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ResourceId",
                table: "WorkTime",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RouteResultId",
                table: "Events",
                type: "text",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_WorkTime_EmployeeId",
                table: "WorkTime",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkTime_ResourceId",
                table: "WorkTime",
                column: "ResourceId");

            migrationBuilder.CreateIndex(
                name: "IX_Events_RouteResultId",
                table: "Events",
                column: "RouteResultId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Events_RouteResult_RouteResultId",
                table: "Events",
                column: "RouteResultId",
                principalTable: "RouteResult",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_WorkTime_Resource_ResourceId",
                table: "WorkTime",
                column: "ResourceId",
                principalTable: "Resource",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_WorkTime_Users_EmployeeId",
                table: "WorkTime",
                column: "EmployeeId",
                principalTable: "Users",
                principalColumn: "Id");
        }
    }
}
