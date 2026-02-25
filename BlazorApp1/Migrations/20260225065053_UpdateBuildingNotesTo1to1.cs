using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BlazorApp1.Migrations
{
    /// <inheritdoc />
    public partial class UpdateBuildingNotesTo1to1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                DECLARE @ConstraintName nvarchar(200)
                SELECT @ConstraintName = Name 
                FROM sys.key_constraints 
                WHERE type = 'PK' AND parent_object_id = OBJECT_ID('dbo.building_notes')

                IF @ConstraintName IS NOT NULL
                BEGIN
                    EXEC('ALTER TABLE dbo.building_notes DROP CONSTRAINT ' + @ConstraintName)
                END
            ");

            migrationBuilder.DropColumn(
                name: "Id",
                table: "building_notes");

            migrationBuilder.AddColumn<string>(
                name: "Notes",
                table: "building_notes",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_building_notes",
                table: "building_notes",
                column: "BuildingId");

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 25, 10, 50, 51, 797, DateTimeKind.Local).AddTicks(7689));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 25, 10, 50, 51, 797, DateTimeKind.Local).AddTicks(8435));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 25, 10, 50, 51, 797, DateTimeKind.Local).AddTicks(8438));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 25, 10, 50, 51, 797, DateTimeKind.Local).AddTicks(8440));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 25, 10, 50, 51, 797, DateTimeKind.Local).AddTicks(8441));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 25, 10, 50, 51, 797, DateTimeKind.Local).AddTicks(8442));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 25, 10, 50, 51, 797, DateTimeKind.Local).AddTicks(8444));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 8,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 25, 10, 50, 51, 797, DateTimeKind.Local).AddTicks(8445));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 9,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 25, 10, 50, 51, 797, DateTimeKind.Local).AddTicks(8446));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 10,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 25, 10, 50, 51, 797, DateTimeKind.Local).AddTicks(8447));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 25, 10, 50, 51, 795, DateTimeKind.Local).AddTicks(543));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 25, 10, 50, 51, 796, DateTimeKind.Local).AddTicks(6889));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 25, 10, 50, 51, 796, DateTimeKind.Local).AddTicks(6922));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 25, 10, 50, 51, 796, DateTimeKind.Local).AddTicks(6925));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 25, 10, 50, 51, 796, DateTimeKind.Local).AddTicks(6928));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 25, 10, 50, 51, 796, DateTimeKind.Local).AddTicks(6930));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 25, 10, 50, 51, 796, DateTimeKind.Local).AddTicks(6932));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 8,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 25, 10, 50, 51, 796, DateTimeKind.Local).AddTicks(6934));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 9,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 25, 10, 50, 51, 796, DateTimeKind.Local).AddTicks(6936));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 10,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 25, 10, 50, 51, 796, DateTimeKind.Local).AddTicks(6938));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 11,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 25, 10, 50, 51, 796, DateTimeKind.Local).AddTicks(6941));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 12,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 25, 10, 50, 51, 796, DateTimeKind.Local).AddTicks(6943));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 13,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 25, 10, 50, 51, 796, DateTimeKind.Local).AddTicks(6945));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 14,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 25, 10, 50, 51, 796, DateTimeKind.Local).AddTicks(6947));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 15,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 25, 10, 50, 51, 796, DateTimeKind.Local).AddTicks(6993));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 16,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 25, 10, 50, 51, 796, DateTimeKind.Local).AddTicks(6995));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 17,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 25, 10, 50, 51, 796, DateTimeKind.Local).AddTicks(6997));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 18,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 25, 10, 50, 51, 796, DateTimeKind.Local).AddTicks(6999));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 19,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 25, 10, 50, 51, 796, DateTimeKind.Local).AddTicks(7002));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 20,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 25, 10, 50, 51, 796, DateTimeKind.Local).AddTicks(7004));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 21,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 25, 10, 50, 51, 796, DateTimeKind.Local).AddTicks(7006));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 22,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 25, 10, 50, 51, 796, DateTimeKind.Local).AddTicks(7008));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 23,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 25, 10, 50, 51, 796, DateTimeKind.Local).AddTicks(7010));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 24,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 25, 10, 50, 51, 796, DateTimeKind.Local).AddTicks(7012));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 25, 10, 50, 51, 800, DateTimeKind.Local).AddTicks(2251));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 25, 10, 50, 51, 800, DateTimeKind.Local).AddTicks(2662));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 25, 10, 50, 51, 800, DateTimeKind.Local).AddTicks(2668));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 25, 10, 50, 51, 800, DateTimeKind.Local).AddTicks(2672));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 25, 10, 50, 51, 800, DateTimeKind.Local).AddTicks(2675));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 6,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 25, 10, 50, 51, 800, DateTimeKind.Local).AddTicks(2680));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 7,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 25, 10, 50, 51, 800, DateTimeKind.Local).AddTicks(2684));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 8,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 25, 10, 50, 51, 800, DateTimeKind.Local).AddTicks(2699));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 9,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 25, 10, 50, 51, 800, DateTimeKind.Local).AddTicks(2704));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 10,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 25, 10, 50, 51, 800, DateTimeKind.Local).AddTicks(2712));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_building_notes",
                table: "building_notes");

            migrationBuilder.DropColumn(
                name: "Notes",
                table: "building_notes");

            migrationBuilder.AddColumn<int>(
                name: "Id",
                table: "building_notes",
                type: "int",
                nullable: false,
                defaultValue: 0)
                .Annotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AddPrimaryKey(
                name: "PK_building_notes",
                table: "building_notes",
                column: "Id");

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 25, 10, 33, 58, 951, DateTimeKind.Local).AddTicks(75));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 25, 10, 33, 58, 951, DateTimeKind.Local).AddTicks(1277));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 25, 10, 33, 58, 951, DateTimeKind.Local).AddTicks(1283));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 25, 10, 33, 58, 951, DateTimeKind.Local).AddTicks(1285));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 25, 10, 33, 58, 951, DateTimeKind.Local).AddTicks(1286));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 25, 10, 33, 58, 951, DateTimeKind.Local).AddTicks(1288));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 25, 10, 33, 58, 951, DateTimeKind.Local).AddTicks(1289));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 8,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 25, 10, 33, 58, 951, DateTimeKind.Local).AddTicks(1291));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 9,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 25, 10, 33, 58, 951, DateTimeKind.Local).AddTicks(1292));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 10,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 25, 10, 33, 58, 951, DateTimeKind.Local).AddTicks(1294));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 25, 10, 33, 58, 948, DateTimeKind.Local).AddTicks(1393));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 25, 10, 33, 58, 949, DateTimeKind.Local).AddTicks(3710));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 25, 10, 33, 58, 949, DateTimeKind.Local).AddTicks(3724));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 25, 10, 33, 58, 949, DateTimeKind.Local).AddTicks(3726));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 25, 10, 33, 58, 949, DateTimeKind.Local).AddTicks(3728));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 25, 10, 33, 58, 949, DateTimeKind.Local).AddTicks(3729));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 25, 10, 33, 58, 949, DateTimeKind.Local).AddTicks(3731));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 8,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 25, 10, 33, 58, 949, DateTimeKind.Local).AddTicks(3732));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 9,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 25, 10, 33, 58, 949, DateTimeKind.Local).AddTicks(3733));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 10,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 25, 10, 33, 58, 949, DateTimeKind.Local).AddTicks(3735));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 11,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 25, 10, 33, 58, 949, DateTimeKind.Local).AddTicks(3736));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 12,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 25, 10, 33, 58, 949, DateTimeKind.Local).AddTicks(3737));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 13,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 25, 10, 33, 58, 949, DateTimeKind.Local).AddTicks(3739));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 14,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 25, 10, 33, 58, 949, DateTimeKind.Local).AddTicks(3740));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 15,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 25, 10, 33, 58, 949, DateTimeKind.Local).AddTicks(3741));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 16,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 25, 10, 33, 58, 949, DateTimeKind.Local).AddTicks(3771));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 17,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 25, 10, 33, 58, 949, DateTimeKind.Local).AddTicks(3772));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 18,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 25, 10, 33, 58, 949, DateTimeKind.Local).AddTicks(3774));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 19,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 25, 10, 33, 58, 949, DateTimeKind.Local).AddTicks(3775));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 20,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 25, 10, 33, 58, 949, DateTimeKind.Local).AddTicks(3777));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 21,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 25, 10, 33, 58, 949, DateTimeKind.Local).AddTicks(3779));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 22,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 25, 10, 33, 58, 949, DateTimeKind.Local).AddTicks(3780));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 23,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 25, 10, 33, 58, 949, DateTimeKind.Local).AddTicks(3782));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 24,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 25, 10, 33, 58, 949, DateTimeKind.Local).AddTicks(3783));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 25, 10, 33, 58, 953, DateTimeKind.Local).AddTicks(6462));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 25, 10, 33, 58, 953, DateTimeKind.Local).AddTicks(6837));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 25, 10, 33, 58, 953, DateTimeKind.Local).AddTicks(6844));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 25, 10, 33, 58, 953, DateTimeKind.Local).AddTicks(6849));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 25, 10, 33, 58, 953, DateTimeKind.Local).AddTicks(6855));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 6,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 25, 10, 33, 58, 953, DateTimeKind.Local).AddTicks(6859));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 7,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 25, 10, 33, 58, 953, DateTimeKind.Local).AddTicks(6862));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 8,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 25, 10, 33, 58, 953, DateTimeKind.Local).AddTicks(6877));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 9,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 25, 10, 33, 58, 953, DateTimeKind.Local).AddTicks(6881));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 10,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 25, 10, 33, 58, 953, DateTimeKind.Local).AddTicks(6909));
        }
    }
}
