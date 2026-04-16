using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BlazorApp1.Migrations
{
    /// <inheritdoc />
    public partial class Phase3HierarchyHardeningFinal : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Assets_AssetCode",
                table: "Assets");


            migrationBuilder.AlterColumn<string>(
                name: "RoomCode",
                table: "Rooms",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false);

            migrationBuilder.AlterColumn<string>(
                name: "LocationCode",
                table: "Locations",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false);

            migrationBuilder.AlterColumn<string>(
                name: "FloorCode",
                table: "floors",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false);

            migrationBuilder.AlterColumn<string>(
                name: "BuildingCode",
                table: "Buildings",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false);

            migrationBuilder.AlterColumn<string>(
                name: "AssetCode",
                table: "Assets",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "BuildingCode", "CreatedDate" },
                values: new object[] { "MC01", new DateTime(2026, 4, 16, 10, 50, 32, 40, DateTimeKind.Local).AddTicks(8925) });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "BuildingCode", "CreatedDate" },
                values: new object[] { "RL02", new DateTime(2026, 4, 16, 10, 50, 32, 40, DateTimeKind.Local).AddTicks(9695) });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "BuildingCode", "CreatedDate" },
                values: new object[] { "AO03", new DateTime(2026, 4, 16, 10, 50, 32, 40, DateTimeKind.Local).AddTicks(9697) });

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
                columns: new[] { "CreatedDate", "FloorCode" },
                values: new object[] { new DateTime(2026, 4, 16, 6, 50, 32, 51, DateTimeKind.Utc).AddTicks(8016), "" });

            migrationBuilder.UpdateData(
                table: "floors",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedDate", "FloorCode" },
                values: new object[] { new DateTime(2026, 4, 16, 6, 50, 32, 51, DateTimeKind.Utc).AddTicks(8535), "" });

            migrationBuilder.UpdateData(
                table: "floors",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedDate", "FloorCode" },
                values: new object[] { new DateTime(2026, 4, 16, 6, 50, 32, 51, DateTimeKind.Utc).AddTicks(8537), "" });

            migrationBuilder.UpdateData(
                table: "floors",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedDate", "FloorCode" },
                values: new object[] { new DateTime(2026, 4, 16, 6, 50, 32, 51, DateTimeKind.Utc).AddTicks(8538), "" });

            migrationBuilder.CreateIndex(
                name: "UX_Rooms_RoomCode",
                table: "Rooms",
                column: "RoomCode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UX_Locations_LocationCode",
                table: "Locations",
                column: "LocationCode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UX_Floors_FloorCode",
                table: "floors",
                column: "FloorCode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UX_Buildings_BuildingCode",
                table: "Buildings",
                column: "BuildingCode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UX_Assets_AssetCode",
                table: "Assets",
                column: "AssetCode",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "UX_Rooms_RoomCode",
                table: "Rooms");

            migrationBuilder.DropIndex(
                name: "UX_Locations_LocationCode",
                table: "Locations");

            migrationBuilder.DropIndex(
                name: "UX_Floors_FloorCode",
                table: "floors");

            migrationBuilder.DropIndex(
                name: "UX_Buildings_BuildingCode",
                table: "Buildings");

            migrationBuilder.DropIndex(
                name: "UX_Assets_AssetCode",
                table: "Assets");

            migrationBuilder.DropColumn(
                name: "RoomCode",
                table: "Rooms");

            migrationBuilder.DropColumn(
                name: "LocationCode",
                table: "Locations");

            migrationBuilder.DropColumn(
                name: "FloorCode",
                table: "floors");

            migrationBuilder.DropColumn(
                name: "BuildingCode",
                table: "Buildings");

            migrationBuilder.AddColumn<string>(
                name: "Code",
                table: "Buildings",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "AssetCode",
                table: "Assets",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Code", "CreatedDate" },
                values: new object[] { "MC01", new DateTime(2026, 4, 14, 11, 39, 1, 746, DateTimeKind.Local).AddTicks(8409) });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Code", "CreatedDate" },
                values: new object[] { "RL02", new DateTime(2026, 4, 14, 11, 39, 1, 746, DateTimeKind.Local).AddTicks(8926) });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Code", "CreatedDate" },
                values: new object[] { "AO03", new DateTime(2026, 4, 14, 11, 39, 1, 746, DateTimeKind.Local).AddTicks(8928) });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Code", "CreatedDate" },
                values: new object[] { null, new DateTime(2026, 4, 14, 11, 39, 1, 746, DateTimeKind.Local).AddTicks(8929) });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Code", "CreatedDate" },
                values: new object[] { null, new DateTime(2026, 4, 14, 11, 39, 1, 746, DateTimeKind.Local).AddTicks(8930) });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Code", "CreatedDate" },
                values: new object[] { null, new DateTime(2026, 4, 14, 11, 39, 1, 746, DateTimeKind.Local).AddTicks(8931) });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "Code", "CreatedDate" },
                values: new object[] { null, new DateTime(2026, 4, 14, 11, 39, 1, 746, DateTimeKind.Local).AddTicks(8931) });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "Code", "CreatedDate" },
                values: new object[] { null, new DateTime(2026, 4, 14, 11, 39, 1, 746, DateTimeKind.Local).AddTicks(8932) });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "Code", "CreatedDate" },
                values: new object[] { null, new DateTime(2026, 4, 14, 11, 39, 1, 746, DateTimeKind.Local).AddTicks(8933) });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "Code", "CreatedDate" },
                values: new object[] { null, new DateTime(2026, 4, 14, 11, 39, 1, 746, DateTimeKind.Local).AddTicks(8934) });

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 14, 11, 39, 1, 745, DateTimeKind.Local).AddTicks(3356));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 14, 11, 39, 1, 746, DateTimeKind.Local).AddTicks(2297));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 14, 11, 39, 1, 746, DateTimeKind.Local).AddTicks(2308));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 14, 11, 39, 1, 746, DateTimeKind.Local).AddTicks(2309));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 14, 11, 39, 1, 748, DateTimeKind.Local).AddTicks(2116));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 14, 11, 39, 1, 748, DateTimeKind.Local).AddTicks(2430));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 14, 11, 39, 1, 748, DateTimeKind.Local).AddTicks(2435));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 14, 11, 39, 1, 748, DateTimeKind.Local).AddTicks(2437));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 14, 11, 39, 1, 748, DateTimeKind.Local).AddTicks(2439));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 6,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 14, 11, 39, 1, 748, DateTimeKind.Local).AddTicks(2442));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 7,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 14, 11, 39, 1, 748, DateTimeKind.Local).AddTicks(2444));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 8,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 14, 11, 39, 1, 748, DateTimeKind.Local).AddTicks(2458));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 9,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 14, 11, 39, 1, 748, DateTimeKind.Local).AddTicks(2461));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 10,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 14, 11, 39, 1, 748, DateTimeKind.Local).AddTicks(2467));

            migrationBuilder.UpdateData(
                table: "floors",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 14, 7, 39, 1, 755, DateTimeKind.Utc).AddTicks(2596));

            migrationBuilder.UpdateData(
                table: "floors",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 14, 7, 39, 1, 755, DateTimeKind.Utc).AddTicks(3028));

            migrationBuilder.UpdateData(
                table: "floors",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 14, 7, 39, 1, 755, DateTimeKind.Utc).AddTicks(3030));

            migrationBuilder.UpdateData(
                table: "floors",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 14, 7, 39, 1, 755, DateTimeKind.Utc).AddTicks(3030));

            migrationBuilder.CreateIndex(
                name: "IX_Assets_AssetCode",
                table: "Assets",
                column: "AssetCode");
        }
    }
}
