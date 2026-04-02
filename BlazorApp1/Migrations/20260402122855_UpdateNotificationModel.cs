using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BlazorApp1.Migrations
{
    /// <inheritdoc />
    public partial class UpdateNotificationModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_notifications_WorkOrders_WorkOrderId",
                table: "notifications");

            // migrationBuilder.DropTable(
            //     name: "work_order_time_entries");

            migrationBuilder.RenameColumn(
                name: "WorkOrderId",
                table: "notifications",
                newName: "RelatedWorkOrderId");

            migrationBuilder.RenameIndex(
                name: "IX_notifications_WorkOrderId",
                table: "notifications",
                newName: "IX_notifications_RelatedWorkOrderId");

            migrationBuilder.AlterColumn<string>(
                name: "Message",
                table: "notifications",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<string>(
                name: "Type",
                table: "notifications",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            // migrationBuilder.CreateTable(
            //     name: "work_order_documents",
            //     ...
            // );
            // migrationBuilder.CreateTable(
            //     name: "work_order_requirements",
            //     ...
            // );
            // migrationBuilder.CreateTable(
            //     name: "work_order_time_records",
            //     ...
            // );

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 2, 16, 28, 54, 655, DateTimeKind.Local).AddTicks(6305));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 2, 16, 28, 54, 655, DateTimeKind.Local).AddTicks(7014));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 2, 16, 28, 54, 655, DateTimeKind.Local).AddTicks(7016));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 2, 16, 28, 54, 655, DateTimeKind.Local).AddTicks(7017));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 2, 16, 28, 54, 655, DateTimeKind.Local).AddTicks(7018));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 2, 16, 28, 54, 655, DateTimeKind.Local).AddTicks(7019));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 2, 16, 28, 54, 655, DateTimeKind.Local).AddTicks(7020));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 8,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 2, 16, 28, 54, 655, DateTimeKind.Local).AddTicks(7033));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 9,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 2, 16, 28, 54, 655, DateTimeKind.Local).AddTicks(7034));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 10,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 2, 16, 28, 54, 655, DateTimeKind.Local).AddTicks(7035));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 2, 16, 28, 54, 653, DateTimeKind.Local).AddTicks(6566));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 2, 16, 28, 54, 654, DateTimeKind.Local).AddTicks(7598));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 2, 16, 28, 54, 654, DateTimeKind.Local).AddTicks(7612));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 2, 16, 28, 54, 654, DateTimeKind.Local).AddTicks(7614));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 2, 16, 28, 54, 654, DateTimeKind.Local).AddTicks(7614));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 2, 16, 28, 54, 654, DateTimeKind.Local).AddTicks(7616));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 2, 16, 28, 54, 654, DateTimeKind.Local).AddTicks(7617));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 8,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 2, 16, 28, 54, 654, DateTimeKind.Local).AddTicks(7618));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 9,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 2, 16, 28, 54, 654, DateTimeKind.Local).AddTicks(7619));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 10,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 2, 16, 28, 54, 654, DateTimeKind.Local).AddTicks(7620));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 11,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 2, 16, 28, 54, 654, DateTimeKind.Local).AddTicks(7632));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 12,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 2, 16, 28, 54, 654, DateTimeKind.Local).AddTicks(7633));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 13,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 2, 16, 28, 54, 654, DateTimeKind.Local).AddTicks(7634));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 14,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 2, 16, 28, 54, 654, DateTimeKind.Local).AddTicks(7635));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 15,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 2, 16, 28, 54, 654, DateTimeKind.Local).AddTicks(7636));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 16,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 2, 16, 28, 54, 654, DateTimeKind.Local).AddTicks(7637));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 17,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 2, 16, 28, 54, 654, DateTimeKind.Local).AddTicks(7638));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 18,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 2, 16, 28, 54, 654, DateTimeKind.Local).AddTicks(7639));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 19,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 2, 16, 28, 54, 654, DateTimeKind.Local).AddTicks(7640));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 20,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 2, 16, 28, 54, 654, DateTimeKind.Local).AddTicks(7640));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 21,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 2, 16, 28, 54, 654, DateTimeKind.Local).AddTicks(7641));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 22,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 2, 16, 28, 54, 654, DateTimeKind.Local).AddTicks(7642));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 23,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 2, 16, 28, 54, 654, DateTimeKind.Local).AddTicks(7643));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 24,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 2, 16, 28, 54, 654, DateTimeKind.Local).AddTicks(7644));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 2, 16, 28, 54, 657, DateTimeKind.Local).AddTicks(3278));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 2, 16, 28, 54, 657, DateTimeKind.Local).AddTicks(3604));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 2, 16, 28, 54, 657, DateTimeKind.Local).AddTicks(3609));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 2, 16, 28, 54, 657, DateTimeKind.Local).AddTicks(3612));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 2, 16, 28, 54, 657, DateTimeKind.Local).AddTicks(3615));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 6,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 2, 16, 28, 54, 657, DateTimeKind.Local).AddTicks(3617));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 7,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 2, 16, 28, 54, 657, DateTimeKind.Local).AddTicks(3619));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 8,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 2, 16, 28, 54, 657, DateTimeKind.Local).AddTicks(3623));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 9,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 2, 16, 28, 54, 657, DateTimeKind.Local).AddTicks(3625));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 10,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 2, 16, 28, 54, 657, DateTimeKind.Local).AddTicks(3631));

            migrationBuilder.CreateIndex(
                name: "IX_notifications_IsRead",
                table: "notifications",
                column: "IsRead");

            // migrationBuilder.CreateIndex(
            //     name: "IX_work_order_documents_UploadedByUserId",
            //     table: "work_order_documents",
            //     column: "UploadedByUserId");

            // migrationBuilder.CreateIndex(
            //     name: "IX_work_order_documents_WorkOrderId",
            //     table: "work_order_documents",
            //     column: "WorkOrderId");

            // migrationBuilder.CreateIndex(
            //     name: "IX_work_order_requirements_WorkOrderId",
            //     table: "work_order_requirements",
            //     column: "WorkOrderId");

            // migrationBuilder.CreateIndex(
            //     name: "IX_work_order_time_records_UserId",
            //     table: "work_order_time_records",
            //     column: "UserId");

            // migrationBuilder.CreateIndex(
            //     name: "IX_work_order_time_records_WorkOrderId",
            //     table: "work_order_time_records",
            //     column: "WorkOrderId");

            migrationBuilder.AddForeignKey(
                name: "FK_notifications_WorkOrders_RelatedWorkOrderId",
                table: "notifications",
                column: "RelatedWorkOrderId",
                principalTable: "WorkOrders",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_notifications_WorkOrders_RelatedWorkOrderId",
                table: "notifications");

            migrationBuilder.DropTable(
                name: "work_order_documents");

            migrationBuilder.DropTable(
                name: "work_order_requirements");

            migrationBuilder.DropTable(
                name: "work_order_time_records");

            migrationBuilder.DropIndex(
                name: "IX_notifications_IsRead",
                table: "notifications");

            migrationBuilder.DropColumn(
                name: "Type",
                table: "notifications");

            migrationBuilder.RenameColumn(
                name: "RelatedWorkOrderId",
                table: "notifications",
                newName: "WorkOrderId");

            migrationBuilder.RenameIndex(
                name: "IX_notifications_RelatedWorkOrderId",
                table: "notifications",
                newName: "IX_notifications_WorkOrderId");

            migrationBuilder.AlterColumn<string>(
                name: "Message",
                table: "notifications",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500);

            // migrationBuilder.CreateTable(
            //     name: "work_order_time_entries",
            //     columns: table => new
            //     {
            //         Id = table.Column<int>(type: "int", nullable: false)
            //             .Annotation("SqlServer:Identity", "1, 1"),
            //         WorkOrderId = table.Column<int>(type: "int", nullable: false),
            //         DateFinished = table.Column<DateTime>(type: "datetime2", nullable: false),
            //         DateStarted = table.Column<DateTime>(type: "datetime2", nullable: false),
            //         ResourceName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
            //         TotalHours = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
            //     },
            //     constraints: table =>
            //     {
            //         table.PrimaryKey("PK_work_order_time_entries", x => x.Id);
            //         table.ForeignKey(
            //             name: "FK_work_order_time_entries_WorkOrders_WorkOrderId",
            //             column: x => x.WorkOrderId,
            //             principalTable: "WorkOrders",
            //             principalColumn: "Id",
            //             onDelete: ReferentialAction.Cascade);
            //     });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 2, 11, 59, 45, 56, DateTimeKind.Local).AddTicks(2287));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 2, 11, 59, 45, 56, DateTimeKind.Local).AddTicks(2983));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 2, 11, 59, 45, 56, DateTimeKind.Local).AddTicks(2985));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 2, 11, 59, 45, 56, DateTimeKind.Local).AddTicks(2986));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 2, 11, 59, 45, 56, DateTimeKind.Local).AddTicks(2987));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 2, 11, 59, 45, 56, DateTimeKind.Local).AddTicks(2987));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 2, 11, 59, 45, 56, DateTimeKind.Local).AddTicks(2988));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 8,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 2, 11, 59, 45, 56, DateTimeKind.Local).AddTicks(2989));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 9,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 2, 11, 59, 45, 56, DateTimeKind.Local).AddTicks(2990));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 10,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 2, 11, 59, 45, 56, DateTimeKind.Local).AddTicks(2991));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 2, 11, 59, 45, 54, DateTimeKind.Local).AddTicks(1663));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 2, 11, 59, 45, 55, DateTimeKind.Local).AddTicks(4078));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 2, 11, 59, 45, 55, DateTimeKind.Local).AddTicks(4094));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 2, 11, 59, 45, 55, DateTimeKind.Local).AddTicks(4095));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 2, 11, 59, 45, 55, DateTimeKind.Local).AddTicks(4096));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 2, 11, 59, 45, 55, DateTimeKind.Local).AddTicks(4097));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 2, 11, 59, 45, 55, DateTimeKind.Local).AddTicks(4098));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 8,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 2, 11, 59, 45, 55, DateTimeKind.Local).AddTicks(4099));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 9,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 2, 11, 59, 45, 55, DateTimeKind.Local).AddTicks(4100));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 10,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 2, 11, 59, 45, 55, DateTimeKind.Local).AddTicks(4101));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 11,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 2, 11, 59, 45, 55, DateTimeKind.Local).AddTicks(4101));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 12,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 2, 11, 59, 45, 55, DateTimeKind.Local).AddTicks(4102));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 13,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 2, 11, 59, 45, 55, DateTimeKind.Local).AddTicks(4103));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 14,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 2, 11, 59, 45, 55, DateTimeKind.Local).AddTicks(4104));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 15,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 2, 11, 59, 45, 55, DateTimeKind.Local).AddTicks(4105));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 16,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 2, 11, 59, 45, 55, DateTimeKind.Local).AddTicks(4106));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 17,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 2, 11, 59, 45, 55, DateTimeKind.Local).AddTicks(4107));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 18,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 2, 11, 59, 45, 55, DateTimeKind.Local).AddTicks(4108));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 19,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 2, 11, 59, 45, 55, DateTimeKind.Local).AddTicks(4110));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 20,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 2, 11, 59, 45, 55, DateTimeKind.Local).AddTicks(4111));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 21,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 2, 11, 59, 45, 55, DateTimeKind.Local).AddTicks(4111));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 22,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 2, 11, 59, 45, 55, DateTimeKind.Local).AddTicks(4112));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 23,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 2, 11, 59, 45, 55, DateTimeKind.Local).AddTicks(4113));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 24,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 2, 11, 59, 45, 55, DateTimeKind.Local).AddTicks(4114));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 2, 11, 59, 45, 57, DateTimeKind.Local).AddTicks(8626));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 2, 11, 59, 45, 57, DateTimeKind.Local).AddTicks(8922));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 2, 11, 59, 45, 57, DateTimeKind.Local).AddTicks(8927));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 2, 11, 59, 45, 57, DateTimeKind.Local).AddTicks(8930));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 2, 11, 59, 45, 57, DateTimeKind.Local).AddTicks(8932));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 6,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 2, 11, 59, 45, 57, DateTimeKind.Local).AddTicks(8934));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 7,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 2, 11, 59, 45, 57, DateTimeKind.Local).AddTicks(8937));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 8,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 2, 11, 59, 45, 57, DateTimeKind.Local).AddTicks(8939));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 9,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 2, 11, 59, 45, 57, DateTimeKind.Local).AddTicks(8943));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 10,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 2, 11, 59, 45, 57, DateTimeKind.Local).AddTicks(8950));

            migrationBuilder.CreateIndex(
                name: "IX_work_order_time_entries_WorkOrderId",
                table: "work_order_time_entries",
                column: "WorkOrderId");

            migrationBuilder.AddForeignKey(
                name: "FK_notifications_WorkOrders_WorkOrderId",
                table: "notifications",
                column: "WorkOrderId",
                principalTable: "WorkOrders",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }
    }
}
