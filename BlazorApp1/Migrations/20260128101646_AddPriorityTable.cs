using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace BlazorApp1.Migrations
{
    /// <inheritdoc />
    public partial class AddPriorityTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Priorities",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Priorities", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Priorities",
                columns: new[] { "Id", "Code", "Description" },
                values: new object[,]
                {
                    { 1, "P2", "Critical" },
                    { 2, "P3", "High" },
                    { 3, "P4", "Medium" },
                    { 4, "P5", "Low" },
                    { 5, "P6", "Quoted" },
                    { 6, "P7", "On Hold" },
                    { 7, "P8", "Project Works" },
                    { 8, "PPM", "PPM" },
                    { 9, "PPM", "Weekly" },
                    { 10, "PPM", "Monthly" },
                    { 11, "PPM", "Quarterly" },
                    { 12, "PPM", "Biannual" },
                    { 13, "PPM", "Yearly" },
                    { 14, "PPM", "Biennial" },
                    { 15, "PPM", "Quinquennial" },
                    { 16, "SCHED", "Scheduled Task" },
                    { 17, "SCHED", "Hourly (ST)" },
                    { 18, "SCHED", "Daily (ST)" },
                    { 19, "SCHED", "Weekly (ST)" },
                    { 20, "SCHED", "Monthly (ST)" },
                    { 21, "SCHED", "Quarterly (ST)" },
                    { 22, "SFG20", "Red" },
                    { 23, "SFG20", "Pink" },
                    { 24, "SFG20", "Amber" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Priorities");
        }
    }
}
