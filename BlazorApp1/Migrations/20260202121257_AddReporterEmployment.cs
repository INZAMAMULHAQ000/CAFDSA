using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace BlazorApp1.Migrations
{
    /// <inheritdoc />
    public partial class AddReporterEmployment : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_WorkOrders_Reporters_ReporterId",
                table: "WorkOrders");

            migrationBuilder.RenameColumn(
                name: "ReporterId",
                table: "WorkOrders",
                newName: "ReporterProfileId");

            migrationBuilder.RenameIndex(
                name: "IX_WorkOrders_ReporterId",
                table: "WorkOrders",
                newName: "IX_WorkOrders_ReporterProfileId");

            migrationBuilder.CreateTable(
                name: "CostCentres",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Key = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Area = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ShortDescription = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CostCentres", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CostCodes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Key = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Mandatory = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ShortDescription = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    GroupingCode = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CostCodes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "departments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_departments", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "dept_groups",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_dept_groups", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "elements",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_elements", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "reporter_profiles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FirstName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Surname = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    JobTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StaffId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ContactClass = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Company = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserAccount = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DreamscapeUser = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Client = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Office = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Mobile = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Home = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Fax = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Other = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Bleeper = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Email1 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Email2 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LdapId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PictureUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Address = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    Postcode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Country = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsProfileComplete = table.Column<bool>(type: "bit", nullable: false),
                    BuildingId = table.Column<int>(type: "int", nullable: true),
                    LocationId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_reporter_profiles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_reporter_profiles_Buildings_BuildingId",
                        column: x => x.BuildingId,
                        principalTable: "Buildings",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_reporter_profiles_Locations_LocationId",
                        column: x => x.LocationId,
                        principalTable: "Locations",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "UserDefinedLookups",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserDefinedLookups", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "reporter_profile_employment",
                columns: table => new
                {
                    ReporterProfileId = table.Column<int>(type: "int", nullable: false),
                    DepartmentId = table.Column<int>(type: "int", nullable: true),
                    ElementId = table.Column<int>(type: "int", nullable: true),
                    BuildingId = table.Column<int>(type: "int", nullable: true),
                    DeptGroupId = table.Column<int>(type: "int", nullable: true),
                    ManagerId = table.Column<int>(type: "int", nullable: true),
                    LocationId = table.Column<int>(type: "int", nullable: true),
                    CostCentreId = table.Column<int>(type: "int", nullable: true),
                    CostCodeId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_reporter_profile_employment", x => x.ReporterProfileId);
                    table.ForeignKey(
                        name: "FK_reporter_profile_employment_Buildings_BuildingId",
                        column: x => x.BuildingId,
                        principalTable: "Buildings",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_reporter_profile_employment_CostCentres_CostCentreId",
                        column: x => x.CostCentreId,
                        principalTable: "CostCentres",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_reporter_profile_employment_CostCodes_CostCodeId",
                        column: x => x.CostCodeId,
                        principalTable: "CostCodes",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_reporter_profile_employment_Locations_LocationId",
                        column: x => x.LocationId,
                        principalTable: "Locations",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_reporter_profile_employment_departments_DepartmentId",
                        column: x => x.DepartmentId,
                        principalTable: "departments",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_reporter_profile_employment_dept_groups_DeptGroupId",
                        column: x => x.DeptGroupId,
                        principalTable: "dept_groups",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_reporter_profile_employment_elements_ElementId",
                        column: x => x.ElementId,
                        principalTable: "elements",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_reporter_profile_employment_reporter_profiles_ManagerId",
                        column: x => x.ManagerId,
                        principalTable: "reporter_profiles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_reporter_profile_employment_reporter_profiles_ReporterProfileId",
                        column: x => x.ReporterProfileId,
                        principalTable: "reporter_profiles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "reporter_profiles_general",
                columns: table => new
                {
                    ReporterProfileId = table.Column<int>(type: "int", nullable: false),
                    EmployeeType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DeskStatus = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Team = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DirectoryQty = table.Column<int>(type: "int", nullable: false),
                    JoiningDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsFirstAider = table.Column<bool>(type: "bit", nullable: false),
                    IsFireWarden = table.Column<bool>(type: "bit", nullable: false),
                    SecurityNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhotoIdNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CarRegistration1 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CarRegistration2 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CarPark = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Position = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Grade = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GridReference = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DeskNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LeavingDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    FirstAidExpiry = table.Column<DateTime>(type: "datetime2", nullable: true),
                    SecNoExpiry = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Photograph = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_reporter_profiles_general", x => x.ReporterProfileId);
                    table.ForeignKey(
                        name: "FK_reporter_profiles_general_reporter_profiles_ReporterProfileId",
                        column: x => x.ReporterProfileId,
                        principalTable: "reporter_profiles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "CostCentres",
                columns: new[] { "Id", "Area", "Key", "Name", "ShortDescription", "Status" },
                values: new object[,]
                {
                    { 1, "0", "General", "General", "", "Active" },
                    { 2, "0", "Repairs", "Repairs", "", "Active" }
                });

            migrationBuilder.InsertData(
                table: "CostCodes",
                columns: new[] { "Id", "Code", "GroupingCode", "Key", "Mandatory", "ShortDescription" },
                values: new object[,]
                {
                    { 1, "MAINT-01", "MAINT", "CC-001", "No", "General Maintenance" },
                    { 2, "ELEC-01", "ELEC", "CC-002", "Yes", "Electrical Repairs" },
                    { 3, "PLUM-01", "PLUM", "CC-003", "No", "Plumbing Services" }
                });

            migrationBuilder.InsertData(
                table: "UserDefinedLookups",
                columns: new[] { "Id", "Description", "Name" },
                values: new object[,]
                {
                    { 1, "L1 Description", "L1" },
                    { 2, "L2 Description", "L2" },
                    { 3, "L3 Description", "L3" },
                    { 4, "L4 Description", "L4" },
                    { 5, "L5 Description", "L5" },
                    { 6, "L6 Description", "L6" },
                    { 7, "L7 Description", "L7" },
                    { 8, "L8 Description", "L8" },
                    { 9, "L9 Description", "L9" },
                    { 10, "L10 Description", "L10" }
                });

            migrationBuilder.InsertData(
                table: "departments",
                columns: new[] { "Id", "Code", "Name" },
                values: new object[,]
                {
                    { 1, "IT", "Information Technology" },
                    { 2, "HR", "Human Resources" },
                    { 3, "FIN", "Finance" },
                    { 4, "OPS", "Operations" }
                });

            migrationBuilder.InsertData(
                table: "dept_groups",
                columns: new[] { "Id", "Code", "Name" },
                values: new object[,]
                {
                    { 1, "GRP-A", "Group A" },
                    { 2, "GRP-B", "Group B" }
                });

            migrationBuilder.InsertData(
                table: "elements",
                columns: new[] { "Id", "Code", "Name" },
                values: new object[,]
                {
                    { 1, "EL01", "Electrical" },
                    { 2, "PL01", "Plumbing" },
                    { 3, "HVAC", "HVAC" }
                });

            migrationBuilder.InsertData(
                table: "reporter_profiles",
                columns: new[] { "Id", "Address", "Bleeper", "BuildingId", "Client", "Company", "ContactClass", "Country", "DreamscapeUser", "Email1", "Email2", "Fax", "FirstName", "Home", "IsProfileComplete", "JobTitle", "LdapId", "LocationId", "Mobile", "Office", "Other", "PictureUrl", "Postcode", "StaffId", "Surname", "Title", "UserAccount" },
                values: new object[,]
                {
                    { 1, null, null, null, null, "ABC Services", null, null, null, "john.doe@example.com", null, null, "John", null, true, "Facilities Manager", null, null, "0501234567", null, null, null, null, null, "Doe", null, null },
                    { 2, null, null, null, null, "XYZ Corp", null, null, null, "jane.smith@example.com", null, null, "Jane", null, true, "Safety Officer", null, null, "0507654321", null, null, null, null, null, "Smith", null, null }
                });

            migrationBuilder.CreateIndex(
                name: "IX_reporter_profile_employment_BuildingId",
                table: "reporter_profile_employment",
                column: "BuildingId");

            migrationBuilder.CreateIndex(
                name: "IX_reporter_profile_employment_CostCentreId",
                table: "reporter_profile_employment",
                column: "CostCentreId");

            migrationBuilder.CreateIndex(
                name: "IX_reporter_profile_employment_CostCodeId",
                table: "reporter_profile_employment",
                column: "CostCodeId");

            migrationBuilder.CreateIndex(
                name: "IX_reporter_profile_employment_DepartmentId",
                table: "reporter_profile_employment",
                column: "DepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_reporter_profile_employment_DeptGroupId",
                table: "reporter_profile_employment",
                column: "DeptGroupId");

            migrationBuilder.CreateIndex(
                name: "IX_reporter_profile_employment_ElementId",
                table: "reporter_profile_employment",
                column: "ElementId");

            migrationBuilder.CreateIndex(
                name: "IX_reporter_profile_employment_LocationId",
                table: "reporter_profile_employment",
                column: "LocationId");

            migrationBuilder.CreateIndex(
                name: "IX_reporter_profile_employment_ManagerId",
                table: "reporter_profile_employment",
                column: "ManagerId");

            migrationBuilder.CreateIndex(
                name: "IX_reporter_profiles_BuildingId",
                table: "reporter_profiles",
                column: "BuildingId");

            migrationBuilder.CreateIndex(
                name: "IX_reporter_profiles_LocationId",
                table: "reporter_profiles",
                column: "LocationId");

            migrationBuilder.AddForeignKey(
                name: "FK_WorkOrders_reporter_profiles_ReporterProfileId",
                table: "WorkOrders",
                column: "ReporterProfileId",
                principalTable: "reporter_profiles",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_WorkOrders_reporter_profiles_ReporterProfileId",
                table: "WorkOrders");

            migrationBuilder.DropTable(
                name: "reporter_profile_employment");

            migrationBuilder.DropTable(
                name: "reporter_profiles_general");

            migrationBuilder.DropTable(
                name: "UserDefinedLookups");

            migrationBuilder.DropTable(
                name: "CostCentres");

            migrationBuilder.DropTable(
                name: "CostCodes");

            migrationBuilder.DropTable(
                name: "departments");

            migrationBuilder.DropTable(
                name: "dept_groups");

            migrationBuilder.DropTable(
                name: "elements");

            migrationBuilder.DropTable(
                name: "reporter_profiles");

            migrationBuilder.RenameColumn(
                name: "ReporterProfileId",
                table: "WorkOrders",
                newName: "ReporterId");

            migrationBuilder.RenameIndex(
                name: "IX_WorkOrders_ReporterProfileId",
                table: "WorkOrders",
                newName: "IX_WorkOrders_ReporterId");

            migrationBuilder.AddForeignKey(
                name: "FK_WorkOrders_Reporters_ReporterId",
                table: "WorkOrders",
                column: "ReporterId",
                principalTable: "Reporters",
                principalColumn: "Id");
        }
    }
}
