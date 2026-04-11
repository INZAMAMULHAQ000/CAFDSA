using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BlazorApp1.Migrations
{
    /// <inheritdoc />
    public partial class AddCustomerReview : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Floor",
                table: "WorkOrders");

            migrationBuilder.DropColumn(
                name: "RoomNumber",
                table: "WorkOrders");

            migrationBuilder.AddColumn<int>(
                name: "AssetId",
                table: "WorkOrders",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "AssignedTime",
                table: "WorkOrders",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "AttendActualTime",
                table: "WorkOrders",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "AttendDueTime",
                table: "WorkOrders",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AttendStatus",
                table: "WorkOrders",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedTime",
                table: "WorkOrders",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CustomerReview",
                table: "WorkOrders",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "FloorId",
                table: "WorkOrders",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ReportedTime",
                table: "WorkOrders",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ResolveActualTime",
                table: "WorkOrders",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ResolveDueTime",
                table: "WorkOrders",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ResolveStatus",
                table: "WorkOrders",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "RespondActualTime",
                table: "WorkOrders",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "RespondDueTime",
                table: "WorkOrders",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RespondStatus",
                table: "WorkOrders",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "RoomId",
                table: "WorkOrders",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "assigned_to_user_id",
                table: "work_order_materials",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "AssignedToUserId",
                table: "work_order_actions",
                type: "int",
                nullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "BuildingId",
                table: "Locations",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "floors",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<int>(
                name: "BuildingId",
                table: "floors",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedDate",
                table: "floors",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "ModifiedDate",
                table: "floors",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "LocationId",
                table: "Buildings",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Rooms",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    FloorId = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Rooms", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Rooms_floors_FloorId",
                        column: x => x.FloorId,
                        principalTable: "floors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SLAPriorityConfig",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Priority = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    RespondMinutes = table.Column<int>(type: "int", nullable: false),
                    AttendMinutes = table.Column<int>(type: "int", nullable: false),
                    ResolveMinutes = table.Column<int>(type: "int", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SLAPriorityConfig", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "work_order_action_images",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    WorkOrderId = table.Column<int>(type: "int", nullable: false),
                    ActionId = table.Column<int>(type: "int", nullable: true),
                    ImageType = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    FileName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FilePath = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UploadedByUserId = table.Column<int>(type: "int", nullable: false),
                    UploadedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_work_order_action_images", x => x.Id);
                    table.ForeignKey(
                        name: "FK_work_order_action_images_WorkOrders_WorkOrderId",
                        column: x => x.WorkOrderId,
                        principalTable: "WorkOrders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_work_order_action_images_user_accounts_UploadedByUserId",
                        column: x => x.UploadedByUserId,
                        principalTable: "user_accounts",
                        principalColumn: "UserID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_work_order_action_images_work_order_actions_ActionId",
                        column: x => x.ActionId,
                        principalTable: "work_order_actions",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Assets",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AssetCode = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    AssetName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    RoomId = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Assets", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Assets_Rooms_RoomId",
                        column: x => x.RoomId,
                        principalTable: "Rooms",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedDate", "LocationId" },
                values: new object[] { new DateTime(2026, 4, 11, 16, 40, 54, 579, DateTimeKind.Local).AddTicks(1331), null });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedDate", "LocationId" },
                values: new object[] { new DateTime(2026, 4, 11, 16, 40, 54, 579, DateTimeKind.Local).AddTicks(1752), null });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedDate", "LocationId" },
                values: new object[] { new DateTime(2026, 4, 11, 16, 40, 54, 579, DateTimeKind.Local).AddTicks(1754), null });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedDate", "LocationId" },
                values: new object[] { new DateTime(2026, 4, 11, 16, 40, 54, 579, DateTimeKind.Local).AddTicks(1755), null });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedDate", "LocationId" },
                values: new object[] { new DateTime(2026, 4, 11, 16, 40, 54, 579, DateTimeKind.Local).AddTicks(1756), null });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedDate", "LocationId" },
                values: new object[] { new DateTime(2026, 4, 11, 16, 40, 54, 579, DateTimeKind.Local).AddTicks(1756), null });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreatedDate", "LocationId" },
                values: new object[] { new DateTime(2026, 4, 11, 16, 40, 54, 579, DateTimeKind.Local).AddTicks(1757), null });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreatedDate", "LocationId" },
                values: new object[] { new DateTime(2026, 4, 11, 16, 40, 54, 579, DateTimeKind.Local).AddTicks(1758), null });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreatedDate", "LocationId" },
                values: new object[] { new DateTime(2026, 4, 11, 16, 40, 54, 579, DateTimeKind.Local).AddTicks(1759), null });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "CreatedDate", "LocationId" },
                values: new object[] { new DateTime(2026, 4, 11, 16, 40, 54, 579, DateTimeKind.Local).AddTicks(1759), null });

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 11, 16, 40, 54, 577, DateTimeKind.Local).AddTicks(8617));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 11, 16, 40, 54, 578, DateTimeKind.Local).AddTicks(6098));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 11, 16, 40, 54, 578, DateTimeKind.Local).AddTicks(6109));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 11, 16, 40, 54, 578, DateTimeKind.Local).AddTicks(6111));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 11, 16, 40, 54, 580, DateTimeKind.Local).AddTicks(3394));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 11, 16, 40, 54, 580, DateTimeKind.Local).AddTicks(3563));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 11, 16, 40, 54, 580, DateTimeKind.Local).AddTicks(3568));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 11, 16, 40, 54, 580, DateTimeKind.Local).AddTicks(3570));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 11, 16, 40, 54, 580, DateTimeKind.Local).AddTicks(3572));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 6,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 11, 16, 40, 54, 580, DateTimeKind.Local).AddTicks(3575));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 7,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 11, 16, 40, 54, 580, DateTimeKind.Local).AddTicks(3577));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 8,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 11, 16, 40, 54, 580, DateTimeKind.Local).AddTicks(3585));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 9,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 11, 16, 40, 54, 580, DateTimeKind.Local).AddTicks(3587));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 10,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 11, 16, 40, 54, 580, DateTimeKind.Local).AddTicks(3603));

            migrationBuilder.UpdateData(
                table: "floors",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "BuildingId", "CreatedDate", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 4, 11, 12, 40, 54, 585, DateTimeKind.Utc).AddTicks(9198), null });

            migrationBuilder.UpdateData(
                table: "floors",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "BuildingId", "CreatedDate", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 4, 11, 12, 40, 54, 585, DateTimeKind.Utc).AddTicks(9506), null });

            migrationBuilder.UpdateData(
                table: "floors",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "BuildingId", "CreatedDate", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 4, 11, 12, 40, 54, 585, DateTimeKind.Utc).AddTicks(9508), null });

            migrationBuilder.UpdateData(
                table: "floors",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "BuildingId", "CreatedDate", "ModifiedDate" },
                values: new object[] { 0, new DateTime(2026, 4, 11, 12, 40, 54, 585, DateTimeKind.Utc).AddTicks(9509), null });

            migrationBuilder.CreateIndex(
                name: "IX_WorkOrders_AssetId",
                table: "WorkOrders",
                column: "AssetId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkOrders_FloorId",
                table: "WorkOrders",
                column: "FloorId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkOrders_RoomId",
                table: "WorkOrders",
                column: "RoomId");

            migrationBuilder.CreateIndex(
                name: "IX_work_order_materials_assigned_to_user_id",
                table: "work_order_materials",
                column: "assigned_to_user_id");

            migrationBuilder.CreateIndex(
                name: "IX_work_order_actions_AssignedToUserId",
                table: "work_order_actions",
                column: "AssignedToUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Floors_BuildingId",
                table: "floors",
                column: "BuildingId");

            migrationBuilder.CreateIndex(
                name: "IX_Buildings_LocationId",
                table: "Buildings",
                column: "LocationId");

            migrationBuilder.CreateIndex(
                name: "IX_Assets_AssetCode",
                table: "Assets",
                column: "AssetCode");

            migrationBuilder.CreateIndex(
                name: "IX_Assets_RoomId",
                table: "Assets",
                column: "RoomId");

            migrationBuilder.CreateIndex(
                name: "IX_Rooms_FloorId",
                table: "Rooms",
                column: "FloorId");

            migrationBuilder.CreateIndex(
                name: "IX_action_images_WorkOrderId",
                table: "work_order_action_images",
                column: "WorkOrderId");

            migrationBuilder.CreateIndex(
                name: "IX_work_order_action_images_ActionId",
                table: "work_order_action_images",
                column: "ActionId");

            migrationBuilder.CreateIndex(
                name: "IX_work_order_action_images_UploadedByUserId",
                table: "work_order_action_images",
                column: "UploadedByUserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Buildings_Locations_LocationId",
                table: "Buildings",
                column: "LocationId",
                principalTable: "Locations",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_floors_Buildings_BuildingId",
                table: "floors",
                column: "BuildingId",
                principalTable: "Buildings",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_work_order_actions_user_accounts_AssignedToUserId",
                table: "work_order_actions",
                column: "AssignedToUserId",
                principalTable: "user_accounts",
                principalColumn: "UserID",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_work_order_materials_user_accounts_assigned_to_user_id",
                table: "work_order_materials",
                column: "assigned_to_user_id",
                principalTable: "user_accounts",
                principalColumn: "UserID",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_WorkOrders_Assets_AssetId",
                table: "WorkOrders",
                column: "AssetId",
                principalTable: "Assets",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_WorkOrders_Rooms_RoomId",
                table: "WorkOrders",
                column: "RoomId",
                principalTable: "Rooms",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_WorkOrders_floors_FloorId",
                table: "WorkOrders",
                column: "FloorId",
                principalTable: "floors",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Buildings_Locations_LocationId",
                table: "Buildings");

            migrationBuilder.DropForeignKey(
                name: "FK_floors_Buildings_BuildingId",
                table: "floors");

            migrationBuilder.DropForeignKey(
                name: "FK_work_order_actions_user_accounts_AssignedToUserId",
                table: "work_order_actions");

            migrationBuilder.DropForeignKey(
                name: "FK_work_order_materials_user_accounts_assigned_to_user_id",
                table: "work_order_materials");

            migrationBuilder.DropForeignKey(
                name: "FK_WorkOrders_Assets_AssetId",
                table: "WorkOrders");

            migrationBuilder.DropForeignKey(
                name: "FK_WorkOrders_Rooms_RoomId",
                table: "WorkOrders");

            migrationBuilder.DropForeignKey(
                name: "FK_WorkOrders_floors_FloorId",
                table: "WorkOrders");

            migrationBuilder.DropTable(
                name: "Assets");

            migrationBuilder.DropTable(
                name: "SLAPriorityConfig");

            migrationBuilder.DropTable(
                name: "work_order_action_images");

            migrationBuilder.DropTable(
                name: "Rooms");

            migrationBuilder.DropIndex(
                name: "IX_WorkOrders_AssetId",
                table: "WorkOrders");

            migrationBuilder.DropIndex(
                name: "IX_WorkOrders_FloorId",
                table: "WorkOrders");

            migrationBuilder.DropIndex(
                name: "IX_WorkOrders_RoomId",
                table: "WorkOrders");

            migrationBuilder.DropIndex(
                name: "IX_work_order_materials_assigned_to_user_id",
                table: "work_order_materials");

            migrationBuilder.DropIndex(
                name: "IX_work_order_actions_AssignedToUserId",
                table: "work_order_actions");

            migrationBuilder.DropIndex(
                name: "IX_Floors_BuildingId",
                table: "floors");

            migrationBuilder.DropIndex(
                name: "IX_Buildings_LocationId",
                table: "Buildings");

            migrationBuilder.DropColumn(
                name: "AssetId",
                table: "WorkOrders");

            migrationBuilder.DropColumn(
                name: "AssignedTime",
                table: "WorkOrders");

            migrationBuilder.DropColumn(
                name: "AttendActualTime",
                table: "WorkOrders");

            migrationBuilder.DropColumn(
                name: "AttendDueTime",
                table: "WorkOrders");

            migrationBuilder.DropColumn(
                name: "AttendStatus",
                table: "WorkOrders");

            migrationBuilder.DropColumn(
                name: "CreatedTime",
                table: "WorkOrders");

            migrationBuilder.DropColumn(
                name: "CustomerReview",
                table: "WorkOrders");

            migrationBuilder.DropColumn(
                name: "FloorId",
                table: "WorkOrders");

            migrationBuilder.DropColumn(
                name: "ReportedTime",
                table: "WorkOrders");

            migrationBuilder.DropColumn(
                name: "ResolveActualTime",
                table: "WorkOrders");

            migrationBuilder.DropColumn(
                name: "ResolveDueTime",
                table: "WorkOrders");

            migrationBuilder.DropColumn(
                name: "ResolveStatus",
                table: "WorkOrders");

            migrationBuilder.DropColumn(
                name: "RespondActualTime",
                table: "WorkOrders");

            migrationBuilder.DropColumn(
                name: "RespondDueTime",
                table: "WorkOrders");

            migrationBuilder.DropColumn(
                name: "RespondStatus",
                table: "WorkOrders");

            migrationBuilder.DropColumn(
                name: "RoomId",
                table: "WorkOrders");

            migrationBuilder.DropColumn(
                name: "assigned_to_user_id",
                table: "work_order_materials");

            migrationBuilder.DropColumn(
                name: "AssignedToUserId",
                table: "work_order_actions");

            migrationBuilder.DropColumn(
                name: "BuildingId",
                table: "floors");

            migrationBuilder.DropColumn(
                name: "CreatedDate",
                table: "floors");

            migrationBuilder.DropColumn(
                name: "ModifiedDate",
                table: "floors");

            migrationBuilder.DropColumn(
                name: "LocationId",
                table: "Buildings");

            migrationBuilder.AddColumn<string>(
                name: "Floor",
                table: "WorkOrders",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "RoomNumber",
                table: "WorkOrders",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<int>(
                name: "BuildingId",
                table: "Locations",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "floors",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200);

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 7, 13, 32, 41, 467, DateTimeKind.Local).AddTicks(9326));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 7, 13, 32, 41, 468, DateTimeKind.Local).AddTicks(284));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 7, 13, 32, 41, 468, DateTimeKind.Local).AddTicks(286));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 7, 13, 32, 41, 468, DateTimeKind.Local).AddTicks(287));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 7, 13, 32, 41, 468, DateTimeKind.Local).AddTicks(289));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 7, 13, 32, 41, 468, DateTimeKind.Local).AddTicks(290));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 7, 13, 32, 41, 468, DateTimeKind.Local).AddTicks(318));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 8,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 7, 13, 32, 41, 468, DateTimeKind.Local).AddTicks(319));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 9,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 7, 13, 32, 41, 468, DateTimeKind.Local).AddTicks(321));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 10,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 7, 13, 32, 41, 468, DateTimeKind.Local).AddTicks(322));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 7, 13, 32, 41, 465, DateTimeKind.Local).AddTicks(880));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 7, 13, 32, 41, 466, DateTimeKind.Local).AddTicks(7232));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 7, 13, 32, 41, 466, DateTimeKind.Local).AddTicks(7253));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 7, 13, 32, 41, 466, DateTimeKind.Local).AddTicks(7255));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 7, 13, 32, 41, 470, DateTimeKind.Local).AddTicks(3066));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 7, 13, 32, 41, 470, DateTimeKind.Local).AddTicks(3736));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 7, 13, 32, 41, 470, DateTimeKind.Local).AddTicks(3743));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 7, 13, 32, 41, 470, DateTimeKind.Local).AddTicks(3748));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 7, 13, 32, 41, 470, DateTimeKind.Local).AddTicks(3752));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 6,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 7, 13, 32, 41, 470, DateTimeKind.Local).AddTicks(3756));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 7,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 7, 13, 32, 41, 470, DateTimeKind.Local).AddTicks(3760));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 8,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 7, 13, 32, 41, 470, DateTimeKind.Local).AddTicks(3764));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 9,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 7, 13, 32, 41, 470, DateTimeKind.Local).AddTicks(3769));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 10,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 7, 13, 32, 41, 470, DateTimeKind.Local).AddTicks(3777));
        }
    }
}
