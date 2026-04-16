using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BlazorApp1.Migrations
{
    /// <inheritdoc />
    public partial class AddIsActiveToPpmPlan : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            /*
            migrationBuilder.DropForeignKey(
                name: "FK_location_general_Buildings_BuildingId",
                table: "location_general");

            migrationBuilder.DropIndex(
                name: "IX_location_general_BuildingId",
                table: "location_general");

            migrationBuilder.DropColumn(
                name: "BuildingId",
                table: "location_general");
            */

            migrationBuilder.AlterColumn<string>(
                name: "RoomCode",
                table: "Rooms",
                type: "nvarchar(400)",
                maxLength: 400,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "PpmPlans",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AlterColumn<string>(
                name: "FloorCode",
                table: "floors",
                type: "nvarchar(300)",
                maxLength: 300,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "BuildingCode",
                table: "Buildings",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "AssetCode",
                table: "Assets",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "BuildingCode", "CreatedDate" },
                values: new object[] { "SITE01-MC01", new DateTime(2026, 4, 16, 16, 46, 7, 208, DateTimeKind.Local).AddTicks(2692) });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "BuildingCode", "CreatedDate" },
                values: new object[] { "SITE01-RL02", new DateTime(2026, 4, 16, 16, 46, 7, 208, DateTimeKind.Local).AddTicks(3495) });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "BuildingCode", "CreatedDate" },
                values: new object[] { "SITE01-AO03", new DateTime(2026, 4, 16, 16, 46, 7, 208, DateTimeKind.Local).AddTicks(3498) });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "BuildingCode", "CreatedDate" },
                values: new object[] { "SITE01-B04", new DateTime(2026, 4, 16, 16, 46, 7, 208, DateTimeKind.Local).AddTicks(3499) });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "BuildingCode", "CreatedDate" },
                values: new object[] { "SITE01-B05", new DateTime(2026, 4, 16, 16, 46, 7, 208, DateTimeKind.Local).AddTicks(3500) });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "BuildingCode", "CreatedDate" },
                values: new object[] { "SITE01-B06", new DateTime(2026, 4, 16, 16, 46, 7, 208, DateTimeKind.Local).AddTicks(3503) });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "BuildingCode", "CreatedDate" },
                values: new object[] { "SITE01-B07", new DateTime(2026, 4, 16, 16, 46, 7, 208, DateTimeKind.Local).AddTicks(3504) });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "BuildingCode", "CreatedDate" },
                values: new object[] { "SITE01-B08", new DateTime(2026, 4, 16, 16, 46, 7, 208, DateTimeKind.Local).AddTicks(3505) });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "BuildingCode", "CreatedDate" },
                values: new object[] { "SITE01-B09", new DateTime(2026, 4, 16, 16, 46, 7, 208, DateTimeKind.Local).AddTicks(3506) });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "BuildingCode", "CreatedDate" },
                values: new object[] { "SITE01-B10", new DateTime(2026, 4, 16, 16, 46, 7, 208, DateTimeKind.Local).AddTicks(3507) });

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 16, 16, 46, 7, 206, DateTimeKind.Local).AddTicks(5363));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 16, 16, 46, 7, 207, DateTimeKind.Local).AddTicks(4858));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 16, 16, 46, 7, 207, DateTimeKind.Local).AddTicks(4868));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 16, 16, 46, 7, 207, DateTimeKind.Local).AddTicks(4869));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 16, 16, 46, 7, 209, DateTimeKind.Local).AddTicks(8402));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 16, 16, 46, 7, 209, DateTimeKind.Local).AddTicks(8721));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 16, 16, 46, 7, 209, DateTimeKind.Local).AddTicks(8725));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 16, 16, 46, 7, 209, DateTimeKind.Local).AddTicks(8727));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 16, 16, 46, 7, 209, DateTimeKind.Local).AddTicks(8730));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 6,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 16, 16, 46, 7, 209, DateTimeKind.Local).AddTicks(8732));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 7,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 16, 16, 46, 7, 209, DateTimeKind.Local).AddTicks(8735));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 8,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 16, 16, 46, 7, 209, DateTimeKind.Local).AddTicks(8737));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 9,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 16, 16, 46, 7, 209, DateTimeKind.Local).AddTicks(8739));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 10,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 16, 16, 46, 7, 209, DateTimeKind.Local).AddTicks(8745));

            migrationBuilder.UpdateData(
                table: "floors",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedDate", "FloorCode" },
                values: new object[] { new DateTime(2026, 4, 16, 12, 46, 7, 217, DateTimeKind.Utc).AddTicks(1199), "SITE01-MC01-F00" });

            migrationBuilder.UpdateData(
                table: "floors",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedDate", "FloorCode" },
                values: new object[] { new DateTime(2026, 4, 16, 12, 46, 7, 217, DateTimeKind.Utc).AddTicks(2042), "SITE01-MC01-F01" });

            migrationBuilder.UpdateData(
                table: "floors",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedDate", "FloorCode" },
                values: new object[] { new DateTime(2026, 4, 16, 12, 46, 7, 217, DateTimeKind.Utc).AddTicks(2045), "SITE01-MC01-F02" });

            migrationBuilder.UpdateData(
                table: "floors",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedDate", "FloorCode" },
                values: new object[] { new DateTime(2026, 4, 16, 12, 46, 7, 217, DateTimeKind.Utc).AddTicks(2046), "SITE01-MC01-F03" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "PpmPlans");

            migrationBuilder.AlterColumn<string>(
                name: "RoomCode",
                table: "Rooms",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(400)",
                oldMaxLength: 400);

            /*
            migrationBuilder.AddColumn<int>(
                name: "BuildingId",
                table: "location_general",
                type: "int",
                nullable: true);
            */

            migrationBuilder.AlterColumn<string>(
                name: "FloorCode",
                table: "floors",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(300)",
                oldMaxLength: 300);

            migrationBuilder.AlterColumn<string>(
                name: "BuildingCode",
                table: "Buildings",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200);

            migrationBuilder.AlterColumn<string>(
                name: "AssetCode",
                table: "Assets",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500);

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "BuildingCode", "CreatedDate" },
                values: new object[] { "MC01", new DateTime(2026, 4, 16, 11, 11, 25, 431, DateTimeKind.Local).AddTicks(59) });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "BuildingCode", "CreatedDate" },
                values: new object[] { "RL02", new DateTime(2026, 4, 16, 11, 11, 25, 431, DateTimeKind.Local).AddTicks(1042) });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "BuildingCode", "CreatedDate" },
                values: new object[] { "AO03", new DateTime(2026, 4, 16, 11, 11, 25, 431, DateTimeKind.Local).AddTicks(1045) });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "BuildingCode", "CreatedDate" },
                values: new object[] { "B04", new DateTime(2026, 4, 16, 11, 11, 25, 431, DateTimeKind.Local).AddTicks(1046) });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "BuildingCode", "CreatedDate" },
                values: new object[] { "B05", new DateTime(2026, 4, 16, 11, 11, 25, 431, DateTimeKind.Local).AddTicks(1048) });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "BuildingCode", "CreatedDate" },
                values: new object[] { "B06", new DateTime(2026, 4, 16, 11, 11, 25, 431, DateTimeKind.Local).AddTicks(1049) });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "BuildingCode", "CreatedDate" },
                values: new object[] { "B07", new DateTime(2026, 4, 16, 11, 11, 25, 431, DateTimeKind.Local).AddTicks(1050) });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "BuildingCode", "CreatedDate" },
                values: new object[] { "B08", new DateTime(2026, 4, 16, 11, 11, 25, 431, DateTimeKind.Local).AddTicks(1051) });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "BuildingCode", "CreatedDate" },
                values: new object[] { "B09", new DateTime(2026, 4, 16, 11, 11, 25, 431, DateTimeKind.Local).AddTicks(1053) });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "BuildingCode", "CreatedDate" },
                values: new object[] { "B10", new DateTime(2026, 4, 16, 11, 11, 25, 431, DateTimeKind.Local).AddTicks(1054) });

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
                columns: new[] { "CreatedDate", "FloorCode" },
                values: new object[] { new DateTime(2026, 4, 16, 7, 11, 25, 440, DateTimeKind.Utc).AddTicks(5066), "F00" });

            migrationBuilder.UpdateData(
                table: "floors",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedDate", "FloorCode" },
                values: new object[] { new DateTime(2026, 4, 16, 7, 11, 25, 440, DateTimeKind.Utc).AddTicks(5953), "F01" });

            migrationBuilder.UpdateData(
                table: "floors",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedDate", "FloorCode" },
                values: new object[] { new DateTime(2026, 4, 16, 7, 11, 25, 440, DateTimeKind.Utc).AddTicks(5956), "F02" });

            migrationBuilder.UpdateData(
                table: "floors",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedDate", "FloorCode" },
                values: new object[] { new DateTime(2026, 4, 16, 7, 11, 25, 440, DateTimeKind.Utc).AddTicks(5957), "F03" });

            migrationBuilder.CreateIndex(
                name: "IX_location_general_BuildingId",
                table: "location_general",
                column: "BuildingId");

            migrationBuilder.AddForeignKey(
                name: "FK_location_general_Buildings_BuildingId",
                table: "location_general",
                column: "BuildingId",
                principalTable: "Buildings",
                principalColumn: "Id");
        }
    }
}
