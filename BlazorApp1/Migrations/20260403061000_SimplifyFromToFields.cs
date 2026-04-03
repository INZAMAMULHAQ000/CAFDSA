using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BlazorApp1.Migrations
{
    /// <inheritdoc />
    public partial class SimplifyFromToFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_WorkOrders_Buildings_FromBuildingId",
                table: "WorkOrders");

            migrationBuilder.DropForeignKey(
                name: "FK_WorkOrders_Buildings_ToBuildingId",
                table: "WorkOrders");

            migrationBuilder.DropForeignKey(
                name: "FK_WorkOrders_Locations_FromLocationId",
                table: "WorkOrders");

            migrationBuilder.DropForeignKey(
                name: "FK_WorkOrders_Locations_ToLocationId",
                table: "WorkOrders");

            migrationBuilder.DropIndex(
                name: "IX_WorkOrders_FromBuildingId",
                table: "WorkOrders");

            migrationBuilder.DropIndex(
                name: "IX_WorkOrders_FromLocationId",
                table: "WorkOrders");

            migrationBuilder.DropColumn(
                name: "FromBuildingId",
                table: "WorkOrders");

            migrationBuilder.DropColumn(
                name: "FromDepartment",
                table: "WorkOrders");

            migrationBuilder.DropColumn(
                name: "FromLocationId",
                table: "WorkOrders");

            migrationBuilder.RenameColumn(
                name: "ToLocationId",
                table: "WorkOrders",
                newName: "LocationId");

            migrationBuilder.RenameColumn(
                name: "ToDepartment",
                table: "WorkOrders",
                newName: "Department");

            migrationBuilder.RenameColumn(
                name: "ToBuildingId",
                table: "WorkOrders",
                newName: "BuildingId");

            migrationBuilder.RenameIndex(
                name: "IX_WorkOrders_ToLocationId",
                table: "WorkOrders",
                newName: "IX_WorkOrders_LocationId");

            migrationBuilder.RenameIndex(
                name: "IX_WorkOrders_ToBuildingId",
                table: "WorkOrders",
                newName: "IX_WorkOrders_BuildingId");

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 3, 10, 9, 58, 605, DateTimeKind.Local).AddTicks(6908));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 3, 10, 9, 58, 605, DateTimeKind.Local).AddTicks(7498));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 3, 10, 9, 58, 605, DateTimeKind.Local).AddTicks(7501));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 3, 10, 9, 58, 605, DateTimeKind.Local).AddTicks(7502));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 3, 10, 9, 58, 605, DateTimeKind.Local).AddTicks(7502));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 3, 10, 9, 58, 605, DateTimeKind.Local).AddTicks(7503));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 3, 10, 9, 58, 605, DateTimeKind.Local).AddTicks(7504));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 8,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 3, 10, 9, 58, 605, DateTimeKind.Local).AddTicks(7504));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 9,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 3, 10, 9, 58, 605, DateTimeKind.Local).AddTicks(7505));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 10,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 3, 10, 9, 58, 605, DateTimeKind.Local).AddTicks(7506));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 3, 10, 9, 58, 604, DateTimeKind.Local).AddTicks(317));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 3, 10, 9, 58, 604, DateTimeKind.Local).AddTicks(9673));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 3, 10, 9, 58, 604, DateTimeKind.Local).AddTicks(9683));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 3, 10, 9, 58, 604, DateTimeKind.Local).AddTicks(9685));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 3, 10, 9, 58, 604, DateTimeKind.Local).AddTicks(9686));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 3, 10, 9, 58, 604, DateTimeKind.Local).AddTicks(9687));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 3, 10, 9, 58, 604, DateTimeKind.Local).AddTicks(9688));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 8,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 3, 10, 9, 58, 604, DateTimeKind.Local).AddTicks(9689));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 9,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 3, 10, 9, 58, 604, DateTimeKind.Local).AddTicks(9690));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 10,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 3, 10, 9, 58, 604, DateTimeKind.Local).AddTicks(9690));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 11,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 3, 10, 9, 58, 604, DateTimeKind.Local).AddTicks(9691));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 12,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 3, 10, 9, 58, 604, DateTimeKind.Local).AddTicks(9692));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 13,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 3, 10, 9, 58, 604, DateTimeKind.Local).AddTicks(9694));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 14,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 3, 10, 9, 58, 604, DateTimeKind.Local).AddTicks(9695));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 15,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 3, 10, 9, 58, 604, DateTimeKind.Local).AddTicks(9697));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 16,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 3, 10, 9, 58, 604, DateTimeKind.Local).AddTicks(9698));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 17,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 3, 10, 9, 58, 604, DateTimeKind.Local).AddTicks(9700));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 18,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 3, 10, 9, 58, 604, DateTimeKind.Local).AddTicks(9701));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 19,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 3, 10, 9, 58, 604, DateTimeKind.Local).AddTicks(9703));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 20,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 3, 10, 9, 58, 604, DateTimeKind.Local).AddTicks(9719));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 21,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 3, 10, 9, 58, 604, DateTimeKind.Local).AddTicks(9720));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 22,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 3, 10, 9, 58, 604, DateTimeKind.Local).AddTicks(9721));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 23,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 3, 10, 9, 58, 604, DateTimeKind.Local).AddTicks(9722));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 24,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 3, 10, 9, 58, 604, DateTimeKind.Local).AddTicks(9723));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 3, 10, 9, 58, 607, DateTimeKind.Local).AddTicks(7462));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 3, 10, 9, 58, 607, DateTimeKind.Local).AddTicks(7796));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 3, 10, 9, 58, 607, DateTimeKind.Local).AddTicks(7801));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 3, 10, 9, 58, 607, DateTimeKind.Local).AddTicks(7803));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 3, 10, 9, 58, 607, DateTimeKind.Local).AddTicks(7830));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 6,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 3, 10, 9, 58, 607, DateTimeKind.Local).AddTicks(7833));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 7,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 3, 10, 9, 58, 607, DateTimeKind.Local).AddTicks(7835));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 8,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 3, 10, 9, 58, 607, DateTimeKind.Local).AddTicks(7837));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 9,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 3, 10, 9, 58, 607, DateTimeKind.Local).AddTicks(7839));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 10,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 3, 10, 9, 58, 607, DateTimeKind.Local).AddTicks(7847));

            migrationBuilder.AddForeignKey(
                name: "FK_WorkOrders_Buildings_BuildingId",
                table: "WorkOrders",
                column: "BuildingId",
                principalTable: "Buildings",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_WorkOrders_Locations_LocationId",
                table: "WorkOrders",
                column: "LocationId",
                principalTable: "Locations",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_WorkOrders_Buildings_BuildingId",
                table: "WorkOrders");

            migrationBuilder.DropForeignKey(
                name: "FK_WorkOrders_Locations_LocationId",
                table: "WorkOrders");

            migrationBuilder.RenameColumn(
                name: "LocationId",
                table: "WorkOrders",
                newName: "ToLocationId");

            migrationBuilder.RenameColumn(
                name: "Department",
                table: "WorkOrders",
                newName: "ToDepartment");

            migrationBuilder.RenameColumn(
                name: "BuildingId",
                table: "WorkOrders",
                newName: "ToBuildingId");

            migrationBuilder.RenameIndex(
                name: "IX_WorkOrders_LocationId",
                table: "WorkOrders",
                newName: "IX_WorkOrders_ToLocationId");

            migrationBuilder.RenameIndex(
                name: "IX_WorkOrders_BuildingId",
                table: "WorkOrders",
                newName: "IX_WorkOrders_ToBuildingId");

            migrationBuilder.AddColumn<int>(
                name: "FromBuildingId",
                table: "WorkOrders",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FromDepartment",
                table: "WorkOrders",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "FromLocationId",
                table: "WorkOrders",
                type: "int",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 2, 16, 28, 54, 655, DateTimeKind.Local).AddTicks(6305));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 2, 16, 28, 54, 655, DateTimeKind.Local).AddTicks(7014));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 2, 16, 28, 54, 655, DateTimeKind.Local).AddTicks(7016));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 2, 16, 28, 54, 655, DateTimeKind.Local).AddTicks(7017));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 2, 16, 28, 54, 655, DateTimeKind.Local).AddTicks(7018));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 2, 16, 28, 54, 655, DateTimeKind.Local).AddTicks(7019));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 2, 16, 28, 54, 655, DateTimeKind.Local).AddTicks(7020));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 8,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 2, 16, 28, 54, 655, DateTimeKind.Local).AddTicks(7033));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 9,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 2, 16, 28, 54, 655, DateTimeKind.Local).AddTicks(7034));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 10,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 2, 16, 28, 54, 655, DateTimeKind.Local).AddTicks(7035));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 2, 16, 28, 54, 653, DateTimeKind.Local).AddTicks(6566));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 2, 16, 28, 54, 654, DateTimeKind.Local).AddTicks(7598));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 2, 16, 28, 54, 654, DateTimeKind.Local).AddTicks(7612));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 2, 16, 28, 54, 654, DateTimeKind.Local).AddTicks(7614));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 2, 16, 28, 54, 654, DateTimeKind.Local).AddTicks(7614));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 2, 16, 28, 54, 654, DateTimeKind.Local).AddTicks(7616));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 2, 16, 28, 54, 654, DateTimeKind.Local).AddTicks(7617));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 8,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 2, 16, 28, 54, 654, DateTimeKind.Local).AddTicks(7618));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 9,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 2, 16, 28, 54, 654, DateTimeKind.Local).AddTicks(7619));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 10,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 2, 16, 28, 54, 654, DateTimeKind.Local).AddTicks(7620));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 11,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 2, 16, 28, 54, 654, DateTimeKind.Local).AddTicks(7632));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 12,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 2, 16, 28, 54, 654, DateTimeKind.Local).AddTicks(7633));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 13,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 2, 16, 28, 54, 654, DateTimeKind.Local).AddTicks(7634));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 14,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 2, 16, 28, 54, 654, DateTimeKind.Local).AddTicks(7635));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 15,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 2, 16, 28, 54, 654, DateTimeKind.Local).AddTicks(7636));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 16,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 2, 16, 28, 54, 654, DateTimeKind.Local).AddTicks(7637));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 17,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 2, 16, 28, 54, 654, DateTimeKind.Local).AddTicks(7638));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 18,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 2, 16, 28, 54, 654, DateTimeKind.Local).AddTicks(7639));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 19,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 2, 16, 28, 54, 654, DateTimeKind.Local).AddTicks(7640));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 20,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 2, 16, 28, 54, 654, DateTimeKind.Local).AddTicks(7640));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 21,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 2, 16, 28, 54, 654, DateTimeKind.Local).AddTicks(7641));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 22,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 2, 16, 28, 54, 654, DateTimeKind.Local).AddTicks(7642));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 23,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 2, 16, 28, 54, 654, DateTimeKind.Local).AddTicks(7643));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 24,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 2, 16, 28, 54, 654, DateTimeKind.Local).AddTicks(7644));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 2, 16, 28, 54, 657, DateTimeKind.Local).AddTicks(3278));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 2, 16, 28, 54, 657, DateTimeKind.Local).AddTicks(3604));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 2, 16, 28, 54, 657, DateTimeKind.Local).AddTicks(3609));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 2, 16, 28, 54, 657, DateTimeKind.Local).AddTicks(3612));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 2, 16, 28, 54, 657, DateTimeKind.Local).AddTicks(3615));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 6,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 2, 16, 28, 54, 657, DateTimeKind.Local).AddTicks(3617));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 7,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 2, 16, 28, 54, 657, DateTimeKind.Local).AddTicks(3619));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 8,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 2, 16, 28, 54, 657, DateTimeKind.Local).AddTicks(3623));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 9,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 2, 16, 28, 54, 657, DateTimeKind.Local).AddTicks(3625));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 10,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 2, 16, 28, 54, 657, DateTimeKind.Local).AddTicks(3631));

            migrationBuilder.CreateIndex(
                name: "IX_WorkOrders_FromBuildingId",
                table: "WorkOrders",
                column: "FromBuildingId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkOrders_FromLocationId",
                table: "WorkOrders",
                column: "FromLocationId");

            migrationBuilder.AddForeignKey(
                name: "FK_WorkOrders_Buildings_FromBuildingId",
                table: "WorkOrders",
                column: "FromBuildingId",
                principalTable: "Buildings",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_WorkOrders_Buildings_ToBuildingId",
                table: "WorkOrders",
                column: "ToBuildingId",
                principalTable: "Buildings",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_WorkOrders_Locations_FromLocationId",
                table: "WorkOrders",
                column: "FromLocationId",
                principalTable: "Locations",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_WorkOrders_Locations_ToLocationId",
                table: "WorkOrders",
                column: "ToLocationId",
                principalTable: "Locations",
                principalColumn: "Id");
        }
    }
}
