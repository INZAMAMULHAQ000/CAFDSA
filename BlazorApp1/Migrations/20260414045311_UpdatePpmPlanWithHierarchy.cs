using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BlazorApp1.Migrations
{
    /// <inheritdoc />
    public partial class UpdatePpmPlanWithHierarchy : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DELETE FROM PpmPlans");

            migrationBuilder.DropForeignKey(
                name: "FK_PpmPlans_Assets_AssetId",
                table: "PpmPlans");

            migrationBuilder.AlterColumn<int>(
                name: "AssetId",
                table: "PpmPlans",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "BuildingId",
                table: "PpmPlans",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "FloorId",
                table: "PpmPlans",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "RoomId",
                table: "PpmPlans",
                type: "int",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 14, 8, 53, 10, 120, DateTimeKind.Local).AddTicks(4943));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 14, 8, 53, 10, 120, DateTimeKind.Local).AddTicks(5525));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 14, 8, 53, 10, 120, DateTimeKind.Local).AddTicks(5527));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 14, 8, 53, 10, 120, DateTimeKind.Local).AddTicks(5529));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 14, 8, 53, 10, 120, DateTimeKind.Local).AddTicks(5530));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 14, 8, 53, 10, 120, DateTimeKind.Local).AddTicks(5530));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 14, 8, 53, 10, 120, DateTimeKind.Local).AddTicks(5531));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 8,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 14, 8, 53, 10, 120, DateTimeKind.Local).AddTicks(5532));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 9,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 14, 8, 53, 10, 120, DateTimeKind.Local).AddTicks(5533));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 10,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 14, 8, 53, 10, 120, DateTimeKind.Local).AddTicks(5534));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 14, 8, 53, 10, 119, DateTimeKind.Local).AddTicks(245));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 14, 8, 53, 10, 119, DateTimeKind.Local).AddTicks(8447));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 14, 8, 53, 10, 119, DateTimeKind.Local).AddTicks(8457));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 14, 8, 53, 10, 119, DateTimeKind.Local).AddTicks(8459));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 14, 8, 53, 10, 121, DateTimeKind.Local).AddTicks(8666));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 14, 8, 53, 10, 121, DateTimeKind.Local).AddTicks(8885));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 14, 8, 53, 10, 121, DateTimeKind.Local).AddTicks(8890));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 14, 8, 53, 10, 121, DateTimeKind.Local).AddTicks(8903));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 14, 8, 53, 10, 121, DateTimeKind.Local).AddTicks(8906));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 6,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 14, 8, 53, 10, 121, DateTimeKind.Local).AddTicks(8908));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 7,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 14, 8, 53, 10, 121, DateTimeKind.Local).AddTicks(8910));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 8,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 14, 8, 53, 10, 121, DateTimeKind.Local).AddTicks(8923));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 9,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 14, 8, 53, 10, 121, DateTimeKind.Local).AddTicks(8926));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 10,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 14, 8, 53, 10, 121, DateTimeKind.Local).AddTicks(8932));

            migrationBuilder.UpdateData(
                table: "floors",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 14, 4, 53, 10, 128, DateTimeKind.Utc).AddTicks(252));

            migrationBuilder.UpdateData(
                table: "floors",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 14, 4, 53, 10, 128, DateTimeKind.Utc).AddTicks(639));

            migrationBuilder.UpdateData(
                table: "floors",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 14, 4, 53, 10, 128, DateTimeKind.Utc).AddTicks(640));

            migrationBuilder.UpdateData(
                table: "floors",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 14, 4, 53, 10, 128, DateTimeKind.Utc).AddTicks(641));

            migrationBuilder.CreateIndex(
                name: "IX_PpmPlans_BuildingId",
                table: "PpmPlans",
                column: "BuildingId");

            migrationBuilder.CreateIndex(
                name: "IX_PpmPlans_FloorId",
                table: "PpmPlans",
                column: "FloorId");

            migrationBuilder.CreateIndex(
                name: "IX_PpmPlans_RoomId",
                table: "PpmPlans",
                column: "RoomId");

            migrationBuilder.AddForeignKey(
                name: "FK_PpmPlans_Assets_AssetId",
                table: "PpmPlans",
                column: "AssetId",
                principalTable: "Assets",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_PpmPlans_Buildings_BuildingId",
                table: "PpmPlans",
                column: "BuildingId",
                principalTable: "Buildings",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_PpmPlans_Rooms_RoomId",
                table: "PpmPlans",
                column: "RoomId",
                principalTable: "Rooms",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_PpmPlans_floors_FloorId",
                table: "PpmPlans",
                column: "FloorId",
                principalTable: "floors",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PpmPlans_Assets_AssetId",
                table: "PpmPlans");

            migrationBuilder.DropForeignKey(
                name: "FK_PpmPlans_Buildings_BuildingId",
                table: "PpmPlans");

            migrationBuilder.DropForeignKey(
                name: "FK_PpmPlans_Rooms_RoomId",
                table: "PpmPlans");

            migrationBuilder.DropForeignKey(
                name: "FK_PpmPlans_floors_FloorId",
                table: "PpmPlans");

            migrationBuilder.DropIndex(
                name: "IX_PpmPlans_BuildingId",
                table: "PpmPlans");

            migrationBuilder.DropIndex(
                name: "IX_PpmPlans_FloorId",
                table: "PpmPlans");

            migrationBuilder.DropIndex(
                name: "IX_PpmPlans_RoomId",
                table: "PpmPlans");

            migrationBuilder.DropColumn(
                name: "BuildingId",
                table: "PpmPlans");

            migrationBuilder.DropColumn(
                name: "FloorId",
                table: "PpmPlans");

            migrationBuilder.DropColumn(
                name: "RoomId",
                table: "PpmPlans");

            migrationBuilder.AlterColumn<int>(
                name: "AssetId",
                table: "PpmPlans",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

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

            migrationBuilder.AddForeignKey(
                name: "FK_PpmPlans_Assets_AssetId",
                table: "PpmPlans",
                column: "AssetId",
                principalTable: "Assets",
                principalColumn: "Id");
        }
    }
}
