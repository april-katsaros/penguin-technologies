using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ITDesk.Migrations
{
    /// <inheritdoc />
    public partial class GeneralLists : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EmployeeTask_Task_SpecialtiesId",
                table: "EmployeeTask");

            migrationBuilder.DropForeignKey(
                name: "FK_EventResource_Resource_ResourcesId",
                table: "EventResource");

            migrationBuilder.DropForeignKey(
                name: "FK_Events_Task_TaskId",
                table: "Events");

            migrationBuilder.DropForeignKey(
                name: "FK_ProductInfo_Resource_CleaningResourceId",
                table: "ProductInfo");

            migrationBuilder.DropForeignKey(
                name: "FK_ResourceWorkTime_Resource_ResourcesId",
                table: "ResourceWorkTime");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Task",
                table: "Task");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Resource",
                table: "Resource");

            migrationBuilder.RenameTable(
                name: "Task",
                newName: "Tasks");

            migrationBuilder.RenameTable(
                name: "Resource",
                newName: "Resources");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Tasks",
                table: "Tasks",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Resources",
                table: "Resources",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_EmployeeTask_Tasks_SpecialtiesId",
                table: "EmployeeTask",
                column: "SpecialtiesId",
                principalTable: "Tasks",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_EventResource_Resources_ResourcesId",
                table: "EventResource",
                column: "ResourcesId",
                principalTable: "Resources",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Events_Tasks_TaskId",
                table: "Events",
                column: "TaskId",
                principalTable: "Tasks",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ProductInfo_Resources_CleaningResourceId",
                table: "ProductInfo",
                column: "CleaningResourceId",
                principalTable: "Resources",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ResourceWorkTime_Resources_ResourcesId",
                table: "ResourceWorkTime",
                column: "ResourcesId",
                principalTable: "Resources",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EmployeeTask_Tasks_SpecialtiesId",
                table: "EmployeeTask");

            migrationBuilder.DropForeignKey(
                name: "FK_EventResource_Resources_ResourcesId",
                table: "EventResource");

            migrationBuilder.DropForeignKey(
                name: "FK_Events_Tasks_TaskId",
                table: "Events");

            migrationBuilder.DropForeignKey(
                name: "FK_ProductInfo_Resources_CleaningResourceId",
                table: "ProductInfo");

            migrationBuilder.DropForeignKey(
                name: "FK_ResourceWorkTime_Resources_ResourcesId",
                table: "ResourceWorkTime");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Tasks",
                table: "Tasks");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Resources",
                table: "Resources");

            migrationBuilder.RenameTable(
                name: "Tasks",
                newName: "Task");

            migrationBuilder.RenameTable(
                name: "Resources",
                newName: "Resource");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Task",
                table: "Task",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Resource",
                table: "Resource",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_EmployeeTask_Task_SpecialtiesId",
                table: "EmployeeTask",
                column: "SpecialtiesId",
                principalTable: "Task",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_EventResource_Resource_ResourcesId",
                table: "EventResource",
                column: "ResourcesId",
                principalTable: "Resource",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Events_Task_TaskId",
                table: "Events",
                column: "TaskId",
                principalTable: "Task",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ProductInfo_Resource_CleaningResourceId",
                table: "ProductInfo",
                column: "CleaningResourceId",
                principalTable: "Resource",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ResourceWorkTime_Resource_ResourcesId",
                table: "ResourceWorkTime",
                column: "ResourcesId",
                principalTable: "Resource",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
