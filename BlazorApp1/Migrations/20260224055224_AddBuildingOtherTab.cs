using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BlazorApp1.Migrations
{
    /// <inheritdoc />
    public partial class AddBuildingOtherTab : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "AssetClassificationCompulsory",
                table: "building_other",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<decimal>(
                name: "DefServiceChargePerUnit",
                table: "building_other",
                type: "decimal(18,4)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DefaultContractId",
                table: "building_other",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DisposalDate",
                table: "building_other",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DisposalDetails",
                table: "building_other",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FireCertificateNumber",
                table: "building_other",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "FireCertificateRenewalDate",
                table: "building_other",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "LeaseFinish",
                table: "building_other",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "LeaseStart",
                table: "building_other",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LeaseType",
                table: "building_other",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "Leasehold",
                table: "building_other",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Lifespan",
                table: "building_other",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PaymentTerms",
                table: "building_other",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UserDefined1",
                table: "building_other",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UserDefined2",
                table: "building_other",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UserDefined3",
                table: "building_other",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UserDefined4",
                table: "building_other",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UserDefined5",
                table: "building_other",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "YearBuilt",
                table: "building_other",
                type: "int",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 24, 9, 52, 23, 869, DateTimeKind.Local).AddTicks(8350));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 24, 9, 52, 23, 869, DateTimeKind.Local).AddTicks(8753));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 24, 9, 52, 23, 869, DateTimeKind.Local).AddTicks(8754));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 24, 9, 52, 23, 869, DateTimeKind.Local).AddTicks(8755));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 24, 9, 52, 23, 869, DateTimeKind.Local).AddTicks(8756));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 24, 9, 52, 23, 869, DateTimeKind.Local).AddTicks(8757));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 24, 9, 52, 23, 869, DateTimeKind.Local).AddTicks(8758));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 8,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 24, 9, 52, 23, 869, DateTimeKind.Local).AddTicks(8758));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 9,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 24, 9, 52, 23, 869, DateTimeKind.Local).AddTicks(8759));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 10,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 24, 9, 52, 23, 869, DateTimeKind.Local).AddTicks(8760));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 24, 9, 52, 23, 868, DateTimeKind.Local).AddTicks(4990));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 24, 9, 52, 23, 869, DateTimeKind.Local).AddTicks(2784));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 24, 9, 52, 23, 869, DateTimeKind.Local).AddTicks(2793));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 24, 9, 52, 23, 869, DateTimeKind.Local).AddTicks(2795));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 24, 9, 52, 23, 869, DateTimeKind.Local).AddTicks(2796));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 24, 9, 52, 23, 869, DateTimeKind.Local).AddTicks(2797));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 24, 9, 52, 23, 869, DateTimeKind.Local).AddTicks(2798));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 8,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 24, 9, 52, 23, 869, DateTimeKind.Local).AddTicks(2799));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 9,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 24, 9, 52, 23, 869, DateTimeKind.Local).AddTicks(2800));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 10,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 24, 9, 52, 23, 869, DateTimeKind.Local).AddTicks(2800));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 11,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 24, 9, 52, 23, 869, DateTimeKind.Local).AddTicks(2801));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 12,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 24, 9, 52, 23, 869, DateTimeKind.Local).AddTicks(2812));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 13,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 24, 9, 52, 23, 869, DateTimeKind.Local).AddTicks(2813));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 14,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 24, 9, 52, 23, 869, DateTimeKind.Local).AddTicks(2814));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 15,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 24, 9, 52, 23, 869, DateTimeKind.Local).AddTicks(2815));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 16,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 24, 9, 52, 23, 869, DateTimeKind.Local).AddTicks(2828));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 17,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 24, 9, 52, 23, 869, DateTimeKind.Local).AddTicks(2829));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 18,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 24, 9, 52, 23, 869, DateTimeKind.Local).AddTicks(2830));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 19,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 24, 9, 52, 23, 869, DateTimeKind.Local).AddTicks(2831));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 20,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 24, 9, 52, 23, 869, DateTimeKind.Local).AddTicks(2832));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 21,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 24, 9, 52, 23, 869, DateTimeKind.Local).AddTicks(2832));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 22,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 24, 9, 52, 23, 869, DateTimeKind.Local).AddTicks(2833));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 23,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 24, 9, 52, 23, 869, DateTimeKind.Local).AddTicks(2834));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 24,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 24, 9, 52, 23, 869, DateTimeKind.Local).AddTicks(2835));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 24, 9, 52, 23, 871, DateTimeKind.Local).AddTicks(325));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 24, 9, 52, 23, 871, DateTimeKind.Local).AddTicks(509));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 24, 9, 52, 23, 871, DateTimeKind.Local).AddTicks(524));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 24, 9, 52, 23, 871, DateTimeKind.Local).AddTicks(527));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 24, 9, 52, 23, 871, DateTimeKind.Local).AddTicks(529));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 6,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 24, 9, 52, 23, 871, DateTimeKind.Local).AddTicks(532));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 7,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 24, 9, 52, 23, 871, DateTimeKind.Local).AddTicks(534));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 8,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 24, 9, 52, 23, 871, DateTimeKind.Local).AddTicks(544));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 9,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 24, 9, 52, 23, 871, DateTimeKind.Local).AddTicks(546));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 10,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 24, 9, 52, 23, 871, DateTimeKind.Local).AddTicks(556));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AssetClassificationCompulsory",
                table: "building_other");

            migrationBuilder.DropColumn(
                name: "DefServiceChargePerUnit",
                table: "building_other");

            migrationBuilder.DropColumn(
                name: "DefaultContractId",
                table: "building_other");

            migrationBuilder.DropColumn(
                name: "DisposalDate",
                table: "building_other");

            migrationBuilder.DropColumn(
                name: "DisposalDetails",
                table: "building_other");

            migrationBuilder.DropColumn(
                name: "FireCertificateNumber",
                table: "building_other");

            migrationBuilder.DropColumn(
                name: "FireCertificateRenewalDate",
                table: "building_other");

            migrationBuilder.DropColumn(
                name: "LeaseFinish",
                table: "building_other");

            migrationBuilder.DropColumn(
                name: "LeaseStart",
                table: "building_other");

            migrationBuilder.DropColumn(
                name: "LeaseType",
                table: "building_other");

            migrationBuilder.DropColumn(
                name: "Leasehold",
                table: "building_other");

            migrationBuilder.DropColumn(
                name: "Lifespan",
                table: "building_other");

            migrationBuilder.DropColumn(
                name: "PaymentTerms",
                table: "building_other");

            migrationBuilder.DropColumn(
                name: "UserDefined1",
                table: "building_other");

            migrationBuilder.DropColumn(
                name: "UserDefined2",
                table: "building_other");

            migrationBuilder.DropColumn(
                name: "UserDefined3",
                table: "building_other");

            migrationBuilder.DropColumn(
                name: "UserDefined4",
                table: "building_other");

            migrationBuilder.DropColumn(
                name: "UserDefined5",
                table: "building_other");

            migrationBuilder.DropColumn(
                name: "YearBuilt",
                table: "building_other");

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 20, 11, 51, 20, 967, DateTimeKind.Local).AddTicks(8983));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 20, 11, 51, 20, 967, DateTimeKind.Local).AddTicks(9819));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 20, 11, 51, 20, 967, DateTimeKind.Local).AddTicks(9822));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 20, 11, 51, 20, 967, DateTimeKind.Local).AddTicks(9824));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 20, 11, 51, 20, 967, DateTimeKind.Local).AddTicks(9826));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 20, 11, 51, 20, 967, DateTimeKind.Local).AddTicks(9827));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 20, 11, 51, 20, 967, DateTimeKind.Local).AddTicks(9828));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 8,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 20, 11, 51, 20, 967, DateTimeKind.Local).AddTicks(9830));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 9,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 20, 11, 51, 20, 967, DateTimeKind.Local).AddTicks(9831));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 10,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 20, 11, 51, 20, 967, DateTimeKind.Local).AddTicks(9832));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 20, 11, 51, 20, 965, DateTimeKind.Local).AddTicks(2577));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 20, 11, 51, 20, 966, DateTimeKind.Local).AddTicks(7300));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 20, 11, 51, 20, 966, DateTimeKind.Local).AddTicks(7322));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 20, 11, 51, 20, 966, DateTimeKind.Local).AddTicks(7325));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 20, 11, 51, 20, 966, DateTimeKind.Local).AddTicks(7327));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 20, 11, 51, 20, 966, DateTimeKind.Local).AddTicks(7329));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 20, 11, 51, 20, 966, DateTimeKind.Local).AddTicks(7331));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 8,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 20, 11, 51, 20, 966, DateTimeKind.Local).AddTicks(7333));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 9,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 20, 11, 51, 20, 966, DateTimeKind.Local).AddTicks(7335));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 10,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 20, 11, 51, 20, 966, DateTimeKind.Local).AddTicks(7336));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 11,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 20, 11, 51, 20, 966, DateTimeKind.Local).AddTicks(7338));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 12,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 20, 11, 51, 20, 966, DateTimeKind.Local).AddTicks(7340));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 13,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 20, 11, 51, 20, 966, DateTimeKind.Local).AddTicks(7341));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 14,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 20, 11, 51, 20, 966, DateTimeKind.Local).AddTicks(7343));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 15,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 20, 11, 51, 20, 966, DateTimeKind.Local).AddTicks(7345));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 16,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 20, 11, 51, 20, 966, DateTimeKind.Local).AddTicks(7376));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 17,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 20, 11, 51, 20, 966, DateTimeKind.Local).AddTicks(7378));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 18,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 20, 11, 51, 20, 966, DateTimeKind.Local).AddTicks(7380));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 19,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 20, 11, 51, 20, 966, DateTimeKind.Local).AddTicks(7381));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 20,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 20, 11, 51, 20, 966, DateTimeKind.Local).AddTicks(7383));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 21,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 20, 11, 51, 20, 966, DateTimeKind.Local).AddTicks(7385));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 22,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 20, 11, 51, 20, 966, DateTimeKind.Local).AddTicks(7387));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 23,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 20, 11, 51, 20, 966, DateTimeKind.Local).AddTicks(7388));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 24,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 20, 11, 51, 20, 966, DateTimeKind.Local).AddTicks(7390));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 20, 11, 51, 20, 970, DateTimeKind.Local).AddTicks(4912));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 20, 11, 51, 20, 970, DateTimeKind.Local).AddTicks(5600));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 20, 11, 51, 20, 970, DateTimeKind.Local).AddTicks(5610));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 20, 11, 51, 20, 970, DateTimeKind.Local).AddTicks(5614));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 20, 11, 51, 20, 970, DateTimeKind.Local).AddTicks(5618));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 6,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 20, 11, 51, 20, 970, DateTimeKind.Local).AddTicks(5623));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 7,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 20, 11, 51, 20, 970, DateTimeKind.Local).AddTicks(5628));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 8,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 20, 11, 51, 20, 970, DateTimeKind.Local).AddTicks(5645));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 9,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 20, 11, 51, 20, 970, DateTimeKind.Local).AddTicks(5649));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 10,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 20, 11, 51, 20, 970, DateTimeKind.Local).AddTicks(5659));
        }
    }
}
