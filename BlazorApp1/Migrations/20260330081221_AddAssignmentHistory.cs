using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BlazorApp1.Migrations
{
    /// <inheritdoc />
    public partial class AddAssignmentHistory : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "work_order_assignment_history",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    WorkOrderId = table.Column<int>(type: "int", nullable: false),
                    FromUserId = table.Column<int>(type: "int", nullable: true),
                    ToUserId = table.Column<int>(type: "int", nullable: true),
                    ChangedByUserId = table.Column<int>(type: "int", nullable: false),
                    ChangedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_work_order_assignment_history", x => x.Id);
                    table.ForeignKey(
                        name: "FK_work_order_assignment_history_WorkOrders_WorkOrderId",
                        column: x => x.WorkOrderId,
                        principalTable: "WorkOrders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_work_order_assignment_history_user_accounts_ChangedByUserId",
                        column: x => x.ChangedByUserId,
                        principalTable: "user_accounts",
                        principalColumn: "UserID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_work_order_assignment_history_user_accounts_FromUserId",
                        column: x => x.FromUserId,
                        principalTable: "user_accounts",
                        principalColumn: "UserID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_work_order_assignment_history_user_accounts_ToUserId",
                        column: x => x.ToUserId,
                        principalTable: "user_accounts",
                        principalColumn: "UserID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 30, 12, 12, 20, 411, DateTimeKind.Local).AddTicks(4784));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 30, 12, 12, 20, 411, DateTimeKind.Local).AddTicks(5225));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 30, 12, 12, 20, 411, DateTimeKind.Local).AddTicks(5226));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 30, 12, 12, 20, 411, DateTimeKind.Local).AddTicks(5227));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 30, 12, 12, 20, 411, DateTimeKind.Local).AddTicks(5251));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 30, 12, 12, 20, 411, DateTimeKind.Local).AddTicks(5252));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 30, 12, 12, 20, 411, DateTimeKind.Local).AddTicks(5252));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 8,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 30, 12, 12, 20, 411, DateTimeKind.Local).AddTicks(5253));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 9,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 30, 12, 12, 20, 411, DateTimeKind.Local).AddTicks(5254));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 10,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 30, 12, 12, 20, 411, DateTimeKind.Local).AddTicks(5255));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 30, 12, 12, 20, 409, DateTimeKind.Local).AddTicks(9268));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 30, 12, 12, 20, 410, DateTimeKind.Local).AddTicks(8384));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 30, 12, 12, 20, 410, DateTimeKind.Local).AddTicks(8396));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 30, 12, 12, 20, 410, DateTimeKind.Local).AddTicks(8398));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 30, 12, 12, 20, 410, DateTimeKind.Local).AddTicks(8399));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 30, 12, 12, 20, 410, DateTimeKind.Local).AddTicks(8400));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 30, 12, 12, 20, 410, DateTimeKind.Local).AddTicks(8401));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 8,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 30, 12, 12, 20, 410, DateTimeKind.Local).AddTicks(8402));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 9,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 30, 12, 12, 20, 410, DateTimeKind.Local).AddTicks(8426));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 10,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 30, 12, 12, 20, 410, DateTimeKind.Local).AddTicks(8426));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 11,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 30, 12, 12, 20, 410, DateTimeKind.Local).AddTicks(8427));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 12,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 30, 12, 12, 20, 410, DateTimeKind.Local).AddTicks(8428));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 13,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 30, 12, 12, 20, 410, DateTimeKind.Local).AddTicks(8429));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 14,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 30, 12, 12, 20, 410, DateTimeKind.Local).AddTicks(8430));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 15,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 30, 12, 12, 20, 410, DateTimeKind.Local).AddTicks(8431));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 16,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 30, 12, 12, 20, 410, DateTimeKind.Local).AddTicks(8432));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 17,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 30, 12, 12, 20, 410, DateTimeKind.Local).AddTicks(8433));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 18,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 30, 12, 12, 20, 410, DateTimeKind.Local).AddTicks(8434));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 19,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 30, 12, 12, 20, 410, DateTimeKind.Local).AddTicks(8435));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 20,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 30, 12, 12, 20, 410, DateTimeKind.Local).AddTicks(8436));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 21,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 30, 12, 12, 20, 410, DateTimeKind.Local).AddTicks(8436));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 22,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 30, 12, 12, 20, 410, DateTimeKind.Local).AddTicks(8437));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 23,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 30, 12, 12, 20, 410, DateTimeKind.Local).AddTicks(8438));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 24,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 30, 12, 12, 20, 410, DateTimeKind.Local).AddTicks(8439));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 30, 12, 12, 20, 412, DateTimeKind.Local).AddTicks(9648));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 30, 12, 12, 20, 412, DateTimeKind.Local).AddTicks(9862));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 30, 12, 12, 20, 412, DateTimeKind.Local).AddTicks(9867));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 30, 12, 12, 20, 412, DateTimeKind.Local).AddTicks(9869));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 30, 12, 12, 20, 412, DateTimeKind.Local).AddTicks(9871));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 6,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 30, 12, 12, 20, 412, DateTimeKind.Local).AddTicks(9873));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 7,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 30, 12, 12, 20, 412, DateTimeKind.Local).AddTicks(9876));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 8,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 30, 12, 12, 20, 412, DateTimeKind.Local).AddTicks(9889));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 9,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 30, 12, 12, 20, 412, DateTimeKind.Local).AddTicks(9891));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 10,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 30, 12, 12, 20, 412, DateTimeKind.Local).AddTicks(9897));

            migrationBuilder.CreateIndex(
                name: "IX_work_order_assignment_history_ChangedByUserId",
                table: "work_order_assignment_history",
                column: "ChangedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_work_order_assignment_history_FromUserId",
                table: "work_order_assignment_history",
                column: "FromUserId");

            migrationBuilder.CreateIndex(
                name: "IX_work_order_assignment_history_ToUserId",
                table: "work_order_assignment_history",
                column: "ToUserId");

            migrationBuilder.CreateIndex(
                name: "IX_work_order_assignment_history_WorkOrderId",
                table: "work_order_assignment_history",
                column: "WorkOrderId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "work_order_assignment_history");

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
        }
    }
}
