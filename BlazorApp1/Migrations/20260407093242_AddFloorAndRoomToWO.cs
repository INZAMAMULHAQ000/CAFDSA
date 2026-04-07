using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace BlazorApp1.Migrations
{
    /// <inheritdoc />
    public partial class AddFloorAndRoomToWO : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.AlterColumn<DateTime>(
                name: "ReportedDate",
                table: "WorkOrders",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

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

            migrationBuilder.AddColumn<int>(
                name: "CompletedByUserId",
                table: "work_order_actions",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CompletedDate",
                table: "work_order_actions",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsMandatory",
                table: "work_order_actions",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "Remarks",
                table: "work_order_actions",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Status",
                table: "work_order_actions",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "IssueDescriptions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Description = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IssueDescriptions", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "work_order_materials",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    WorkOrderId = table.Column<int>(type: "int", nullable: false),
                    ItemName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    QuantityUsed = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Unit = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    UsedByUserId = table.Column<int>(type: "int", nullable: false),
                    UsedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_work_order_materials", x => x.Id);
                    table.ForeignKey(
                        name: "FK_work_order_materials_WorkOrders_WorkOrderId",
                        column: x => x.WorkOrderId,
                        principalTable: "WorkOrders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_work_order_materials_user_accounts_UsedByUserId",
                        column: x => x.UsedByUserId,
                        principalTable: "user_accounts",
                        principalColumn: "UserID",
                        onDelete: ReferentialAction.Restrict);
                });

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
                table: "Categories",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Code", "Description" },
                values: new object[] { "MECH", "Mechanical" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Code", "Description" },
                values: new object[] { "HVAC", "Heating Ventillation Air-Conditioning" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Code", "Description" },
                values: new object[] { "CHWS", "Chilled Water Systems" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Code", "Description" },
                values: new object[] { "ELEC", "Electrical Systems" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Code", "Description" },
                values: new object[] { "PLMB", "Plumbing Systems" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Code", "Description" },
                values: new object[] { "ELVV", "Elevators & Vertical Transport" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "Code", "Description" },
                values: new object[] { "ARC", "Architectural Assets" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "Code", "Description" },
                values: new object[] { "CVL", "Civil Assets" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "Code", "Description" },
                values: new object[] { "STR", "Structural Assets" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "Code", "Description" },
                values: new object[] { "ICT", "Information & Communication Technology" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "Code", "Description" },
                values: new object[] { "SEC", "Security Systems" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "Code", "Description" },
                values: new object[] { "FLS", "Fire & Life Safety" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "Code", "Description" },
                values: new object[] { "VEH", "Buggies & Operational Vehicles" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "Code", "Description" },
                values: new object[] { "BIO", "Biological Assets" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "Code", "Description" },
                values: new object[] { "TOOL", "Operational Tools & Cleaning Equipement" });

            migrationBuilder.InsertData(
                table: "IssueDescriptions",
                columns: new[] { "Id", "Description", "IsActive" },
                values: new object[,]
                {
                    { 1, "AC Not Cooling", true },
                    { 2, "Broken Window", true },
                    { 3, "Leaking Pipe", true },
                    { 4, "Flickering Lights", true },
                    { 5, "Door Handle Loose", true },
                    { 6, "Elevator Stuck", true },
                    { 7, "Smell of Burning", true },
                    { 8, "Water Leakage from Ceiling", true },
                    { 9, "Toilet Clogged", true },
                    { 10, "Power Outage in Office", true },
                    { 11, "Pest Control Required", true },
                    { 12, "Furniture Repair", true },
                    { 13, "Painting Required", true },
                    { 14, "Carpeting Torn", true },
                    { 15, "Fire Alarm Beeping", true },
                    { 16, "Emergency Exit Blocked", true },
                    { 17, "Internet Connectivity Issue", true },
                    { 18, "Printer Not Responding", true },
                    { 19, "Broken Lock on Storage Room", true },
                    { 20, "Spilled Liquid in Hallway", true },
                    { 21, "Waste Bin Overflowing", true },
                    { 22, "Vandalism/Graffiti", true },
                    { 23, "Excessive Noise from HVAC", true },
                    { 24, "Slippery Floor Warning Needed", true },
                    { 25, "Light Bulb Needs Replacement", true },
                    { 26, "Faulty Power Socket", true },
                    { 27, "Broken Desk Chair", true },
                    { 28, "Air Purifier Filter Replacement", true },
                    { 29, "Clogged Drain in Cafeteria", true },
                    { 30, "Thermostat Malfunction", true },
                    { 31, "Wall Crack Inspection", true },
                    { 32, "Roof Leakage After Rain", true },
                    { 33, "Infestation of Ants", true },
                    { 34, "Faulty Projector in Meeting Room", true },
                    { 35, "Loose Electrical Wiring", true },
                    { 36, "Security Camera Blind Spot", true },
                    { 37, "Intercom System Not Working", true },
                    { 38, "Broken Mirror in Restroom", true },
                    { 39, "Hand Sanitizer Dispenser Empty", true },
                    { 40, "Stair Tread Worn Out", true },
                    { 41, "Automatic Door Sensor Fail", true },
                    { 42, "Pantry Sink Faucet Leaking", true },
                    { 43, "Damaged Partition Wall", true },
                    { 44, "Broken Blind/Shade", true },
                    { 45, "Cooler Water Supply Issue", true },
                    { 46, "Gym Equipment Malfunction", true },
                    { 47, "Parking Lot Light Out", true },
                    { 48, "Landscape Sprinkler Broken", true },
                    { 49, "Main Entry Gate Jammed", true },
                    { 50, "External Wall Paint Peeling", true }
                });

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

            migrationBuilder.CreateIndex(
                name: "IX_work_order_actions_CompletedByUserId",
                table: "work_order_actions",
                column: "CompletedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_work_order_materials_UsedByUserId",
                table: "work_order_materials",
                column: "UsedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_work_order_materials_WorkOrderId",
                table: "work_order_materials",
                column: "WorkOrderId");

            migrationBuilder.AddForeignKey(
                name: "FK_work_order_actions_user_accounts_CompletedByUserId",
                table: "work_order_actions",
                column: "CompletedByUserId",
                principalTable: "user_accounts",
                principalColumn: "UserID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_work_order_actions_user_accounts_CompletedByUserId",
                table: "work_order_actions");

            migrationBuilder.DropTable(
                name: "IssueDescriptions");

            migrationBuilder.DropTable(
                name: "work_order_materials");

            migrationBuilder.DropIndex(
                name: "IX_work_order_actions_CompletedByUserId",
                table: "work_order_actions");

            migrationBuilder.DropColumn(
                name: "Floor",
                table: "WorkOrders");

            migrationBuilder.DropColumn(
                name: "RoomNumber",
                table: "WorkOrders");

            migrationBuilder.DropColumn(
                name: "CompletedByUserId",
                table: "work_order_actions");

            migrationBuilder.DropColumn(
                name: "CompletedDate",
                table: "work_order_actions");

            migrationBuilder.DropColumn(
                name: "IsMandatory",
                table: "work_order_actions");

            migrationBuilder.DropColumn(
                name: "Remarks",
                table: "work_order_actions");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "work_order_actions");

            migrationBuilder.AlterColumn<DateTime>(
                name: "ReportedDate",
                table: "WorkOrders",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 6, 12, 20, 40, 315, DateTimeKind.Local).AddTicks(7833));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 6, 12, 20, 40, 315, DateTimeKind.Local).AddTicks(8535));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 6, 12, 20, 40, 315, DateTimeKind.Local).AddTicks(8537));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 6, 12, 20, 40, 315, DateTimeKind.Local).AddTicks(8538));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 6, 12, 20, 40, 315, DateTimeKind.Local).AddTicks(8539));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 6, 12, 20, 40, 315, DateTimeKind.Local).AddTicks(8540));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 6, 12, 20, 40, 315, DateTimeKind.Local).AddTicks(8540));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 8,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 6, 12, 20, 40, 315, DateTimeKind.Local).AddTicks(8541));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 9,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 6, 12, 20, 40, 315, DateTimeKind.Local).AddTicks(8542));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 10,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 6, 12, 20, 40, 315, DateTimeKind.Local).AddTicks(8543));

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Code", "Description" },
                values: new object[] { "Portering", "5.4.5 Steam and Condensate Distribution" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Code", "Description" },
                values: new object[] { "Access Control", "Auto Doors" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Code", "Description" },
                values: new object[] { "Accidents & Incidents", "Incident - MAJOR" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Code", "Description" },
                values: new object[] { "Accidents & Incidents", "Incident - Minor" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Code", "Description" },
                values: new object[] { "Accidents & Incidents", "Injury/Accident" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Code", "Description" },
                values: new object[] { "Actuators", "Actuators" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "Code", "Description" },
                values: new object[] { "Actuators", "Actuators" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "Code", "Description" },
                values: new object[] { "Air Conditioning", "Air Conditioning" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "Code", "Description" },
                values: new object[] { "Air Handling Units", "Air Handling Units" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "Code", "Description" },
                values: new object[] { "Audit & Inspection", "Bio Hazards Storage" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "Code", "Description" },
                values: new object[] { "Audit & Inspection", "Building Inspection" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "Code", "Description" },
                values: new object[] { "Audit & Inspection", "Chemical Storage" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "Code", "Description" },
                values: new object[] { "Audit & Inspection", "Drugs & Medication Storage" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "Code", "Description" },
                values: new object[] { "Audit & Inspection", "Location Inspection" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "Code", "Description" },
                values: new object[] { "Audit & Inspection", "QA/QC" });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "Code", "Description" },
                values: new object[,]
                {
                    { 16, "Audit & Inspection", "Site Inspection" },
                    { 17, "Audit & Inspection", "Storage" },
                    { 18, "Audit & Inspection", "Waste Management" },
                    { 19, "Belts", "Belts" },
                    { 20, "Boiler - Oil", "Boiler - Oil" },
                    { 21, "Boilers/Heat Generators", "Boilers/Heat Generators" },
                    { 22, "Building Management Systems", "Building Management Systems" },
                    { 23, "Burners", "Burners" }
                });

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 6, 12, 20, 40, 313, DateTimeKind.Local).AddTicks(6550));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 6, 12, 20, 40, 314, DateTimeKind.Local).AddTicks(8660));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 6, 12, 20, 40, 314, DateTimeKind.Local).AddTicks(8686));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 6, 12, 20, 40, 314, DateTimeKind.Local).AddTicks(8688));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 6, 12, 20, 40, 317, DateTimeKind.Local).AddTicks(6018));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 6, 12, 20, 40, 317, DateTimeKind.Local).AddTicks(6384));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 6, 12, 20, 40, 317, DateTimeKind.Local).AddTicks(6389));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 6, 12, 20, 40, 317, DateTimeKind.Local).AddTicks(6392));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 6, 12, 20, 40, 317, DateTimeKind.Local).AddTicks(6395));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 6,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 6, 12, 20, 40, 317, DateTimeKind.Local).AddTicks(6398));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 7,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 6, 12, 20, 40, 317, DateTimeKind.Local).AddTicks(6401));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 8,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 6, 12, 20, 40, 317, DateTimeKind.Local).AddTicks(6403));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 9,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 6, 12, 20, 40, 317, DateTimeKind.Local).AddTicks(6426));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 10,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 6, 12, 20, 40, 317, DateTimeKind.Local).AddTicks(6433));
        }
    }
}
