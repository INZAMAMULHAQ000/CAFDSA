using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BlazorApp1.Migrations
{
    /// <inheritdoc />
    public partial class UpdateBuildingDetailsSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameIndex(
                name: "IX_building_other_BuildingId",
                table: "building_other",
                newName: "UX_building_other_BuildingId");

            migrationBuilder.RenameIndex(
                name: "IX_building_notes_BuildingId",
                table: "building_notes",
                newName: "UX_building_notes_BuildingId");

            migrationBuilder.RenameIndex(
                name: "IX_building_geographic_BuildingId",
                table: "building_geographic",
                newName: "UX_building_geographic_BuildingId");

            migrationBuilder.RenameIndex(
                name: "IX_building_general_BuildingId",
                table: "building_general",
                newName: "UX_building_general_BuildingId");

            migrationBuilder.RenameIndex(
                name: "IX_building_details_BuildingId",
                table: "building_details",
                newName: "UX_building_details_BuildingId");

            migrationBuilder.AddColumn<string>(
                name: "BuildingFunction",
                table: "building_details",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "BuildingShape",
                table: "building_details",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "BuildingType",
                table: "building_details",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ConstructionType",
                table: "building_details",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "CoreArea",
                table: "building_details",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FireAuthority",
                table: "building_details",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "GrossExternalArea",
                table: "building_details",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "GrossInternalArea",
                table: "building_details",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "HeatingType",
                table: "building_details",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LocalAuthority",
                table: "building_details",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "NetInternalArea",
                table: "building_details",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "NoOfContractStaff",
                table: "building_details",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "NoOfDisabledBays",
                table: "building_details",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "NoOfEntrances",
                table: "building_details",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "NoOfEscalators",
                table: "building_details",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "NoOfFullTimeStaff",
                table: "building_details",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "NoOfGoodsLifts",
                table: "building_details",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "NoOfPassengerLifts",
                table: "building_details",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "NoOfStaffBays",
                table: "building_details",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "NoOfVisitorBays",
                table: "building_details",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "OnSiteCoolingHeatingPlants",
                table: "building_details",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "PoliceAuthority",
                table: "building_details",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ServiceTopology",
                table: "building_details",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "TotalLettableArea",
                table: "building_details",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TotalParkingBays",
                table: "building_details",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "WaterAuthority",
                table: "building_details",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BuildingFunction",
                table: "building_details");

            migrationBuilder.DropColumn(
                name: "BuildingShape",
                table: "building_details");

            migrationBuilder.DropColumn(
                name: "BuildingType",
                table: "building_details");

            migrationBuilder.DropColumn(
                name: "ConstructionType",
                table: "building_details");

            migrationBuilder.DropColumn(
                name: "CoreArea",
                table: "building_details");

            migrationBuilder.DropColumn(
                name: "FireAuthority",
                table: "building_details");

            migrationBuilder.DropColumn(
                name: "GrossExternalArea",
                table: "building_details");

            migrationBuilder.DropColumn(
                name: "GrossInternalArea",
                table: "building_details");

            migrationBuilder.DropColumn(
                name: "HeatingType",
                table: "building_details");

            migrationBuilder.DropColumn(
                name: "LocalAuthority",
                table: "building_details");

            migrationBuilder.DropColumn(
                name: "NetInternalArea",
                table: "building_details");

            migrationBuilder.DropColumn(
                name: "NoOfContractStaff",
                table: "building_details");

            migrationBuilder.DropColumn(
                name: "NoOfDisabledBays",
                table: "building_details");

            migrationBuilder.DropColumn(
                name: "NoOfEntrances",
                table: "building_details");

            migrationBuilder.DropColumn(
                name: "NoOfEscalators",
                table: "building_details");

            migrationBuilder.DropColumn(
                name: "NoOfFullTimeStaff",
                table: "building_details");

            migrationBuilder.DropColumn(
                name: "NoOfGoodsLifts",
                table: "building_details");

            migrationBuilder.DropColumn(
                name: "NoOfPassengerLifts",
                table: "building_details");

            migrationBuilder.DropColumn(
                name: "NoOfStaffBays",
                table: "building_details");

            migrationBuilder.DropColumn(
                name: "NoOfVisitorBays",
                table: "building_details");

            migrationBuilder.DropColumn(
                name: "OnSiteCoolingHeatingPlants",
                table: "building_details");

            migrationBuilder.DropColumn(
                name: "PoliceAuthority",
                table: "building_details");

            migrationBuilder.DropColumn(
                name: "ServiceTopology",
                table: "building_details");

            migrationBuilder.DropColumn(
                name: "TotalLettableArea",
                table: "building_details");

            migrationBuilder.DropColumn(
                name: "TotalParkingBays",
                table: "building_details");

            migrationBuilder.DropColumn(
                name: "WaterAuthority",
                table: "building_details");

            migrationBuilder.RenameIndex(
                name: "UX_building_other_BuildingId",
                table: "building_other",
                newName: "IX_building_other_BuildingId");

            migrationBuilder.RenameIndex(
                name: "UX_building_notes_BuildingId",
                table: "building_notes",
                newName: "IX_building_notes_BuildingId");

            migrationBuilder.RenameIndex(
                name: "UX_building_geographic_BuildingId",
                table: "building_geographic",
                newName: "IX_building_geographic_BuildingId");

            migrationBuilder.RenameIndex(
                name: "UX_building_general_BuildingId",
                table: "building_general",
                newName: "IX_building_general_BuildingId");

            migrationBuilder.RenameIndex(
                name: "UX_building_details_BuildingId",
                table: "building_details",
                newName: "IX_building_details_BuildingId");

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 18, 14, 23, 45, 747, DateTimeKind.Local).AddTicks(9125));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 18, 14, 23, 45, 748, DateTimeKind.Local).AddTicks(853));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 18, 14, 23, 45, 748, DateTimeKind.Local).AddTicks(927));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 18, 14, 23, 45, 748, DateTimeKind.Local).AddTicks(930));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 18, 14, 23, 45, 748, DateTimeKind.Local).AddTicks(932));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 18, 14, 23, 45, 748, DateTimeKind.Local).AddTicks(934));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 18, 14, 23, 45, 748, DateTimeKind.Local).AddTicks(937));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 8,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 18, 14, 23, 45, 748, DateTimeKind.Local).AddTicks(939));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 9,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 18, 14, 23, 45, 748, DateTimeKind.Local).AddTicks(942));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 10,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 18, 14, 23, 45, 748, DateTimeKind.Local).AddTicks(944));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 18, 14, 23, 45, 743, DateTimeKind.Local).AddTicks(3078));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 18, 14, 23, 45, 745, DateTimeKind.Local).AddTicks(8439));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 18, 14, 23, 45, 745, DateTimeKind.Local).AddTicks(8485));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 18, 14, 23, 45, 745, DateTimeKind.Local).AddTicks(8488));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 18, 14, 23, 45, 745, DateTimeKind.Local).AddTicks(8490));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 18, 14, 23, 45, 745, DateTimeKind.Local).AddTicks(8493));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 18, 14, 23, 45, 745, DateTimeKind.Local).AddTicks(8572));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 8,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 18, 14, 23, 45, 745, DateTimeKind.Local).AddTicks(8575));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 9,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 18, 14, 23, 45, 745, DateTimeKind.Local).AddTicks(8578));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 10,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 18, 14, 23, 45, 745, DateTimeKind.Local).AddTicks(8581));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 11,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 18, 14, 23, 45, 745, DateTimeKind.Local).AddTicks(8583));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 12,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 18, 14, 23, 45, 745, DateTimeKind.Local).AddTicks(8586));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 13,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 18, 14, 23, 45, 745, DateTimeKind.Local).AddTicks(8589));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 14,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 18, 14, 23, 45, 745, DateTimeKind.Local).AddTicks(8591));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 15,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 18, 14, 23, 45, 745, DateTimeKind.Local).AddTicks(8593));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 16,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 18, 14, 23, 45, 745, DateTimeKind.Local).AddTicks(8596));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 17,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 18, 14, 23, 45, 745, DateTimeKind.Local).AddTicks(8599));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 18,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 18, 14, 23, 45, 745, DateTimeKind.Local).AddTicks(8601));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 19,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 18, 14, 23, 45, 745, DateTimeKind.Local).AddTicks(8603));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 20,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 18, 14, 23, 45, 745, DateTimeKind.Local).AddTicks(8605));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 21,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 18, 14, 23, 45, 745, DateTimeKind.Local).AddTicks(8608));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 22,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 18, 14, 23, 45, 745, DateTimeKind.Local).AddTicks(8610));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 23,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 18, 14, 23, 45, 745, DateTimeKind.Local).AddTicks(8613));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 24,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 18, 14, 23, 45, 745, DateTimeKind.Local).AddTicks(8615));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 18, 14, 23, 45, 752, DateTimeKind.Local).AddTicks(8202));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 18, 14, 23, 45, 752, DateTimeKind.Local).AddTicks(9391));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 18, 14, 23, 45, 752, DateTimeKind.Local).AddTicks(9407));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 18, 14, 23, 45, 752, DateTimeKind.Local).AddTicks(9415));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 18, 14, 23, 45, 752, DateTimeKind.Local).AddTicks(9421));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 6,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 18, 14, 23, 45, 752, DateTimeKind.Local).AddTicks(9429));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 7,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 18, 14, 23, 45, 752, DateTimeKind.Local).AddTicks(9435));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 8,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 18, 14, 23, 45, 752, DateTimeKind.Local).AddTicks(9442));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 9,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 18, 14, 23, 45, 752, DateTimeKind.Local).AddTicks(9449));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 10,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 18, 14, 23, 45, 752, DateTimeKind.Local).AddTicks(9467));
        }
    }
}
