using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace BlazorApp1.Migrations
{
    /// <inheritdoc />
    public partial class AddUniversalLookupAndFixGeographic : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {


            migrationBuilder.CreateTable(
                name: "universal_lookup_values",
                columns: table => new
                {
                    UniversalLookupId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Category = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Value = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    ModuleScope = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    SortOrder = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_universal_lookup_values", x => x.UniversalLookupId);
                });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 20, 10, 51, 50, 707, DateTimeKind.Local).AddTicks(9497));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 20, 10, 51, 50, 707, DateTimeKind.Local).AddTicks(9931));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 20, 10, 51, 50, 707, DateTimeKind.Local).AddTicks(9932));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 20, 10, 51, 50, 707, DateTimeKind.Local).AddTicks(9933));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 20, 10, 51, 50, 707, DateTimeKind.Local).AddTicks(9934));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 20, 10, 51, 50, 707, DateTimeKind.Local).AddTicks(9935));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 20, 10, 51, 50, 707, DateTimeKind.Local).AddTicks(9936));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 8,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 20, 10, 51, 50, 707, DateTimeKind.Local).AddTicks(9937));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 9,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 20, 10, 51, 50, 707, DateTimeKind.Local).AddTicks(9937));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 10,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 20, 10, 51, 50, 707, DateTimeKind.Local).AddTicks(9938));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 20, 10, 51, 50, 706, DateTimeKind.Local).AddTicks(5742));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 20, 10, 51, 50, 707, DateTimeKind.Local).AddTicks(3751));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 20, 10, 51, 50, 707, DateTimeKind.Local).AddTicks(3760));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 20, 10, 51, 50, 707, DateTimeKind.Local).AddTicks(3761));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 20, 10, 51, 50, 707, DateTimeKind.Local).AddTicks(3762));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 20, 10, 51, 50, 707, DateTimeKind.Local).AddTicks(3763));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 20, 10, 51, 50, 707, DateTimeKind.Local).AddTicks(3764));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 8,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 20, 10, 51, 50, 707, DateTimeKind.Local).AddTicks(3765));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 9,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 20, 10, 51, 50, 707, DateTimeKind.Local).AddTicks(3766));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 10,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 20, 10, 51, 50, 707, DateTimeKind.Local).AddTicks(3767));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 11,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 20, 10, 51, 50, 707, DateTimeKind.Local).AddTicks(3767));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 12,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 20, 10, 51, 50, 707, DateTimeKind.Local).AddTicks(3768));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 13,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 20, 10, 51, 50, 707, DateTimeKind.Local).AddTicks(3770));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 14,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 20, 10, 51, 50, 707, DateTimeKind.Local).AddTicks(3770));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 15,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 20, 10, 51, 50, 707, DateTimeKind.Local).AddTicks(3783));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 16,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 20, 10, 51, 50, 707, DateTimeKind.Local).AddTicks(3802));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 17,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 20, 10, 51, 50, 707, DateTimeKind.Local).AddTicks(3803));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 18,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 20, 10, 51, 50, 707, DateTimeKind.Local).AddTicks(3804));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 19,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 20, 10, 51, 50, 707, DateTimeKind.Local).AddTicks(3805));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 20,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 20, 10, 51, 50, 707, DateTimeKind.Local).AddTicks(3806));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 21,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 20, 10, 51, 50, 707, DateTimeKind.Local).AddTicks(3807));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 22,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 20, 10, 51, 50, 707, DateTimeKind.Local).AddTicks(3807));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 23,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 20, 10, 51, 50, 707, DateTimeKind.Local).AddTicks(3808));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 24,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 20, 10, 51, 50, 707, DateTimeKind.Local).AddTicks(3809));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 20, 10, 51, 50, 709, DateTimeKind.Local).AddTicks(1496));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 20, 10, 51, 50, 709, DateTimeKind.Local).AddTicks(1687));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 20, 10, 51, 50, 709, DateTimeKind.Local).AddTicks(1693));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 20, 10, 51, 50, 709, DateTimeKind.Local).AddTicks(1705));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 20, 10, 51, 50, 709, DateTimeKind.Local).AddTicks(1708));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 6,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 20, 10, 51, 50, 709, DateTimeKind.Local).AddTicks(1710));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 7,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 20, 10, 51, 50, 709, DateTimeKind.Local).AddTicks(1712));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 8,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 20, 10, 51, 50, 709, DateTimeKind.Local).AddTicks(1723));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 9,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 20, 10, 51, 50, 709, DateTimeKind.Local).AddTicks(1725));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 10,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 20, 10, 51, 50, 709, DateTimeKind.Local).AddTicks(1735));

            migrationBuilder.InsertData(
                table: "universal_lookup_values",
                columns: new[] { "UniversalLookupId", "Category", "CreatedDate", "IsActive", "ModuleScope", "SortOrder", "Value" },
                values: new object[,]
                {
                    { 1, "Condition", new DateTime(2026, 2, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "Location", 1, "Excellent" },
                    { 2, "Condition", new DateTime(2026, 2, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "Location", 2, "Good" },
                    { 3, "Condition", new DateTime(2026, 2, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "Location", 3, "Fair" },
                    { 4, "Condition", new DateTime(2026, 2, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "Location", 4, "Poor" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "universal_lookup_values");



            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 19, 10, 37, 34, 374, DateTimeKind.Local).AddTicks(2163));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 19, 10, 37, 34, 374, DateTimeKind.Local).AddTicks(2565));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 19, 10, 37, 34, 374, DateTimeKind.Local).AddTicks(2567));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 19, 10, 37, 34, 374, DateTimeKind.Local).AddTicks(2568));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 19, 10, 37, 34, 374, DateTimeKind.Local).AddTicks(2569));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 19, 10, 37, 34, 374, DateTimeKind.Local).AddTicks(2570));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 19, 10, 37, 34, 374, DateTimeKind.Local).AddTicks(2570));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 8,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 19, 10, 37, 34, 374, DateTimeKind.Local).AddTicks(2571));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 9,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 19, 10, 37, 34, 374, DateTimeKind.Local).AddTicks(2572));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 10,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 19, 10, 37, 34, 374, DateTimeKind.Local).AddTicks(2573));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 19, 10, 37, 34, 372, DateTimeKind.Local).AddTicks(9380));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 19, 10, 37, 34, 373, DateTimeKind.Local).AddTicks(6962));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 19, 10, 37, 34, 373, DateTimeKind.Local).AddTicks(6970));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 19, 10, 37, 34, 373, DateTimeKind.Local).AddTicks(6971));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 19, 10, 37, 34, 373, DateTimeKind.Local).AddTicks(6972));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 19, 10, 37, 34, 373, DateTimeKind.Local).AddTicks(6973));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 19, 10, 37, 34, 373, DateTimeKind.Local).AddTicks(6974));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 8,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 19, 10, 37, 34, 373, DateTimeKind.Local).AddTicks(6975));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 9,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 19, 10, 37, 34, 373, DateTimeKind.Local).AddTicks(6976));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 10,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 19, 10, 37, 34, 373, DateTimeKind.Local).AddTicks(6977));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 11,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 19, 10, 37, 34, 373, DateTimeKind.Local).AddTicks(6977));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 12,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 19, 10, 37, 34, 373, DateTimeKind.Local).AddTicks(6978));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 13,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 19, 10, 37, 34, 373, DateTimeKind.Local).AddTicks(6979));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 14,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 19, 10, 37, 34, 373, DateTimeKind.Local).AddTicks(6980));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 15,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 19, 10, 37, 34, 373, DateTimeKind.Local).AddTicks(6981));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 16,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 19, 10, 37, 34, 373, DateTimeKind.Local).AddTicks(6994));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 17,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 19, 10, 37, 34, 373, DateTimeKind.Local).AddTicks(6995));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 18,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 19, 10, 37, 34, 373, DateTimeKind.Local).AddTicks(6996));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 19,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 19, 10, 37, 34, 373, DateTimeKind.Local).AddTicks(6997));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 20,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 19, 10, 37, 34, 373, DateTimeKind.Local).AddTicks(6998));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 21,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 19, 10, 37, 34, 373, DateTimeKind.Local).AddTicks(6999));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 22,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 19, 10, 37, 34, 373, DateTimeKind.Local).AddTicks(7011));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 23,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 19, 10, 37, 34, 373, DateTimeKind.Local).AddTicks(7012));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 24,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 19, 10, 37, 34, 373, DateTimeKind.Local).AddTicks(7012));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 19, 10, 37, 34, 375, DateTimeKind.Local).AddTicks(4576));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 19, 10, 37, 34, 375, DateTimeKind.Local).AddTicks(4770));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 19, 10, 37, 34, 375, DateTimeKind.Local).AddTicks(4774));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 19, 10, 37, 34, 375, DateTimeKind.Local).AddTicks(4777));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 19, 10, 37, 34, 375, DateTimeKind.Local).AddTicks(4779));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 6,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 19, 10, 37, 34, 375, DateTimeKind.Local).AddTicks(4791));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 7,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 19, 10, 37, 34, 375, DateTimeKind.Local).AddTicks(4794));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 8,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 19, 10, 37, 34, 375, DateTimeKind.Local).AddTicks(4802));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 9,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 19, 10, 37, 34, 375, DateTimeKind.Local).AddTicks(4804));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 10,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 19, 10, 37, 34, 375, DateTimeKind.Local).AddTicks(4810));
        }
    }
}
