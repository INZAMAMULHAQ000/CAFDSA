using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BlazorApp1.Migrations
{
    /// <inheritdoc />
    public partial class FixHierarchyStructuralInversionFinal : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Buildings_Locations",
                table: "Buildings");

            migrationBuilder.DropForeignKey(
                name: "FK_Locations_Buildings_BuildingId",
                table: "Locations");

            migrationBuilder.DropIndex(
                name: "IX_Locations_BuildingId",
                table: "Locations");

            migrationBuilder.DropColumn(
                name: "BuildingId",
                table: "Locations");

            migrationBuilder.AlterColumn<int>(
                name: "LocationId",
                table: "Buildings",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedDate", "LocationId" },
                values: new object[] { new DateTime(2026, 4, 16, 11, 11, 25, 431, DateTimeKind.Local).AddTicks(59), 1 });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedDate", "LocationId" },
                values: new object[] { new DateTime(2026, 4, 16, 11, 11, 25, 431, DateTimeKind.Local).AddTicks(1042), 1 });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedDate", "LocationId" },
                values: new object[] { new DateTime(2026, 4, 16, 11, 11, 25, 431, DateTimeKind.Local).AddTicks(1045), 1 });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedDate", "LocationId" },
                values: new object[] { new DateTime(2026, 4, 16, 11, 11, 25, 431, DateTimeKind.Local).AddTicks(1046), 1 });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedDate", "LocationId" },
                values: new object[] { new DateTime(2026, 4, 16, 11, 11, 25, 431, DateTimeKind.Local).AddTicks(1048), 1 });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedDate", "LocationId" },
                values: new object[] { new DateTime(2026, 4, 16, 11, 11, 25, 431, DateTimeKind.Local).AddTicks(1049), 1 });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreatedDate", "LocationId" },
                values: new object[] { new DateTime(2026, 4, 16, 11, 11, 25, 431, DateTimeKind.Local).AddTicks(1050), 1 });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreatedDate", "LocationId" },
                values: new object[] { new DateTime(2026, 4, 16, 11, 11, 25, 431, DateTimeKind.Local).AddTicks(1051), 1 });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreatedDate", "LocationId" },
                values: new object[] { new DateTime(2026, 4, 16, 11, 11, 25, 431, DateTimeKind.Local).AddTicks(1053), 1 });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "CreatedDate", "LocationId" },
                values: new object[] { new DateTime(2026, 4, 16, 11, 11, 25, 431, DateTimeKind.Local).AddTicks(1054), 1 });

            // migrationBuilder.InsertData(
            //     table: "Locations",
            //     columns: new[] { "Id", "Description", "Floor", "LocationCode", "LocationNo", "Name" },
            //     values: new object[] { 1, null, null, "SITE01", null, "Main Site" });

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 16, 11, 11, 25, 428, DateTimeKind.Local).AddTicks(8053));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 16, 11, 11, 25, 429, DateTimeKind.Local).AddTicks(9991));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 16, 11, 11, 25, 430, DateTimeKind.Local).AddTicks(4));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 16, 11, 11, 25, 430, DateTimeKind.Local).AddTicks(6));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 16, 11, 11, 25, 432, DateTimeKind.Local).AddTicks(6157));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 16, 11, 11, 25, 432, DateTimeKind.Local).AddTicks(6443));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 16, 11, 11, 25, 432, DateTimeKind.Local).AddTicks(6448));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 16, 11, 11, 25, 432, DateTimeKind.Local).AddTicks(6451));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 16, 11, 11, 25, 432, DateTimeKind.Local).AddTicks(6454));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 6,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 16, 11, 11, 25, 432, DateTimeKind.Local).AddTicks(6456));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 7,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 16, 11, 11, 25, 432, DateTimeKind.Local).AddTicks(6459));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 8,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 16, 11, 11, 25, 432, DateTimeKind.Local).AddTicks(6461));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 9,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 16, 11, 11, 25, 432, DateTimeKind.Local).AddTicks(6463));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 10,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 16, 11, 11, 25, 432, DateTimeKind.Local).AddTicks(6469));

            migrationBuilder.UpdateData(
                table: "floors",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 16, 7, 11, 25, 440, DateTimeKind.Utc).AddTicks(5066));

            migrationBuilder.UpdateData(
                table: "floors",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 16, 7, 11, 25, 440, DateTimeKind.Utc).AddTicks(5953));

            migrationBuilder.UpdateData(
                table: "floors",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 16, 7, 11, 25, 440, DateTimeKind.Utc).AddTicks(5956));

            migrationBuilder.UpdateData(
                table: "floors",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 16, 7, 11, 25, 440, DateTimeKind.Utc).AddTicks(5957));

            migrationBuilder.AddForeignKey(
                name: "FK_Buildings_Locations",
                table: "Buildings",
                column: "LocationId",
                principalTable: "Locations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Buildings_Locations",
                table: "Buildings");

            migrationBuilder.DeleteData(
                table: "Locations",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.AddColumn<int>(
                name: "BuildingId",
                table: "Locations",
                type: "int",
                nullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "LocationId",
                table: "Buildings",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedDate", "LocationId" },
                values: new object[] { new DateTime(2026, 4, 16, 10, 56, 31, 744, DateTimeKind.Local).AddTicks(1319), null });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedDate", "LocationId" },
                values: new object[] { new DateTime(2026, 4, 16, 10, 56, 31, 744, DateTimeKind.Local).AddTicks(2099), null });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedDate", "LocationId" },
                values: new object[] { new DateTime(2026, 4, 16, 10, 56, 31, 744, DateTimeKind.Local).AddTicks(2102), null });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedDate", "LocationId" },
                values: new object[] { new DateTime(2026, 4, 16, 10, 56, 31, 744, DateTimeKind.Local).AddTicks(2103), null });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedDate", "LocationId" },
                values: new object[] { new DateTime(2026, 4, 16, 10, 56, 31, 744, DateTimeKind.Local).AddTicks(2104), null });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedDate", "LocationId" },
                values: new object[] { new DateTime(2026, 4, 16, 10, 56, 31, 744, DateTimeKind.Local).AddTicks(2105), null });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreatedDate", "LocationId" },
                values: new object[] { new DateTime(2026, 4, 16, 10, 56, 31, 744, DateTimeKind.Local).AddTicks(2106), null });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreatedDate", "LocationId" },
                values: new object[] { new DateTime(2026, 4, 16, 10, 56, 31, 744, DateTimeKind.Local).AddTicks(2107), null });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreatedDate", "LocationId" },
                values: new object[] { new DateTime(2026, 4, 16, 10, 56, 31, 744, DateTimeKind.Local).AddTicks(2108), null });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "CreatedDate", "LocationId" },
                values: new object[] { new DateTime(2026, 4, 16, 10, 56, 31, 744, DateTimeKind.Local).AddTicks(2109), null });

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
                column: "CreatedDate",
                value: new DateTime(2026, 4, 16, 6, 56, 31, 754, DateTimeKind.Utc).AddTicks(7995));

            migrationBuilder.UpdateData(
                table: "floors",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 16, 6, 56, 31, 754, DateTimeKind.Utc).AddTicks(8895));

            migrationBuilder.UpdateData(
                table: "floors",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 16, 6, 56, 31, 754, DateTimeKind.Utc).AddTicks(8898));

            migrationBuilder.UpdateData(
                table: "floors",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 16, 6, 56, 31, 754, DateTimeKind.Utc).AddTicks(8899));

            migrationBuilder.CreateIndex(
                name: "IX_Locations_BuildingId",
                table: "Locations",
                column: "BuildingId");

            migrationBuilder.AddForeignKey(
                name: "FK_Buildings_Locations",
                table: "Buildings",
                column: "LocationId",
                principalTable: "Locations",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Locations_Buildings_BuildingId",
                table: "Locations",
                column: "BuildingId",
                principalTable: "Buildings",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
