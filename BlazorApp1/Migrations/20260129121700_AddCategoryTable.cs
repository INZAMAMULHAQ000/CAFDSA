using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace BlazorApp1.Migrations
{
    /// <inheritdoc />
    public partial class AddCategoryTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "Code", "Description" },
                values: new object[,]
                {
                    { 1, "Portering", "5.4.5 Steam and Condensate Distribution" },
                    { 2, "Access Control", "Auto Doors" },
                    { 3, "Accidents & Incidents", "Incident - MAJOR" },
                    { 4, "Accidents & Incidents", "Incident - Minor" },
                    { 5, "Accidents & Incidents", "Injury/Accident" },
                    { 6, "Actuators", "Actuators" },
                    { 7, "Actuators", "Actuators" },
                    { 8, "Air Conditioning", "Air Conditioning" },
                    { 9, "Air Handling Units", "Air Handling Units" },
                    { 10, "Audit & Inspection", "Bio Hazards Storage" },
                    { 11, "Audit & Inspection", "Building Inspection" },
                    { 12, "Audit & Inspection", "Chemical Storage" },
                    { 13, "Audit & Inspection", "Drugs & Medication Storage" },
                    { 14, "Audit & Inspection", "Location Inspection" },
                    { 15, "Audit & Inspection", "QA/QC" },
                    { 16, "Audit & Inspection", "Site Inspection" },
                    { 17, "Audit & Inspection", "Storage" },
                    { 18, "Audit & Inspection", "Waste Management" },
                    { 19, "Belts", "Belts" },
                    { 20, "Boiler - Oil", "Boiler - Oil" },
                    { 21, "Boilers/Heat Generators", "Boilers/Heat Generators" },
                    { 22, "Building Management Systems", "Building Management Systems" },
                    { 23, "Burners", "Burners" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Categories");
        }
    }
}
