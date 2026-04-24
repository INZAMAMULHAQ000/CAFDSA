using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BlazorApp1.Migrations
{
    public partial class AddVariationWorkOrderFields : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // STEP 1: Add new columns (V1.md)
            migrationBuilder.AddColumn<int>(
                name: "ParentWorkOrderId",
                table: "WorkOrders",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsVariation",
                table: "WorkOrders",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "WorkOrderType",
                table: "WorkOrders",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            // STEP 3: Add index for parent lookup performance
            migrationBuilder.CreateIndex(
                name: "IX_WorkOrders_ParentWorkOrderId",
                table: "WorkOrders",
                column: "ParentWorkOrderId");

            // STEP 2: Add self-referencing FK (with NO CASCADE DELETE as per V1.md rule)
            migrationBuilder.AddForeignKey(
                name: "FK_WorkOrders_Parent",
                table: "WorkOrders",
                column: "ParentWorkOrderId",
                principalTable: "WorkOrders",
                principalColumn: "Id",
                onDelete: ReferentialAction.NoAction);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_WorkOrders_Parent",
                table: "WorkOrders");

            migrationBuilder.DropIndex(
                name: "IX_WorkOrders_ParentWorkOrderId",
                table: "WorkOrders");

            migrationBuilder.DropColumn(
                name: "ParentWorkOrderId",
                table: "WorkOrders");

            migrationBuilder.DropColumn(
                name: "IsVariation",
                table: "WorkOrders");

            migrationBuilder.DropColumn(
                name: "WorkOrderType",
                table: "WorkOrders");
        }
    }
}