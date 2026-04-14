using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BlazorApp1.Migrations
{
    /// <inheritdoc />
    public partial class AddReportedByAndAffectedPersonFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AffectedPersonEmail",
                table: "WorkOrders",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "AffectedPersonName",
                table: "WorkOrders",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "AffectedPersonPhone",
                table: "WorkOrders",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ReportedByEmail",
                table: "WorkOrders",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ReportedByName",
                table: "WorkOrders",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ReportedByPhone",
                table: "WorkOrders",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 14, 11, 39, 1, 746, DateTimeKind.Local).AddTicks(8409));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 14, 11, 39, 1, 746, DateTimeKind.Local).AddTicks(8926));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 14, 11, 39, 1, 746, DateTimeKind.Local).AddTicks(8928));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 14, 11, 39, 1, 746, DateTimeKind.Local).AddTicks(8929));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 14, 11, 39, 1, 746, DateTimeKind.Local).AddTicks(8930));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 14, 11, 39, 1, 746, DateTimeKind.Local).AddTicks(8931));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 14, 11, 39, 1, 746, DateTimeKind.Local).AddTicks(8931));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 8,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 14, 11, 39, 1, 746, DateTimeKind.Local).AddTicks(8932));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 9,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 14, 11, 39, 1, 746, DateTimeKind.Local).AddTicks(8933));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 10,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 14, 11, 39, 1, 746, DateTimeKind.Local).AddTicks(8934));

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
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AffectedPersonEmail",
                table: "WorkOrders");

            migrationBuilder.DropColumn(
                name: "AffectedPersonName",
                table: "WorkOrders");

            migrationBuilder.DropColumn(
                name: "AffectedPersonPhone",
                table: "WorkOrders");

            migrationBuilder.DropColumn(
                name: "ReportedByEmail",
                table: "WorkOrders");

            migrationBuilder.DropColumn(
                name: "ReportedByName",
                table: "WorkOrders");

            migrationBuilder.DropColumn(
                name: "ReportedByPhone",
                table: "WorkOrders");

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
        }
    }
}
