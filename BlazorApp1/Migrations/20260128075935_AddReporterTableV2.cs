using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace BlazorApp1.Migrations
{
    /// <inheritdoc />
    public partial class AddReporterTableV2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ReporterId",
                table: "WorkOrders",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Reporters",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FirstName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Telephone = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BuildingId = table.Column<int>(type: "int", nullable: true),
                    LocationId = table.Column<int>(type: "int", nullable: true),
                    StaffId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Reporters", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Reporters_Buildings_BuildingId",
                        column: x => x.BuildingId,
                        principalTable: "Buildings",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Reporters_Locations_LocationId",
                        column: x => x.LocationId,
                        principalTable: "Locations",
                        principalColumn: "Id");
                });

            migrationBuilder.InsertData(
                table: "Reporters",
                columns: new[] { "Id", "Address", "BuildingId", "Email", "FirstName", "LastName", "LocationId", "StaffId", "Telephone" },
                values: new object[,]
                {
                    { 1, "", 1, "mohammed@example.com", "Mohammed", "Ali", null, "S001", "1234567" },
                    { 2, "", 2, "ahmed@example.com", "Ahmed", "Khan", null, "S002", "7654321" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_WorkOrders_ReporterId",
                table: "WorkOrders",
                column: "ReporterId");

            migrationBuilder.CreateIndex(
                name: "IX_Reporters_BuildingId",
                table: "Reporters",
                column: "BuildingId");

            migrationBuilder.CreateIndex(
                name: "IX_Reporters_LocationId",
                table: "Reporters",
                column: "LocationId");

            migrationBuilder.AddForeignKey(
                name: "FK_WorkOrders_Reporters_ReporterId",
                table: "WorkOrders",
                column: "ReporterId",
                principalTable: "Reporters",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_WorkOrders_Reporters_ReporterId",
                table: "WorkOrders");

            migrationBuilder.DropTable(
                name: "Reporters");

            migrationBuilder.DropIndex(
                name: "IX_WorkOrders_ReporterId",
                table: "WorkOrders");

            migrationBuilder.DropColumn(
                name: "ReporterId",
                table: "WorkOrders");
        }
    }
}
