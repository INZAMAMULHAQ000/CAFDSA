using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BlazorApp1.Migrations
{
    /// <inheritdoc />
    public partial class AddVariationFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "ApprovalDate",
                table: "WorkOrders",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "InvoiceNo",
                table: "WorkOrders",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);



            migrationBuilder.AddColumn<string>(
                name: "JcrStatus",
                table: "WorkOrders",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "JobCompletionDate",
                table: "WorkOrders",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "JobStatus",
                table: "WorkOrders",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);



            migrationBuilder.AddColumn<string>(
                name: "PaymentStatus",
                table: "WorkOrders",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "QuoteAmount",
                table: "WorkOrders",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "QuoteDate",
                table: "WorkOrders",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "QuoteDescription",
                table: "WorkOrders",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "QuoteNo",
                table: "WorkOrders",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "QuoteStatus",
                table: "WorkOrders",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ResourceType",
                table: "WorkOrders",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);





            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 24, 16, 48, 30, 308, DateTimeKind.Local).AddTicks(3744));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 24, 16, 48, 30, 308, DateTimeKind.Local).AddTicks(4948));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 24, 16, 48, 30, 308, DateTimeKind.Local).AddTicks(4955));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 24, 16, 48, 30, 308, DateTimeKind.Local).AddTicks(4975));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 24, 16, 48, 30, 308, DateTimeKind.Local).AddTicks(4978));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 24, 16, 48, 30, 308, DateTimeKind.Local).AddTicks(4979));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 24, 16, 48, 30, 308, DateTimeKind.Local).AddTicks(4981));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 8,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 24, 16, 48, 30, 308, DateTimeKind.Local).AddTicks(4983));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 9,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 24, 16, 48, 30, 308, DateTimeKind.Local).AddTicks(4984));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 10,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 24, 16, 48, 30, 308, DateTimeKind.Local).AddTicks(4986));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 24, 16, 48, 30, 305, DateTimeKind.Local).AddTicks(6887));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 24, 16, 48, 30, 307, DateTimeKind.Local).AddTicks(979));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 24, 16, 48, 30, 307, DateTimeKind.Local).AddTicks(993));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 24, 16, 48, 30, 307, DateTimeKind.Local).AddTicks(996));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 24, 16, 48, 30, 310, DateTimeKind.Local).AddTicks(8695));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 24, 16, 48, 30, 310, DateTimeKind.Local).AddTicks(9013));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 24, 16, 48, 30, 310, DateTimeKind.Local).AddTicks(9021));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 24, 16, 48, 30, 310, DateTimeKind.Local).AddTicks(9025));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 24, 16, 48, 30, 310, DateTimeKind.Local).AddTicks(9029));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 6,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 24, 16, 48, 30, 310, DateTimeKind.Local).AddTicks(9033));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 7,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 24, 16, 48, 30, 310, DateTimeKind.Local).AddTicks(9037));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 8,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 24, 16, 48, 30, 310, DateTimeKind.Local).AddTicks(9050));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 9,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 24, 16, 48, 30, 310, DateTimeKind.Local).AddTicks(9055));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 10,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 24, 16, 48, 30, 310, DateTimeKind.Local).AddTicks(9066));

            migrationBuilder.UpdateData(
                table: "floors",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 24, 12, 48, 30, 321, DateTimeKind.Utc).AddTicks(2838));

            migrationBuilder.UpdateData(
                table: "floors",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 24, 12, 48, 30, 321, DateTimeKind.Utc).AddTicks(3803));

            migrationBuilder.UpdateData(
                table: "floors",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 24, 12, 48, 30, 321, DateTimeKind.Utc).AddTicks(3806));

            migrationBuilder.UpdateData(
                table: "floors",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 24, 12, 48, 30, 321, DateTimeKind.Utc).AddTicks(3808));


        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_WorkOrders_WorkOrders_ParentWorkOrderId",
                table: "WorkOrders");

            migrationBuilder.DropTable(
                name: "JobPlanSteps");

            migrationBuilder.DropTable(
                name: "WorkOrderSteps");

            migrationBuilder.DropTable(
                name: "JobPlans");

            migrationBuilder.DropIndex(
                name: "IX_WorkOrders_ParentWorkOrderId",
                table: "WorkOrders");

            migrationBuilder.DropColumn(
                name: "ApprovalDate",
                table: "WorkOrders");

            migrationBuilder.DropColumn(
                name: "InvoiceNo",
                table: "WorkOrders");

            migrationBuilder.DropColumn(
                name: "IsVariation",
                table: "WorkOrders");

            migrationBuilder.DropColumn(
                name: "JcrStatus",
                table: "WorkOrders");

            migrationBuilder.DropColumn(
                name: "JobCompletionDate",
                table: "WorkOrders");

            migrationBuilder.DropColumn(
                name: "JobStatus",
                table: "WorkOrders");

            migrationBuilder.DropColumn(
                name: "ParentWorkOrderId",
                table: "WorkOrders");

            migrationBuilder.DropColumn(
                name: "PaymentStatus",
                table: "WorkOrders");

            migrationBuilder.DropColumn(
                name: "QuoteAmount",
                table: "WorkOrders");

            migrationBuilder.DropColumn(
                name: "QuoteDate",
                table: "WorkOrders");

            migrationBuilder.DropColumn(
                name: "QuoteDescription",
                table: "WorkOrders");

            migrationBuilder.DropColumn(
                name: "QuoteNo",
                table: "WorkOrders");

            migrationBuilder.DropColumn(
                name: "QuoteStatus",
                table: "WorkOrders");

            migrationBuilder.DropColumn(
                name: "ResourceType",
                table: "WorkOrders");

            migrationBuilder.DropColumn(
                name: "WorkOrderType",
                table: "WorkOrders");

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 16, 16, 46, 7, 208, DateTimeKind.Local).AddTicks(2692));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 16, 16, 46, 7, 208, DateTimeKind.Local).AddTicks(3495));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 16, 16, 46, 7, 208, DateTimeKind.Local).AddTicks(3498));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 16, 16, 46, 7, 208, DateTimeKind.Local).AddTicks(3499));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 16, 16, 46, 7, 208, DateTimeKind.Local).AddTicks(3500));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 16, 16, 46, 7, 208, DateTimeKind.Local).AddTicks(3503));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 16, 16, 46, 7, 208, DateTimeKind.Local).AddTicks(3504));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 8,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 16, 16, 46, 7, 208, DateTimeKind.Local).AddTicks(3505));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 9,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 16, 16, 46, 7, 208, DateTimeKind.Local).AddTicks(3506));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 10,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 16, 16, 46, 7, 208, DateTimeKind.Local).AddTicks(3507));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 16, 16, 46, 7, 206, DateTimeKind.Local).AddTicks(5363));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 16, 16, 46, 7, 207, DateTimeKind.Local).AddTicks(4858));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 16, 16, 46, 7, 207, DateTimeKind.Local).AddTicks(4868));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 16, 16, 46, 7, 207, DateTimeKind.Local).AddTicks(4869));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 16, 16, 46, 7, 209, DateTimeKind.Local).AddTicks(8402));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 16, 16, 46, 7, 209, DateTimeKind.Local).AddTicks(8721));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 16, 16, 46, 7, 209, DateTimeKind.Local).AddTicks(8725));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 16, 16, 46, 7, 209, DateTimeKind.Local).AddTicks(8727));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 16, 16, 46, 7, 209, DateTimeKind.Local).AddTicks(8730));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 6,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 16, 16, 46, 7, 209, DateTimeKind.Local).AddTicks(8732));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 7,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 16, 16, 46, 7, 209, DateTimeKind.Local).AddTicks(8735));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 8,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 16, 16, 46, 7, 209, DateTimeKind.Local).AddTicks(8737));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 9,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 16, 16, 46, 7, 209, DateTimeKind.Local).AddTicks(8739));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 10,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 16, 16, 46, 7, 209, DateTimeKind.Local).AddTicks(8745));

            migrationBuilder.UpdateData(
                table: "floors",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 16, 12, 46, 7, 217, DateTimeKind.Utc).AddTicks(1199));

            migrationBuilder.UpdateData(
                table: "floors",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 16, 12, 46, 7, 217, DateTimeKind.Utc).AddTicks(2042));

            migrationBuilder.UpdateData(
                table: "floors",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 16, 12, 46, 7, 217, DateTimeKind.Utc).AddTicks(2045));

            migrationBuilder.UpdateData(
                table: "floors",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 16, 12, 46, 7, 217, DateTimeKind.Utc).AddTicks(2046));
        }
    }
}
