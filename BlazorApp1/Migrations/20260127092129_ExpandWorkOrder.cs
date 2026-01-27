using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace BlazorApp1.Migrations
{
    /// <inheritdoc />
    public partial class ExpandWorkOrder : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_WorkOrders_Buildings_BuildingId",
                table: "WorkOrders");

            migrationBuilder.DropForeignKey(
                name: "FK_WorkOrders_Locations_LocationId",
                table: "WorkOrders");

            migrationBuilder.DeleteData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Contracts",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Contracts",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Contracts",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Contracts",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Contracts",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Contracts",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Contracts",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DropColumn(
                name: "TimeTaken",
                table: "WorkOrders");

            migrationBuilder.RenameColumn(
                name: "LocationId",
                table: "WorkOrders",
                newName: "ToLocationId");

            migrationBuilder.RenameColumn(
                name: "InvoiceStatus",
                table: "WorkOrders",
                newName: "Supplier");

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

            migrationBuilder.AddColumn<string>(
                name: "Appointment",
                table: "WorkOrders",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "AttendDate",
                table: "WorkOrders",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ClaimStatus",
                table: "WorkOrders",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ContStatus",
                table: "WorkOrders",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "ContainDate",
                table: "WorkOrders",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EstTime",
                table: "WorkOrders",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "FinishedDate",
                table: "WorkOrders",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "FromBuildingId",
                table: "WorkOrders",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "FromLocationId",
                table: "WorkOrders",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LockStatus",
                table: "WorkOrders",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "NoStaff",
                table: "WorkOrders",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "RespondDate",
                table: "WorkOrders",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SchedStatus",
                table: "WorkOrders",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "ScheduledDate",
                table: "WorkOrders",
                type: "datetime2",
                nullable: true);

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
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
                name: "Appointment",
                table: "WorkOrders");

            migrationBuilder.DropColumn(
                name: "AttendDate",
                table: "WorkOrders");

            migrationBuilder.DropColumn(
                name: "ClaimStatus",
                table: "WorkOrders");

            migrationBuilder.DropColumn(
                name: "ContStatus",
                table: "WorkOrders");

            migrationBuilder.DropColumn(
                name: "ContainDate",
                table: "WorkOrders");

            migrationBuilder.DropColumn(
                name: "EstTime",
                table: "WorkOrders");

            migrationBuilder.DropColumn(
                name: "FinishedDate",
                table: "WorkOrders");

            migrationBuilder.DropColumn(
                name: "FromBuildingId",
                table: "WorkOrders");

            migrationBuilder.DropColumn(
                name: "FromLocationId",
                table: "WorkOrders");

            migrationBuilder.DropColumn(
                name: "LockStatus",
                table: "WorkOrders");

            migrationBuilder.DropColumn(
                name: "NoStaff",
                table: "WorkOrders");

            migrationBuilder.DropColumn(
                name: "RespondDate",
                table: "WorkOrders");

            migrationBuilder.DropColumn(
                name: "SchedStatus",
                table: "WorkOrders");

            migrationBuilder.DropColumn(
                name: "ScheduledDate",
                table: "WorkOrders");

            migrationBuilder.RenameColumn(
                name: "ToLocationId",
                table: "WorkOrders",
                newName: "LocationId");

            migrationBuilder.RenameColumn(
                name: "ToBuildingId",
                table: "WorkOrders",
                newName: "BuildingId");

            migrationBuilder.RenameColumn(
                name: "Supplier",
                table: "WorkOrders",
                newName: "InvoiceStatus");

            migrationBuilder.RenameIndex(
                name: "IX_WorkOrders_ToLocationId",
                table: "WorkOrders",
                newName: "IX_WorkOrders_LocationId");

            migrationBuilder.RenameIndex(
                name: "IX_WorkOrders_ToBuildingId",
                table: "WorkOrders",
                newName: "IX_WorkOrders_BuildingId");

            migrationBuilder.AddColumn<TimeSpan>(
                name: "TimeTaken",
                table: "WorkOrders",
                type: "time",
                nullable: true);

            migrationBuilder.InsertData(
                table: "Buildings",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 11, "Building 11" },
                    { 12, "Building 12" },
                    { 13, "Building 13" },
                    { 14, "Building 14" },
                    { 15, "Building 15" },
                    { 16, "Building 16" },
                    { 17, "Building 17" }
                });

            migrationBuilder.InsertData(
                table: "Contracts",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 11, "Contract 11" },
                    { 12, "Contract 12" },
                    { 13, "Contract 13" },
                    { 14, "Contract 14" },
                    { 15, "Contract 15" },
                    { 16, "Contract 16" },
                    { 17, "Contract 17" }
                });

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
    }
}
