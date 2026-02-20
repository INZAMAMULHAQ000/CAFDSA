using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace BlazorApp1.Migrations
{
    /// <inheritdoc />
    public partial class ExtendUniversalLookupToBuildingOther : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ConditionId",
                table: "building_other",
                type: "int",
                nullable: true);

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

            migrationBuilder.InsertData(
                table: "universal_lookup_values",
                columns: new[] { "UniversalLookupId", "Category", "CreatedDate", "IsActive", "ModuleScope", "SortOrder", "Value" },
                values: new object[,]
                {
                    { 5, "Condition", new DateTime(2026, 2, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "Building", 1, "Excellent" },
                    { 6, "Condition", new DateTime(2026, 2, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "Building", 2, "Good" },
                    { 7, "Condition", new DateTime(2026, 2, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "Building", 3, "Fair" },
                    { 8, "Condition", new DateTime(2026, 2, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "Building", 4, "Poor" }
                });

            migrationBuilder.CreateIndex(
                name: "UX_universal_lookup_Category_Scope_Value",
                table: "universal_lookup_values",
                columns: new[] { "Category", "ModuleScope", "Value" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_building_other_ConditionId",
                table: "building_other",
                column: "ConditionId");

            migrationBuilder.AddForeignKey(
                name: "FK_building_other_universal_lookup_values_ConditionId",
                table: "building_other",
                column: "ConditionId",
                principalTable: "universal_lookup_values",
                principalColumn: "UniversalLookupId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_building_other_universal_lookup_values_ConditionId",
                table: "building_other");

            migrationBuilder.DropIndex(
                name: "UX_universal_lookup_Category_Scope_Value",
                table: "universal_lookup_values");

            migrationBuilder.DropIndex(
                name: "IX_building_other_ConditionId",
                table: "building_other");

            migrationBuilder.DeleteData(
                table: "universal_lookup_values",
                keyColumn: "UniversalLookupId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "universal_lookup_values",
                keyColumn: "UniversalLookupId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "universal_lookup_values",
                keyColumn: "UniversalLookupId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "universal_lookup_values",
                keyColumn: "UniversalLookupId",
                keyValue: 8);

            migrationBuilder.DropColumn(
                name: "ConditionId",
                table: "building_other");

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 20, 10, 52, 59, 807, DateTimeKind.Local).AddTicks(9545));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 20, 10, 52, 59, 807, DateTimeKind.Local).AddTicks(9968));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 20, 10, 52, 59, 807, DateTimeKind.Local).AddTicks(9969));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 20, 10, 52, 59, 807, DateTimeKind.Local).AddTicks(9971));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 20, 10, 52, 59, 807, DateTimeKind.Local).AddTicks(9972));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 20, 10, 52, 59, 807, DateTimeKind.Local).AddTicks(9972));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 20, 10, 52, 59, 807, DateTimeKind.Local).AddTicks(9973));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 8,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 20, 10, 52, 59, 807, DateTimeKind.Local).AddTicks(9974));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 9,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 20, 10, 52, 59, 807, DateTimeKind.Local).AddTicks(9974));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 10,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 20, 10, 52, 59, 807, DateTimeKind.Local).AddTicks(9975));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 20, 10, 52, 59, 806, DateTimeKind.Local).AddTicks(5587));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 20, 10, 52, 59, 807, DateTimeKind.Local).AddTicks(3742));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 20, 10, 52, 59, 807, DateTimeKind.Local).AddTicks(3754));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 20, 10, 52, 59, 807, DateTimeKind.Local).AddTicks(3755));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 20, 10, 52, 59, 807, DateTimeKind.Local).AddTicks(3767));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 20, 10, 52, 59, 807, DateTimeKind.Local).AddTicks(3768));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 20, 10, 52, 59, 807, DateTimeKind.Local).AddTicks(3768));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 8,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 20, 10, 52, 59, 807, DateTimeKind.Local).AddTicks(3769));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 9,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 20, 10, 52, 59, 807, DateTimeKind.Local).AddTicks(3770));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 10,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 20, 10, 52, 59, 807, DateTimeKind.Local).AddTicks(3771));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 11,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 20, 10, 52, 59, 807, DateTimeKind.Local).AddTicks(3772));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 12,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 20, 10, 52, 59, 807, DateTimeKind.Local).AddTicks(3773));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 13,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 20, 10, 52, 59, 807, DateTimeKind.Local).AddTicks(3774));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 14,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 20, 10, 52, 59, 807, DateTimeKind.Local).AddTicks(3775));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 15,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 20, 10, 52, 59, 807, DateTimeKind.Local).AddTicks(3775));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 16,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 20, 10, 52, 59, 807, DateTimeKind.Local).AddTicks(3789));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 17,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 20, 10, 52, 59, 807, DateTimeKind.Local).AddTicks(3790));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 18,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 20, 10, 52, 59, 807, DateTimeKind.Local).AddTicks(3791));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 19,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 20, 10, 52, 59, 807, DateTimeKind.Local).AddTicks(3792));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 20,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 20, 10, 52, 59, 807, DateTimeKind.Local).AddTicks(3793));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 21,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 20, 10, 52, 59, 807, DateTimeKind.Local).AddTicks(3794));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 22,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 20, 10, 52, 59, 807, DateTimeKind.Local).AddTicks(3795));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 23,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 20, 10, 52, 59, 807, DateTimeKind.Local).AddTicks(3796));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 24,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 20, 10, 52, 59, 807, DateTimeKind.Local).AddTicks(3797));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 20, 10, 52, 59, 809, DateTimeKind.Local).AddTicks(3134));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 20, 10, 52, 59, 809, DateTimeKind.Local).AddTicks(3323));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 20, 10, 52, 59, 809, DateTimeKind.Local).AddTicks(3328));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 20, 10, 52, 59, 809, DateTimeKind.Local).AddTicks(3330));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 20, 10, 52, 59, 809, DateTimeKind.Local).AddTicks(3332));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 6,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 20, 10, 52, 59, 809, DateTimeKind.Local).AddTicks(3335));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 7,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 20, 10, 52, 59, 809, DateTimeKind.Local).AddTicks(3337));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 8,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 20, 10, 52, 59, 809, DateTimeKind.Local).AddTicks(3348));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 9,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 20, 10, 52, 59, 809, DateTimeKind.Local).AddTicks(3351));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 10,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 20, 10, 52, 59, 809, DateTimeKind.Local).AddTicks(3359));
        }
    }
}
