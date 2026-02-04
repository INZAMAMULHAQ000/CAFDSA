using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace BlazorApp1.Migrations
{
    /// <inheritdoc />
    public partial class AddCompanyTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "communication_preferences",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_communication_preferences", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Companies",
                columns: table => new
                {
                    CompanyID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CompanyName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    CompanyCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    WebAddress = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    Comments = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsInternalSupplier = table.Column<bool>(type: "bit", nullable: false),
                    IsOnHold = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Companies", x => x.CompanyID);
                });

            migrationBuilder.CreateTable(
                name: "contact_preferences",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_contact_preferences", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Countries",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Code = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Countries", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "reporter_profile_notes",
                columns: table => new
                {
                    ReporterProfileId = table.Column<int>(type: "int", nullable: false),
                    AdditionalNeeds = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ImportantFlag = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_reporter_profile_notes", x => x.ReporterProfileId);
                    table.ForeignKey(
                        name: "FK_reporter_profile_notes_reporter_profiles_ReporterProfileId",
                        column: x => x.ReporterProfileId,
                        principalTable: "reporter_profiles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CompanyAddresses",
                columns: table => new
                {
                    AddressID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CompanyID = table.Column<int>(type: "int", nullable: false),
                    AddressType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ContactName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    AddressText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Postcode = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Country = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Telephone = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Fax = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CompanyAddresses", x => x.AddressID);
                    table.ForeignKey(
                        name: "FK_CompanyAddresses_Companies_CompanyID",
                        column: x => x.CompanyID,
                        principalTable: "Companies",
                        principalColumn: "CompanyID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CompanyFinancials",
                columns: table => new
                {
                    CompanyID = table.Column<int>(type: "int", nullable: false),
                    Category = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    TaxNumber = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    CreditRisk = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    InvoicePrefix = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    NextInvoiceNumber = table.Column<int>(type: "int", nullable: false),
                    NextPONumber = table.Column<int>(type: "int", nullable: false),
                    NextPORequestNumber = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CompanyFinancials", x => x.CompanyID);
                    table.ForeignKey(
                        name: "FK_CompanyFinancials_Companies_CompanyID",
                        column: x => x.CompanyID,
                        principalTable: "Companies",
                        principalColumn: "CompanyID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "reporter_profile_communications",
                columns: table => new
                {
                    ReporterProfileId = table.Column<int>(type: "int", nullable: false),
                    CommunicationPreferenceId = table.Column<int>(type: "int", nullable: true),
                    ContactPreferenceId = table.Column<int>(type: "int", nullable: true),
                    PreferredContactDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_reporter_profile_communications", x => x.ReporterProfileId);
                    table.ForeignKey(
                        name: "FK_reporter_profile_communications_communication_preferences_CommunicationPreferenceId",
                        column: x => x.CommunicationPreferenceId,
                        principalTable: "communication_preferences",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_reporter_profile_communications_contact_preferences_ContactPreferenceId",
                        column: x => x.ContactPreferenceId,
                        principalTable: "contact_preferences",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_reporter_profile_communications_reporter_profiles_ReporterProfileId",
                        column: x => x.ReporterProfileId,
                        principalTable: "reporter_profiles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "communication_preferences",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "Email" },
                    { 2, "Phone" },
                    { 3, "SMS" },
                    { 4, "In Person" },
                    { 5, "Portal Notification" }
                });

            migrationBuilder.InsertData(
                table: "contact_preferences",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "Office Hours Only" },
                    { 2, "Anytime" },
                    { 3, "Emergency Only" },
                    { 4, "No Phone Calls" },
                    { 5, "Email Only" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_CompanyAddresses_CompanyID",
                table: "CompanyAddresses",
                column: "CompanyID");

            migrationBuilder.CreateIndex(
                name: "IX_reporter_profile_communications_CommunicationPreferenceId",
                table: "reporter_profile_communications",
                column: "CommunicationPreferenceId");

            migrationBuilder.CreateIndex(
                name: "IX_reporter_profile_communications_ContactPreferenceId",
                table: "reporter_profile_communications",
                column: "ContactPreferenceId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CompanyAddresses");

            migrationBuilder.DropTable(
                name: "CompanyFinancials");

            migrationBuilder.DropTable(
                name: "Countries");

            migrationBuilder.DropTable(
                name: "reporter_profile_communications");

            migrationBuilder.DropTable(
                name: "reporter_profile_notes");

            migrationBuilder.DropTable(
                name: "Companies");

            migrationBuilder.DropTable(
                name: "communication_preferences");

            migrationBuilder.DropTable(
                name: "contact_preferences");
        }
    }
}
