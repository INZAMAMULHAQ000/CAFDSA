using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BlazorApp1.Migrations
{
    /// <inheritdoc />
    public partial class FixSeedDataConstraintsFinal : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 16, 10, 56, 31, 744, DateTimeKind.Local).AddTicks(1319));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 16, 10, 56, 31, 744, DateTimeKind.Local).AddTicks(2099));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 16, 10, 56, 31, 744, DateTimeKind.Local).AddTicks(2102));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "BuildingCode", "CreatedDate" },
                values: new object[] { "B04", new DateTime(2026, 4, 16, 10, 56, 31, 744, DateTimeKind.Local).AddTicks(2103) });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "BuildingCode", "CreatedDate" },
                values: new object[] { "B05", new DateTime(2026, 4, 16, 10, 56, 31, 744, DateTimeKind.Local).AddTicks(2104) });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "BuildingCode", "CreatedDate" },
                values: new object[] { "B06", new DateTime(2026, 4, 16, 10, 56, 31, 744, DateTimeKind.Local).AddTicks(2105) });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "BuildingCode", "CreatedDate" },
                values: new object[] { "B07", new DateTime(2026, 4, 16, 10, 56, 31, 744, DateTimeKind.Local).AddTicks(2106) });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "BuildingCode", "CreatedDate" },
                values: new object[] { "B08", new DateTime(2026, 4, 16, 10, 56, 31, 744, DateTimeKind.Local).AddTicks(2107) });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "BuildingCode", "CreatedDate" },
                values: new object[] { "B09", new DateTime(2026, 4, 16, 10, 56, 31, 744, DateTimeKind.Local).AddTicks(2108) });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "BuildingCode", "CreatedDate" },
                values: new object[] { "B10", new DateTime(2026, 4, 16, 10, 56, 31, 744, DateTimeKind.Local).AddTicks(2109) });

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 16, 10, 56, 31, 742, DateTimeKind.Local).AddTicks(3917));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 16, 10, 56, 31, 743, DateTimeKind.Local).AddTicks(3586));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 16, 10, 56, 31, 743, DateTimeKind.Local).AddTicks(3596));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 16, 10, 56, 31, 743, DateTimeKind.Local).AddTicks(3597));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 16, 10, 56, 31, 745, DateTimeKind.Local).AddTicks(6895));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 16, 10, 56, 31, 745, DateTimeKind.Local).AddTicks(7176));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 16, 10, 56, 31, 745, DateTimeKind.Local).AddTicks(7181));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 16, 10, 56, 31, 745, DateTimeKind.Local).AddTicks(7186));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 16, 10, 56, 31, 745, DateTimeKind.Local).AddTicks(7189));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 6,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 16, 10, 56, 31, 745, DateTimeKind.Local).AddTicks(7205));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 7,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 16, 10, 56, 31, 745, DateTimeKind.Local).AddTicks(7208));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 8,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 16, 10, 56, 31, 745, DateTimeKind.Local).AddTicks(7211));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 9,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 16, 10, 56, 31, 745, DateTimeKind.Local).AddTicks(7213));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 10,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 16, 10, 56, 31, 745, DateTimeKind.Local).AddTicks(7219));

            migrationBuilder.UpdateData(
                table: "floors",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "BuildingId", "CreatedDate", "FloorCode" },
                values: new object[] { 1, new DateTime(2026, 4, 16, 6, 56, 31, 754, DateTimeKind.Utc).AddTicks(7995), "F00" });

            migrationBuilder.UpdateData(
                table: "floors",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "BuildingId", "CreatedDate", "FloorCode" },
                values: new object[] { 1, new DateTime(2026, 4, 16, 6, 56, 31, 754, DateTimeKind.Utc).AddTicks(8895), "F01" });

            migrationBuilder.UpdateData(
                table: "floors",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "BuildingId", "CreatedDate", "FloorCode" },
                values: new object[] { 1, new DateTime(2026, 4, 16, 6, 56, 31, 754, DateTimeKind.Utc).AddTicks(8898), "F02" });

            migrationBuilder.UpdateData(
                table: "floors",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "BuildingId", "CreatedDate", "FloorCode" },
                values: new object[] { 1, new DateTime(2026, 4, 16, 6, 56, 31, 754, DateTimeKind.Utc).AddTicks(8899), "F03" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 16, 10, 50, 32, 40, DateTimeKind.Local).AddTicks(8925));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 16, 10, 50, 32, 40, DateTimeKind.Local).AddTicks(9695));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 16, 10, 50, 32, 40, DateTimeKind.Local).AddTicks(9697));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "BuildingCode", "CreatedDate" },
                values: new object[] { "", new DateTime(2026, 4, 16, 10, 50, 32, 40, DateTimeKind.Local).AddTicks(9699) });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "BuildingCode", "CreatedDate" },
                values: new object[] { "", new DateTime(2026, 4, 16, 10, 50, 32, 40, DateTimeKind.Local).AddTicks(9699) });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "BuildingCode", "CreatedDate" },
                values: new object[] { "", new DateTime(2026, 4, 16, 10, 50, 32, 40, DateTimeKind.Local).AddTicks(9700) });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "BuildingCode", "CreatedDate" },
                values: new object[] { "", new DateTime(2026, 4, 16, 10, 50, 32, 40, DateTimeKind.Local).AddTicks(9701) });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "BuildingCode", "CreatedDate" },
                values: new object[] { "", new DateTime(2026, 4, 16, 10, 50, 32, 40, DateTimeKind.Local).AddTicks(9702) });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "BuildingCode", "CreatedDate" },
                values: new object[] { "", new DateTime(2026, 4, 16, 10, 50, 32, 40, DateTimeKind.Local).AddTicks(9703) });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "BuildingCode", "CreatedDate" },
                values: new object[] { "", new DateTime(2026, 4, 16, 10, 50, 32, 40, DateTimeKind.Local).AddTicks(9704) });

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 16, 10, 50, 32, 39, DateTimeKind.Local).AddTicks(1601));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 16, 10, 50, 32, 40, DateTimeKind.Local).AddTicks(2064));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 16, 10, 50, 32, 40, DateTimeKind.Local).AddTicks(2078));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 16, 10, 50, 32, 40, DateTimeKind.Local).AddTicks(2079));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 16, 10, 50, 32, 42, DateTimeKind.Local).AddTicks(3809));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 16, 10, 50, 32, 42, DateTimeKind.Local).AddTicks(4211));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 16, 10, 50, 32, 42, DateTimeKind.Local).AddTicks(4240));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 16, 10, 50, 32, 42, DateTimeKind.Local).AddTicks(4246));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 16, 10, 50, 32, 42, DateTimeKind.Local).AddTicks(4251));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 6,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 16, 10, 50, 32, 42, DateTimeKind.Local).AddTicks(4257));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 7,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 16, 10, 50, 32, 42, DateTimeKind.Local).AddTicks(4420));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 8,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 16, 10, 50, 32, 42, DateTimeKind.Local).AddTicks(4424));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 9,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 16, 10, 50, 32, 42, DateTimeKind.Local).AddTicks(4428));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 10,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 16, 10, 50, 32, 42, DateTimeKind.Local).AddTicks(4436));

            migrationBuilder.UpdateData(
                table: "floors",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "BuildingId", "CreatedDate", "FloorCode" },
                values: new object[] { 0, new DateTime(2026, 4, 16, 6, 50, 32, 51, DateTimeKind.Utc).AddTicks(8016), "" });

            migrationBuilder.UpdateData(
                table: "floors",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "BuildingId", "CreatedDate", "FloorCode" },
                values: new object[] { 0, new DateTime(2026, 4, 16, 6, 50, 32, 51, DateTimeKind.Utc).AddTicks(8535), "" });

            migrationBuilder.UpdateData(
                table: "floors",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "BuildingId", "CreatedDate", "FloorCode" },
                values: new object[] { 0, new DateTime(2026, 4, 16, 6, 50, 32, 51, DateTimeKind.Utc).AddTicks(8537), "" });

            migrationBuilder.UpdateData(
                table: "floors",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "BuildingId", "CreatedDate", "FloorCode" },
                values: new object[] { 0, new DateTime(2026, 4, 16, 6, 50, 32, 51, DateTimeKind.Utc).AddTicks(8538), "" });
        }
    }
}
