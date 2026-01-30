using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace BlazorApp1.Migrations
{
    /// <inheritdoc />
    public partial class AddDisciplines : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Disciplines",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Disciplines", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Disciplines",
                columns: new[] { "Id", "Code", "Name" },
                values: new object[,]
                {
                    { 1, "Audit & Compliance", "HSE officer" },
                    { 2, "Audit & Compliance", "QHSE Manager" },
                    { 3, "Civil", "Building Trade" },
                    { 4, "Civil", "Tile Installer" },
                    { 5, "Civil", "Painter" },
                    { 6, "Civil", "Masonry / Plasterer" },
                    { 7, "Civil", "Glazier" },
                    { 8, "Civil", "Civil Technician" },
                    { 9, "Civil", "Civil Supervisor" },
                    { 10, "Civil", "Carpenter" },
                    { 11, "Contractor", "Lift Contractor" },
                    { 12, "Contractor", "Pest Control" },
                    { 13, "Contractor", "Security Services" },
                    { 14, "Contractor", "Landscaping Contractor" },
                    { 15, "Contractor", "Energy Management" },
                    { 16, "Contractor", "Waste Management" },
                    { 17, "Engineer", "Controls Engineer" },
                    { 18, "External", "Courier" },
                    { 19, "Fire Life Safety", "Fire Marshall" },
                    { 20, "Fire Life Safety", "Fire Fighting Technician" },
                    { 21, "Food and Beverage", "Catering General" },
                    { 22, "Gas Service", "Gas Engineer" },
                    { 23, "Gas Service", "Gas Safe" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Disciplines");
        }
    }
}
