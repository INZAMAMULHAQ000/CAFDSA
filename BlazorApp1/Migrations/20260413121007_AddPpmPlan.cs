using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BlazorApp1.Migrations
{
    /// <inheritdoc />
    public partial class AddPpmPlan : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PpmPlans",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LocationId = table.Column<int>(type: "int", nullable: true),
                    AssetId = table.Column<int>(type: "int", nullable: true),
                    FrequencyType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FrequencyInterval = table.Column<int>(type: "int", nullable: false),
                    DayOfWeek = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DayOfMonth = table.Column<int>(type: "int", nullable: true),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastRunDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NextRunDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PpmPlans", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PpmPlans_Assets_AssetId",
                        column: x => x.AssetId,
                        principalTable: "Assets",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_PpmPlans_Locations_LocationId",
                        column: x => x.LocationId,
                        principalTable: "Locations",
                        principalColumn: "Id");
                });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 13, 16, 10, 5, 379, DateTimeKind.Local).AddTicks(598));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 13, 16, 10, 5, 379, DateTimeKind.Local).AddTicks(1537));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 13, 16, 10, 5, 379, DateTimeKind.Local).AddTicks(1541));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 13, 16, 10, 5, 379, DateTimeKind.Local).AddTicks(1543));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 13, 16, 10, 5, 379, DateTimeKind.Local).AddTicks(1544));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 13, 16, 10, 5, 379, DateTimeKind.Local).AddTicks(1545));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 13, 16, 10, 5, 379, DateTimeKind.Local).AddTicks(1546));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 8,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 13, 16, 10, 5, 379, DateTimeKind.Local).AddTicks(1547));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 9,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 13, 16, 10, 5, 379, DateTimeKind.Local).AddTicks(1548));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 10,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 13, 16, 10, 5, 379, DateTimeKind.Local).AddTicks(1549));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 13, 16, 10, 5, 376, DateTimeKind.Local).AddTicks(100));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 13, 16, 10, 5, 377, DateTimeKind.Local).AddTicks(6239));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 13, 16, 10, 5, 377, DateTimeKind.Local).AddTicks(6260));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 13, 16, 10, 5, 377, DateTimeKind.Local).AddTicks(6263));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 13, 16, 10, 5, 381, DateTimeKind.Local).AddTicks(4546));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 13, 16, 10, 5, 381, DateTimeKind.Local).AddTicks(5014));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 13, 16, 10, 5, 381, DateTimeKind.Local).AddTicks(5020));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 13, 16, 10, 5, 381, DateTimeKind.Local).AddTicks(5023));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 13, 16, 10, 5, 381, DateTimeKind.Local).AddTicks(5027));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 6,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 13, 16, 10, 5, 381, DateTimeKind.Local).AddTicks(5030));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 7,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 13, 16, 10, 5, 381, DateTimeKind.Local).AddTicks(5033));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 8,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 13, 16, 10, 5, 381, DateTimeKind.Local).AddTicks(5045));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 9,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 13, 16, 10, 5, 381, DateTimeKind.Local).AddTicks(5049));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 10,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 13, 16, 10, 5, 381, DateTimeKind.Local).AddTicks(5057));

            migrationBuilder.UpdateData(
                table: "floors",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 13, 12, 10, 5, 394, DateTimeKind.Utc).AddTicks(5383));

            migrationBuilder.UpdateData(
                table: "floors",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 13, 12, 10, 5, 394, DateTimeKind.Utc).AddTicks(6098));

            migrationBuilder.UpdateData(
                table: "floors",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 13, 12, 10, 5, 394, DateTimeKind.Utc).AddTicks(6100));

            migrationBuilder.UpdateData(
                table: "floors",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 13, 12, 10, 5, 394, DateTimeKind.Utc).AddTicks(6102));

            migrationBuilder.CreateIndex(
                name: "IX_PpmPlans_AssetId",
                table: "PpmPlans",
                column: "AssetId");

            migrationBuilder.CreateIndex(
                name: "IX_PpmPlans_LocationId",
                table: "PpmPlans",
                column: "LocationId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PpmPlans");

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 11, 16, 40, 54, 579, DateTimeKind.Local).AddTicks(1331));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 11, 16, 40, 54, 579, DateTimeKind.Local).AddTicks(1752));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 11, 16, 40, 54, 579, DateTimeKind.Local).AddTicks(1754));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 11, 16, 40, 54, 579, DateTimeKind.Local).AddTicks(1755));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 11, 16, 40, 54, 579, DateTimeKind.Local).AddTicks(1756));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 11, 16, 40, 54, 579, DateTimeKind.Local).AddTicks(1756));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 11, 16, 40, 54, 579, DateTimeKind.Local).AddTicks(1757));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 8,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 11, 16, 40, 54, 579, DateTimeKind.Local).AddTicks(1758));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 9,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 11, 16, 40, 54, 579, DateTimeKind.Local).AddTicks(1759));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 10,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 11, 16, 40, 54, 579, DateTimeKind.Local).AddTicks(1759));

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
                column: "CreatedDate",
                value: new DateTime(2026, 4, 11, 12, 40, 54, 585, DateTimeKind.Utc).AddTicks(9198));

            migrationBuilder.UpdateData(
                table: "floors",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 11, 12, 40, 54, 585, DateTimeKind.Utc).AddTicks(9506));

            migrationBuilder.UpdateData(
                table: "floors",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 11, 12, 40, 54, 585, DateTimeKind.Utc).AddTicks(9508));

            migrationBuilder.UpdateData(
                table: "floors",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 11, 12, 40, 54, 585, DateTimeKind.Utc).AddTicks(9509));
        }
    }
}
