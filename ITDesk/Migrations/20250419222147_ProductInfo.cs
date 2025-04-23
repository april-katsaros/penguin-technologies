using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ITDesk.Migrations
{
    /// <inheritdoc />
    public partial class ProductInfo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ProductInfo_Resources_CleaningResourceId",
                table: "ProductInfo");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ProductInfo",
                table: "ProductInfo");

            migrationBuilder.RenameTable(
                name: "ProductInfo",
                newName: "ProductInfos");

            migrationBuilder.RenameIndex(
                name: "IX_ProductInfo_CleaningResourceId",
                table: "ProductInfos",
                newName: "IX_ProductInfos_CleaningResourceId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ProductInfos",
                table: "ProductInfos",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ProductInfos_Resources_CleaningResourceId",
                table: "ProductInfos",
                column: "CleaningResourceId",
                principalTable: "Resources",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ProductInfos_Resources_CleaningResourceId",
                table: "ProductInfos");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ProductInfos",
                table: "ProductInfos");

            migrationBuilder.RenameTable(
                name: "ProductInfos",
                newName: "ProductInfo");

            migrationBuilder.RenameIndex(
                name: "IX_ProductInfos_CleaningResourceId",
                table: "ProductInfo",
                newName: "IX_ProductInfo_CleaningResourceId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ProductInfo",
                table: "ProductInfo",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ProductInfo_Resources_CleaningResourceId",
                table: "ProductInfo",
                column: "CleaningResourceId",
                principalTable: "Resources",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
