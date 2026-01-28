using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BlazorApp1.Migrations
{
    /// <inheritdoc />
    public partial class UpdateBuildingFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Address",
                table: "Buildings",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Code",
                table: "Buildings",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Country",
                table: "Buildings",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PostCode",
                table: "Buildings",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Address", "Code", "Country", "Name", "PostCode" },
                values: new object[] { "123 University Ave", "MC01", "USA", "Main Campus", "12345" });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Address", "Code", "Country", "Name", "PostCode" },
                values: new object[] { "456 Science Park", "RL02", "USA", "Research Lab", "67890" });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Address", "Code", "Country", "Name", "PostCode" },
                values: new object[] { "789 Business Rd", "AO03", "USA", "Admin Office", "13579" });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Address", "Code", "Country", "PostCode" },
                values: new object[] { null, null, null, null });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Address", "Code", "Country", "PostCode" },
                values: new object[] { null, null, null, null });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Address", "Code", "Country", "PostCode" },
                values: new object[] { null, null, null, null });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "Address", "Code", "Country", "PostCode" },
                values: new object[] { null, null, null, null });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "Address", "Code", "Country", "PostCode" },
                values: new object[] { null, null, null, null });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "Address", "Code", "Country", "PostCode" },
                values: new object[] { null, null, null, null });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "Address", "Code", "Country", "PostCode" },
                values: new object[] { null, null, null, null });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Address",
                table: "Buildings");

            migrationBuilder.DropColumn(
                name: "Code",
                table: "Buildings");

            migrationBuilder.DropColumn(
                name: "Country",
                table: "Buildings");

            migrationBuilder.DropColumn(
                name: "PostCode",
                table: "Buildings");

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 1,
                column: "Name",
                value: "Building 1");

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 2,
                column: "Name",
                value: "Building 2");

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 3,
                column: "Name",
                value: "Building 3");
        }
    }
}
