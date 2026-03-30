using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BlazorApp1.Migrations
{
    /// <inheritdoc />
    public partial class AddWorkOrderAssignment : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Locations_Buildings_BuildingId",
                table: "Locations");

            migrationBuilder.AddColumn<int>(
                name: "AssignedUserId",
                table: "WorkOrders",
                type: "int",
                nullable: true);


            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 30, 10, 8, 43, 200, DateTimeKind.Local).AddTicks(794));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 30, 10, 8, 43, 200, DateTimeKind.Local).AddTicks(1248));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 30, 10, 8, 43, 200, DateTimeKind.Local).AddTicks(1250));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 30, 10, 8, 43, 200, DateTimeKind.Local).AddTicks(1271));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 30, 10, 8, 43, 200, DateTimeKind.Local).AddTicks(1271));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 30, 10, 8, 43, 200, DateTimeKind.Local).AddTicks(1273));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 30, 10, 8, 43, 200, DateTimeKind.Local).AddTicks(1274));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 8,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 30, 10, 8, 43, 200, DateTimeKind.Local).AddTicks(1274));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 9,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 30, 10, 8, 43, 200, DateTimeKind.Local).AddTicks(1275));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 10,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 30, 10, 8, 43, 200, DateTimeKind.Local).AddTicks(1276));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 30, 10, 8, 43, 198, DateTimeKind.Local).AddTicks(4793));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 30, 10, 8, 43, 199, DateTimeKind.Local).AddTicks(3946));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 30, 10, 8, 43, 199, DateTimeKind.Local).AddTicks(3967));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 30, 10, 8, 43, 199, DateTimeKind.Local).AddTicks(3969));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 30, 10, 8, 43, 199, DateTimeKind.Local).AddTicks(3970));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 30, 10, 8, 43, 199, DateTimeKind.Local).AddTicks(3971));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 30, 10, 8, 43, 199, DateTimeKind.Local).AddTicks(3972));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 8,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 30, 10, 8, 43, 199, DateTimeKind.Local).AddTicks(4005));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 9,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 30, 10, 8, 43, 199, DateTimeKind.Local).AddTicks(4006));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 10,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 30, 10, 8, 43, 199, DateTimeKind.Local).AddTicks(4007));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 11,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 30, 10, 8, 43, 199, DateTimeKind.Local).AddTicks(4008));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 12,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 30, 10, 8, 43, 199, DateTimeKind.Local).AddTicks(4010));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 13,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 30, 10, 8, 43, 199, DateTimeKind.Local).AddTicks(4011));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 14,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 30, 10, 8, 43, 199, DateTimeKind.Local).AddTicks(4012));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 15,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 30, 10, 8, 43, 199, DateTimeKind.Local).AddTicks(4013));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 16,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 30, 10, 8, 43, 199, DateTimeKind.Local).AddTicks(4014));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 17,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 30, 10, 8, 43, 199, DateTimeKind.Local).AddTicks(4015));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 18,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 30, 10, 8, 43, 199, DateTimeKind.Local).AddTicks(4016));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 19,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 30, 10, 8, 43, 199, DateTimeKind.Local).AddTicks(4018));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 20,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 30, 10, 8, 43, 199, DateTimeKind.Local).AddTicks(4019));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 21,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 30, 10, 8, 43, 199, DateTimeKind.Local).AddTicks(4020));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 22,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 30, 10, 8, 43, 199, DateTimeKind.Local).AddTicks(4021));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 23,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 30, 10, 8, 43, 199, DateTimeKind.Local).AddTicks(4022));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 24,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 30, 10, 8, 43, 199, DateTimeKind.Local).AddTicks(4023));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 30, 10, 8, 43, 202, DateTimeKind.Local).AddTicks(2156));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 30, 10, 8, 43, 202, DateTimeKind.Local).AddTicks(2495));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 30, 10, 8, 43, 202, DateTimeKind.Local).AddTicks(2501));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 30, 10, 8, 43, 202, DateTimeKind.Local).AddTicks(2505));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 30, 10, 8, 43, 202, DateTimeKind.Local).AddTicks(2508));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 6,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 30, 10, 8, 43, 202, DateTimeKind.Local).AddTicks(2511));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 7,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 30, 10, 8, 43, 202, DateTimeKind.Local).AddTicks(2515));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 8,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 30, 10, 8, 43, 202, DateTimeKind.Local).AddTicks(2534));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 9,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 30, 10, 8, 43, 202, DateTimeKind.Local).AddTicks(2537));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 10,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 30, 10, 8, 43, 202, DateTimeKind.Local).AddTicks(2545));

            migrationBuilder.CreateIndex(
                name: "IX_WorkOrders_AssignedUserId",
                table: "WorkOrders",
                column: "AssignedUserId");


            migrationBuilder.AddForeignKey(
                name: "FK_Locations_Buildings_BuildingId",
                table: "Locations",
                column: "BuildingId",
                principalTable: "Buildings",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_WorkOrders_user_accounts_AssignedUserId",
                table: "WorkOrders",
                column: "AssignedUserId",
                principalTable: "user_accounts",
                principalColumn: "UserID",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Locations_Buildings_BuildingId",
                table: "Locations");

            migrationBuilder.DropForeignKey(
                name: "FK_WorkOrders_user_accounts_AssignedUserId",
                table: "WorkOrders");

            migrationBuilder.DropTable(
                name: "work_order_actions");

            migrationBuilder.DropTable(
                name: "work_order_events");

            migrationBuilder.DropTable(
                name: "work_order_time_entries");

            migrationBuilder.DropIndex(
                name: "IX_WorkOrders_AssignedUserId",
                table: "WorkOrders");

            migrationBuilder.DropColumn(
                name: "AssignedUserId",
                table: "WorkOrders");

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 25, 11, 10, 44, 779, DateTimeKind.Local).AddTicks(5589));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 25, 11, 10, 44, 779, DateTimeKind.Local).AddTicks(6631));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 25, 11, 10, 44, 779, DateTimeKind.Local).AddTicks(6634));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 25, 11, 10, 44, 779, DateTimeKind.Local).AddTicks(6636));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 25, 11, 10, 44, 779, DateTimeKind.Local).AddTicks(6638));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 25, 11, 10, 44, 779, DateTimeKind.Local).AddTicks(6639));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 25, 11, 10, 44, 779, DateTimeKind.Local).AddTicks(6641));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 8,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 25, 11, 10, 44, 779, DateTimeKind.Local).AddTicks(6643));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 9,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 25, 11, 10, 44, 779, DateTimeKind.Local).AddTicks(6644));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 10,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 25, 11, 10, 44, 779, DateTimeKind.Local).AddTicks(6645));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 25, 11, 10, 44, 776, DateTimeKind.Local).AddTicks(7924));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 25, 11, 10, 44, 778, DateTimeKind.Local).AddTicks(3695));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 25, 11, 10, 44, 778, DateTimeKind.Local).AddTicks(3714));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 25, 11, 10, 44, 778, DateTimeKind.Local).AddTicks(3716));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 25, 11, 10, 44, 778, DateTimeKind.Local).AddTicks(3718));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 25, 11, 10, 44, 778, DateTimeKind.Local).AddTicks(3719));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 25, 11, 10, 44, 778, DateTimeKind.Local).AddTicks(3721));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 8,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 25, 11, 10, 44, 778, DateTimeKind.Local).AddTicks(3722));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 9,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 25, 11, 10, 44, 778, DateTimeKind.Local).AddTicks(3723));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 10,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 25, 11, 10, 44, 778, DateTimeKind.Local).AddTicks(3725));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 11,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 25, 11, 10, 44, 778, DateTimeKind.Local).AddTicks(3726));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 12,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 25, 11, 10, 44, 778, DateTimeKind.Local).AddTicks(3727));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 13,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 25, 11, 10, 44, 778, DateTimeKind.Local).AddTicks(3729));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 14,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 25, 11, 10, 44, 778, DateTimeKind.Local).AddTicks(3730));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 15,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 25, 11, 10, 44, 778, DateTimeKind.Local).AddTicks(3750));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 16,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 25, 11, 10, 44, 778, DateTimeKind.Local).AddTicks(3781));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 17,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 25, 11, 10, 44, 778, DateTimeKind.Local).AddTicks(3783));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 18,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 25, 11, 10, 44, 778, DateTimeKind.Local).AddTicks(3784));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 19,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 25, 11, 10, 44, 778, DateTimeKind.Local).AddTicks(3785));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 20,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 25, 11, 10, 44, 778, DateTimeKind.Local).AddTicks(3787));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 21,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 25, 11, 10, 44, 778, DateTimeKind.Local).AddTicks(3788));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 22,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 25, 11, 10, 44, 778, DateTimeKind.Local).AddTicks(3789));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 23,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 25, 11, 10, 44, 778, DateTimeKind.Local).AddTicks(3791));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 24,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 25, 11, 10, 44, 778, DateTimeKind.Local).AddTicks(3792));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 25, 11, 10, 44, 782, DateTimeKind.Local).AddTicks(3702));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 25, 11, 10, 44, 782, DateTimeKind.Local).AddTicks(4044));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 25, 11, 10, 44, 782, DateTimeKind.Local).AddTicks(4051));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 25, 11, 10, 44, 782, DateTimeKind.Local).AddTicks(4077));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 25, 11, 10, 44, 782, DateTimeKind.Local).AddTicks(4080));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 6,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 25, 11, 10, 44, 782, DateTimeKind.Local).AddTicks(4084));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 7,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 25, 11, 10, 44, 782, DateTimeKind.Local).AddTicks(4088));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 8,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 25, 11, 10, 44, 782, DateTimeKind.Local).AddTicks(4091));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 9,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 25, 11, 10, 44, 782, DateTimeKind.Local).AddTicks(4094));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 10,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 25, 11, 10, 44, 782, DateTimeKind.Local).AddTicks(4103));

            migrationBuilder.AddForeignKey(
                name: "FK_Locations_Buildings_BuildingId",
                table: "Locations",
                column: "BuildingId",
                principalTable: "Buildings",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
