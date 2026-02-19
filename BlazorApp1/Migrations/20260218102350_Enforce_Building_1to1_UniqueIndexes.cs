using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace BlazorApp1.Migrations
{
    /// <inheritdoc />
    public partial class Enforce_Building_1to1_UniqueIndexes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CompanyAddresses_Companies_CompanyID",
                table: "CompanyAddresses");

            migrationBuilder.DropForeignKey(
                name: "FK_CompanyFinancials_Companies_CompanyID",
                table: "CompanyFinancials");

            migrationBuilder.DropForeignKey(
                name: "FK_WorkOrders_Contracts_ContractId",
                table: "WorkOrders");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Countries",
                table: "Countries");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Companies",
                table: "Companies");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Contracts",
                table: "Contracts");

            migrationBuilder.DropPrimaryKey(
                name: "PK_CompanyFinancials",
                table: "CompanyFinancials");

            migrationBuilder.DropPrimaryKey(
                name: "PK_CompanyAddresses",
                table: "CompanyAddresses");

            migrationBuilder.DropColumn(
                name: "Address",
                table: "Buildings");

            migrationBuilder.DropColumn(
                name: "Country",
                table: "Buildings");

            migrationBuilder.DropColumn(
                name: "PostCode",
                table: "Buildings");

            migrationBuilder.EnsureSchema(
                name: "dbo");

            migrationBuilder.RenameTable(
                name: "Countries",
                newName: "countries");

            migrationBuilder.RenameTable(
                name: "Companies",
                newName: "companies");

            migrationBuilder.RenameTable(
                name: "Contracts",
                newName: "contracts",
                newSchema: "dbo");

            migrationBuilder.RenameTable(
                name: "CompanyFinancials",
                newName: "company_financials");

            migrationBuilder.RenameTable(
                name: "CompanyAddresses",
                newName: "company_addresses");

            migrationBuilder.RenameColumn(
                name: "Description",
                table: "Priorities",
                newName: "Name");

            migrationBuilder.RenameColumn(
                name: "Id",
                schema: "dbo",
                table: "contracts",
                newName: "ContractId");

            migrationBuilder.RenameIndex(
                name: "IX_CompanyAddresses_CompanyID",
                table: "company_addresses",
                newName: "IX_company_addresses_CompanyID");

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                table: "Priorities",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedDate",
                table: "Priorities",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "Priorities",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "ModifiedBy",
                table: "Priorities",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ModifiedDate",
                table: "Priorities",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PostSchedulingSlaTypeId",
                table: "Priorities",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PreSchedulingSlaTypeId",
                table: "Priorities",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SchedulingWeight",
                table: "Priorities",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedDate",
                table: "Buildings",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "Buildings",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "ModifiedDate",
                table: "Buildings",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Title",
                schema: "dbo",
                table: "contracts",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Reference",
                schema: "dbo",
                table: "contracts",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<string>(
                name: "ContractStatus",
                schema: "dbo",
                table: "contracts",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "dbo",
                table: "contracts",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedDate",
                schema: "dbo",
                table: "contracts",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "Currency",
                schema: "dbo",
                table: "contracts",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "ExcludesPpmsFromSla",
                schema: "dbo",
                table: "contracts",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "FamilyTaskOverride",
                schema: "dbo",
                table: "contracts",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "Fax",
                schema: "dbo",
                table: "contracts",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "FinishDate",
                schema: "dbo",
                table: "contracts",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "FullPpmId",
                schema: "dbo",
                table: "contracts",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "Hours",
                schema: "dbo",
                table: "contracts",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "IgnoreDatesForContractStatus",
                schema: "dbo",
                table: "contracts",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                schema: "dbo",
                table: "contracts",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "ModifiedBy",
                schema: "dbo",
                table: "contracts",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ModifiedDate",
                schema: "dbo",
                table: "contracts",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "PrefixTaskIds",
                schema: "dbo",
                table: "contracts",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "ReviewDate",
                schema: "dbo",
                table: "contracts",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "SchedulableByDefault",
                schema: "dbo",
                table: "contracts",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "Skill360Id",
                schema: "dbo",
                table: "contracts",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "StartDate",
                schema: "dbo",
                table: "contracts",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "Sum",
                schema: "dbo",
                table: "contracts",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "Supervisors",
                schema: "dbo",
                table: "contracts",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SupplierId",
                schema: "dbo",
                table: "contracts",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TaskPrefix",
                schema: "dbo",
                table: "contracts",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TaxCode",
                schema: "dbo",
                table: "contracts",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "TaxRate",
                schema: "dbo",
                table: "contracts",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "Telephone",
                schema: "dbo",
                table: "contracts",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Type",
                schema: "dbo",
                table: "contracts",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Web",
                schema: "dbo",
                table: "contracts",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_countries",
                table: "countries",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_companies",
                table: "companies",
                column: "CompanyID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_contracts",
                schema: "dbo",
                table: "contracts",
                column: "ContractId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_company_financials",
                table: "company_financials",
                column: "CompanyID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_company_addresses",
                table: "company_addresses",
                column: "AddressID");

            migrationBuilder.CreateTable(
                name: "areas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_areas", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "auto_create_task_po_options",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_auto_create_task_po_options", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "building_branches",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_building_branches", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "building_clients",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_building_clients", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "building_complexes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_building_complexes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "building_details",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BuildingId = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_building_details", x => x.Id);
                    table.ForeignKey(
                        name: "FK_building_details_Buildings_BuildingId",
                        column: x => x.BuildingId,
                        principalTable: "Buildings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "building_general",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BuildingId = table.Column<int>(type: "int", nullable: false),
                    ComplexId = table.Column<int>(type: "int", nullable: true),
                    TimeZoneId = table.Column<int>(type: "int", nullable: true),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Freeholder = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsDeliveryAddress = table.Column<bool>(type: "bit", nullable: false),
                    BuildingTypeId = table.Column<int>(type: "int", nullable: true),
                    ClientId = table.Column<int>(type: "int", nullable: true),
                    BranchId = table.Column<int>(type: "int", nullable: true),
                    Postcode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    HasDisabledAccess = table.Column<bool>(type: "bit", nullable: false),
                    Country = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SchedulingAddTime = table.Column<TimeSpan>(type: "time", nullable: true),
                    CalendarId = table.Column<int>(type: "int", nullable: true),
                    LackOfNetworkCoverage = table.Column<bool>(type: "bit", nullable: false),
                    PurchasePrice = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    PurchaseDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    PropertyValue = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    InsuranceValue = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    BuildingInsurer = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OccupancyType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NoOfFloors = table.Column<int>(type: "int", nullable: true),
                    NoOfOccupiedFloors = table.Column<int>(type: "int", nullable: true),
                    IsListedBuilding = table.Column<bool>(type: "bit", nullable: false),
                    CostCentreId = table.Column<int>(type: "int", nullable: true),
                    OpenFrom = table.Column<TimeSpan>(type: "time", nullable: true),
                    OpenTo = table.Column<TimeSpan>(type: "time", nullable: true),
                    Monday = table.Column<bool>(type: "bit", nullable: false),
                    Tuesday = table.Column<bool>(type: "bit", nullable: false),
                    Wednesday = table.Column<bool>(type: "bit", nullable: false),
                    Thursday = table.Column<bool>(type: "bit", nullable: false),
                    Friday = table.Column<bool>(type: "bit", nullable: false),
                    Saturday = table.Column<bool>(type: "bit", nullable: false),
                    Sunday = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_building_general", x => x.Id);
                    table.ForeignKey(
                        name: "FK_building_general_Buildings_BuildingId",
                        column: x => x.BuildingId,
                        principalTable: "Buildings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "building_geographic",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BuildingId = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_building_geographic", x => x.Id);
                    table.ForeignKey(
                        name: "FK_building_geographic_Buildings_BuildingId",
                        column: x => x.BuildingId,
                        principalTable: "Buildings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "building_notes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BuildingId = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_building_notes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_building_notes_Buildings_BuildingId",
                        column: x => x.BuildingId,
                        principalTable: "Buildings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "building_other",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BuildingId = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_building_other", x => x.Id);
                    table.ForeignKey(
                        name: "FK_building_other_Buildings_BuildingId",
                        column: x => x.BuildingId,
                        principalTable: "Buildings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "building_types",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_building_types", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "calendars",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_calendars", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "charge_period_types",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_charge_period_types", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "company_insurances",
                columns: table => new
                {
                    CompanyID = table.Column<int>(type: "int", nullable: false),
                    FromDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ExpiryDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RenewalDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    PolicyDetails = table.Column<string>(type: "nvarchar(2500)", maxLength: 2500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_company_insurances", x => x.CompanyID);
                    table.ForeignKey(
                        name: "FK_company_insurances_companies_CompanyID",
                        column: x => x.CompanyID,
                        principalTable: "companies",
                        principalColumn: "CompanyID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "contract_auto_despatch_options",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_contract_auto_despatch_options", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "contract_contract_hours",
                columns: table => new
                {
                    ContractContractHoursId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ContractId = table.Column<int>(type: "int", nullable: false),
                    UseAvailabilityTimes = table.Column<bool>(type: "bit", nullable: false),
                    MondayFrom = table.Column<TimeSpan>(type: "time", nullable: true),
                    MondayTo = table.Column<TimeSpan>(type: "time", nullable: true),
                    TuesdayFrom = table.Column<TimeSpan>(type: "time", nullable: true),
                    TuesdayTo = table.Column<TimeSpan>(type: "time", nullable: true),
                    WednesdayFrom = table.Column<TimeSpan>(type: "time", nullable: true),
                    WednesdayTo = table.Column<TimeSpan>(type: "time", nullable: true),
                    ThursdayFrom = table.Column<TimeSpan>(type: "time", nullable: true),
                    ThursdayTo = table.Column<TimeSpan>(type: "time", nullable: true),
                    FridayFrom = table.Column<TimeSpan>(type: "time", nullable: true),
                    FridayTo = table.Column<TimeSpan>(type: "time", nullable: true),
                    SaturdayFrom = table.Column<TimeSpan>(type: "time", nullable: true),
                    SaturdayTo = table.Column<TimeSpan>(type: "time", nullable: true),
                    SundayFrom = table.Column<TimeSpan>(type: "time", nullable: true),
                    SundayTo = table.Column<TimeSpan>(type: "time", nullable: true),
                    Comments = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_contract_contract_hours", x => x.ContractContractHoursId);
                    table.ForeignKey(
                        name: "FK_contract_contract_hours_contracts_ContractId",
                        column: x => x.ContractId,
                        principalSchema: "dbo",
                        principalTable: "contracts",
                        principalColumn: "ContractId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "contract_cost_calc_types",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_contract_cost_calc_types", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "contract_gateway_options",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_contract_gateway_options", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "floors",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_floors", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "location_conditions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_location_conditions", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "location_notes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LocationId = table.Column<int>(type: "int", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(1500)", maxLength: 1500, nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_location_notes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_location_notes_Locations_LocationId",
                        column: x => x.LocationId,
                        principalTable: "Locations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "location_types",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_location_types", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "locational_status",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_locational_status", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "months_of_year",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_months_of_year", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ppm_issue_templates",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ppm_issue_templates", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "service_payment_types",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_service_payment_types", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Skills",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Skills", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "sla_types",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_sla_types", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "sor_approval_sources",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_sor_approval_sources", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "space_functions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_space_functions", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "task_event_matrices",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_task_event_matrices", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "time_zone_lookups",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Offset = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_time_zone_lookups", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "user_accounts",
                columns: table => new
                {
                    UserID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LoginName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    LDAPAccount = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Password = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    UseWindowsAuth = table.Column<bool>(type: "bit", nullable: false),
                    AccountDisabled = table.Column<bool>(type: "bit", nullable: false),
                    LockedOut = table.Column<bool>(type: "bit", nullable: false),
                    GuestAccount = table.Column<bool>(type: "bit", nullable: false),
                    IntuitiveUser = table.Column<bool>(type: "bit", nullable: false),
                    IntuitiveContractFiltersEnabled = table.Column<bool>(type: "bit", nullable: false),
                    ForceChangePassword = table.Column<bool>(type: "bit", nullable: false),
                    PasswordNeverExpires = table.Column<bool>(type: "bit", nullable: false),
                    TranslationSet = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    AccountProfile = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    TimeZone = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    IntuitiveUserRole = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ExpiryDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_user_accounts", x => x.UserID);
                });

            migrationBuilder.CreateTable(
                name: "week_days",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_week_days", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "location_other",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LocationId = table.Column<int>(type: "int", nullable: false),
                    IsAV = table.Column<bool>(type: "bit", nullable: false),
                    IsVideoConf = table.Column<bool>(type: "bit", nullable: false),
                    IsTeleConf = table.Column<bool>(type: "bit", nullable: false),
                    IsCatering = table.Column<bool>(type: "bit", nullable: false),
                    HasWindow = table.Column<bool>(type: "bit", nullable: false),
                    HasITFacilities = table.Column<bool>(type: "bit", nullable: false),
                    HasDisabledAccess = table.Column<bool>(type: "bit", nullable: false),
                    NetUsableSpace = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    ServiceCharge = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Rate = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    PerId = table.Column<int>(type: "int", nullable: true),
                    CostCentreId = table.Column<int>(type: "int", nullable: true),
                    Latitude = table.Column<decimal>(type: "decimal(10,6)", nullable: true),
                    Longitude = table.Column<decimal>(type: "decimal(10,6)", nullable: true),
                    Elevation = table.Column<decimal>(type: "decimal(10,2)", nullable: true),
                    CeilingHeight = table.Column<decimal>(type: "decimal(10,2)", nullable: true),
                    ExternalSystem = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ExternalObject = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ExternalIdentifier = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    GISReference = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_location_other", x => x.Id);
                    table.ForeignKey(
                        name: "FK_location_other_CostCentres_CostCentreId",
                        column: x => x.CostCentreId,
                        principalTable: "CostCentres",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_location_other_Locations_LocationId",
                        column: x => x.LocationId,
                        principalTable: "Locations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_location_other_charge_period_types_PerId",
                        column: x => x.PerId,
                        principalTable: "charge_period_types",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "contract_payment_mechanism",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ContractId = table.Column<int>(type: "int", nullable: false),
                    ServicePaymentId = table.Column<int>(type: "int", nullable: true),
                    Percentage = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    GeneratePerCalendarSession = table.Column<bool>(type: "bit", nullable: false),
                    GenerateFailedPeriods = table.Column<bool>(type: "bit", nullable: false),
                    Response = table.Column<bool>(type: "bit", nullable: false),
                    Attend = table.Column<bool>(type: "bit", nullable: false),
                    Contain = table.Column<bool>(type: "bit", nullable: false),
                    Fix = table.Column<bool>(type: "bit", nullable: false),
                    UserDefined = table.Column<bool>(type: "bit", nullable: false),
                    CalendarSessionResponseTime = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_contract_payment_mechanism", x => x.Id);
                    table.ForeignKey(
                        name: "FK_contract_payment_mechanism_contracts_ContractId",
                        column: x => x.ContractId,
                        principalSchema: "dbo",
                        principalTable: "contracts",
                        principalColumn: "ContractId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_contract_payment_mechanism_service_payment_types_ServicePaymentId",
                        column: x => x.ServicePaymentId,
                        principalTable: "service_payment_types",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "contract_purchasing",
                columns: table => new
                {
                    ContractPurchasingId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ContractId = table.Column<int>(type: "int", nullable: false),
                    EnableStandardPurchaseOrdersForTasks = table.Column<bool>(type: "bit", nullable: false),
                    AllowMultiTaskPurchaseOrders = table.Column<bool>(type: "bit", nullable: false),
                    AllowAdvancedHelpdeskPOCreation = table.Column<bool>(type: "bit", nullable: false),
                    EnableTaskWorkOrderPOFromEstimates = table.Column<bool>(type: "bit", nullable: false),
                    CreatePOLinesFromTaskActions = table.Column<bool>(type: "bit", nullable: false),
                    AutoReceiptCompletedTaskPOs = table.Column<bool>(type: "bit", nullable: false),
                    AutoCreateTaskWorkOrderPOsId = table.Column<int>(type: "int", nullable: true),
                    RequireApprovalForNewSORs = table.Column<bool>(type: "bit", nullable: false),
                    SORApprovalSourceId = table.Column<int>(type: "int", nullable: true),
                    SORApprovalThreshold = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_contract_purchasing", x => x.ContractPurchasingId);
                    table.ForeignKey(
                        name: "FK_contract_purchasing_auto_create_task_po_options_AutoCreateTaskWorkOrderPOsId",
                        column: x => x.AutoCreateTaskWorkOrderPOsId,
                        principalTable: "auto_create_task_po_options",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_contract_purchasing_contracts_ContractId",
                        column: x => x.ContractId,
                        principalSchema: "dbo",
                        principalTable: "contracts",
                        principalColumn: "ContractId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_contract_purchasing_sor_approval_sources_SORApprovalSourceId",
                        column: x => x.SORApprovalSourceId,
                        principalTable: "sor_approval_sources",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "location_general",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LocationId = table.Column<int>(type: "int", nullable: false),
                    BuildingId = table.Column<int>(type: "int", nullable: true),
                    FloorId = table.Column<int>(type: "int", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    AreaId = table.Column<int>(type: "int", nullable: true),
                    Telephone = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    LocationNumber = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Barcode = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    PowerPoints = table.Column<int>(type: "int", nullable: true),
                    NetworkPoints = table.Column<int>(type: "int", nullable: true),
                    CalendarId = table.Column<int>(type: "int", nullable: true),
                    SchedulingWeight = table.Column<int>(type: "int", nullable: true),
                    Is24Hours = table.Column<bool>(type: "bit", nullable: false),
                    IsExamCapable = table.Column<bool>(type: "bit", nullable: false),
                    StartTime = table.Column<TimeSpan>(type: "time", nullable: true),
                    FinishTime = table.Column<TimeSpan>(type: "time", nullable: true),
                    SetupTimeMinutes = table.Column<int>(type: "int", nullable: true),
                    ClosureTimeMinutes = table.Column<int>(type: "int", nullable: true),
                    StandardSeats = table.Column<int>(type: "int", nullable: true),
                    MaxSeats = table.Column<int>(type: "int", nullable: true),
                    ExamSeats = table.Column<int>(type: "int", nullable: true),
                    LocationUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    LocationalStatusId = table.Column<int>(type: "int", nullable: true),
                    LocationTypeId = table.Column<int>(type: "int", nullable: true),
                    SpaceFunctionId = table.Column<int>(type: "int", nullable: true),
                    ConditionId = table.Column<int>(type: "int", nullable: true),
                    IsStockLocation = table.Column<bool>(type: "bit", nullable: false),
                    IsMobileLocation = table.Column<bool>(type: "bit", nullable: false),
                    IsStockIssueApprovalRequired = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_location_general", x => x.Id);
                    table.ForeignKey(
                        name: "FK_location_general_Buildings_BuildingId",
                        column: x => x.BuildingId,
                        principalTable: "Buildings",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_location_general_Locations_LocationId",
                        column: x => x.LocationId,
                        principalTable: "Locations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_location_general_areas_AreaId",
                        column: x => x.AreaId,
                        principalTable: "areas",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_location_general_calendars_CalendarId",
                        column: x => x.CalendarId,
                        principalTable: "calendars",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_location_general_floors_FloorId",
                        column: x => x.FloorId,
                        principalTable: "floors",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_location_general_location_conditions_ConditionId",
                        column: x => x.ConditionId,
                        principalTable: "location_conditions",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_location_general_location_types_LocationTypeId",
                        column: x => x.LocationTypeId,
                        principalTable: "location_types",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_location_general_locational_status_LocationalStatusId",
                        column: x => x.LocationalStatusId,
                        principalTable: "locational_status",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_location_general_space_functions_SpaceFunctionId",
                        column: x => x.SpaceFunctionId,
                        principalTable: "space_functions",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "contract_options",
                columns: table => new
                {
                    ContractOptionId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ContractId = table.Column<int>(type: "int", nullable: false),
                    UseTimeRecordsForMarkedAsCompleteDate = table.Column<bool>(type: "bit", nullable: false),
                    MakeTimesheetReferenceCompulsory = table.Column<bool>(type: "bit", nullable: false),
                    TaskEventMatrixId = table.Column<int>(type: "int", nullable: true),
                    EnableRequestedStatusForNewBreakdownTasks = table.Column<bool>(type: "bit", nullable: false),
                    DefaultLevelOfCompletionId = table.Column<int>(type: "int", nullable: true),
                    AutoSendTasksToGatewayId = table.Column<int>(type: "int", nullable: true),
                    DefaultCostCalculationTypeId = table.Column<int>(type: "int", nullable: true),
                    EnableAppointments = table.Column<bool>(type: "bit", nullable: false),
                    AutoDespatchAppointmentsId = table.Column<int>(type: "int", nullable: true),
                    FirstDayOfWeekId = table.Column<int>(type: "int", nullable: true),
                    FirstMonthOfYearId = table.Column<int>(type: "int", nullable: true),
                    BuildDormantPpmsYearsInAdvance = table.Column<int>(type: "int", nullable: false),
                    PromptBeforeReschedulingShiftablePpms = table.Column<bool>(type: "bit", nullable: false),
                    PpmIssueTemplateId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_contract_options", x => x.ContractOptionId);
                    table.ForeignKey(
                        name: "FK_contract_options_LevelOfCompletions_DefaultLevelOfCompletionId",
                        column: x => x.DefaultLevelOfCompletionId,
                        principalTable: "LevelOfCompletions",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_contract_options_contract_auto_despatch_options_AutoDespatchAppointmentsId",
                        column: x => x.AutoDespatchAppointmentsId,
                        principalTable: "contract_auto_despatch_options",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_contract_options_contract_cost_calc_types_DefaultCostCalculationTypeId",
                        column: x => x.DefaultCostCalculationTypeId,
                        principalTable: "contract_cost_calc_types",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_contract_options_contract_gateway_options_AutoSendTasksToGatewayId",
                        column: x => x.AutoSendTasksToGatewayId,
                        principalTable: "contract_gateway_options",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_contract_options_contracts_ContractId",
                        column: x => x.ContractId,
                        principalSchema: "dbo",
                        principalTable: "contracts",
                        principalColumn: "ContractId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_contract_options_months_of_year_FirstMonthOfYearId",
                        column: x => x.FirstMonthOfYearId,
                        principalTable: "months_of_year",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_contract_options_ppm_issue_templates_PpmIssueTemplateId",
                        column: x => x.PpmIssueTemplateId,
                        principalTable: "ppm_issue_templates",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_contract_options_task_event_matrices_TaskEventMatrixId",
                        column: x => x.TaskEventMatrixId,
                        principalTable: "task_event_matrices",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_contract_options_week_days_FirstDayOfWeekId",
                        column: x => x.FirstDayOfWeekId,
                        principalTable: "week_days",
                        principalColumn: "Id");
                });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedDate", "IsActive", "ModifiedDate" },
                values: new object[] { new DateTime(2026, 2, 18, 14, 23, 45, 747, DateTimeKind.Local).AddTicks(9125), true, null });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedDate", "IsActive", "ModifiedDate" },
                values: new object[] { new DateTime(2026, 2, 18, 14, 23, 45, 748, DateTimeKind.Local).AddTicks(853), true, null });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedDate", "IsActive", "ModifiedDate" },
                values: new object[] { new DateTime(2026, 2, 18, 14, 23, 45, 748, DateTimeKind.Local).AddTicks(927), true, null });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedDate", "IsActive", "ModifiedDate" },
                values: new object[] { new DateTime(2026, 2, 18, 14, 23, 45, 748, DateTimeKind.Local).AddTicks(930), true, null });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedDate", "IsActive", "ModifiedDate" },
                values: new object[] { new DateTime(2026, 2, 18, 14, 23, 45, 748, DateTimeKind.Local).AddTicks(932), true, null });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedDate", "IsActive", "ModifiedDate" },
                values: new object[] { new DateTime(2026, 2, 18, 14, 23, 45, 748, DateTimeKind.Local).AddTicks(934), true, null });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreatedDate", "IsActive", "ModifiedDate" },
                values: new object[] { new DateTime(2026, 2, 18, 14, 23, 45, 748, DateTimeKind.Local).AddTicks(937), true, null });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreatedDate", "IsActive", "ModifiedDate" },
                values: new object[] { new DateTime(2026, 2, 18, 14, 23, 45, 748, DateTimeKind.Local).AddTicks(939), true, null });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreatedDate", "IsActive", "ModifiedDate" },
                values: new object[] { new DateTime(2026, 2, 18, 14, 23, 45, 748, DateTimeKind.Local).AddTicks(942), true, null });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "CreatedDate", "IsActive", "ModifiedDate" },
                values: new object[] { new DateTime(2026, 2, 18, 14, 23, 45, 748, DateTimeKind.Local).AddTicks(944), true, null });

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedBy", "CreatedDate", "IsActive", "ModifiedBy", "ModifiedDate", "PostSchedulingSlaTypeId", "PreSchedulingSlaTypeId", "SchedulingWeight" },
                values: new object[] { "System", new DateTime(2026, 2, 18, 14, 23, 45, 743, DateTimeKind.Local).AddTicks(3078), true, null, null, null, null, 100 });

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedBy", "CreatedDate", "IsActive", "ModifiedBy", "ModifiedDate", "PostSchedulingSlaTypeId", "PreSchedulingSlaTypeId", "SchedulingWeight" },
                values: new object[] { "System", new DateTime(2026, 2, 18, 14, 23, 45, 745, DateTimeKind.Local).AddTicks(8439), true, null, null, null, null, 80 });

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedBy", "CreatedDate", "IsActive", "ModifiedBy", "ModifiedDate", "PostSchedulingSlaTypeId", "PreSchedulingSlaTypeId", "SchedulingWeight" },
                values: new object[] { "System", new DateTime(2026, 2, 18, 14, 23, 45, 745, DateTimeKind.Local).AddTicks(8485), true, null, null, null, null, 50 });

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedBy", "CreatedDate", "IsActive", "ModifiedBy", "ModifiedDate", "PostSchedulingSlaTypeId", "PreSchedulingSlaTypeId", "SchedulingWeight" },
                values: new object[] { "System", new DateTime(2026, 2, 18, 14, 23, 45, 745, DateTimeKind.Local).AddTicks(8488), true, null, null, null, null, 20 });

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedBy", "CreatedDate", "IsActive", "ModifiedBy", "ModifiedDate", "PostSchedulingSlaTypeId", "PreSchedulingSlaTypeId", "SchedulingWeight" },
                values: new object[] { "System", new DateTime(2026, 2, 18, 14, 23, 45, 745, DateTimeKind.Local).AddTicks(8490), true, null, null, null, null, 10 });

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedBy", "CreatedDate", "IsActive", "ModifiedBy", "ModifiedDate", "PostSchedulingSlaTypeId", "PreSchedulingSlaTypeId", "SchedulingWeight" },
                values: new object[] { "System", new DateTime(2026, 2, 18, 14, 23, 45, 745, DateTimeKind.Local).AddTicks(8493), true, null, null, null, null, 0 });

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "CreatedBy", "CreatedDate", "IsActive", "ModifiedBy", "ModifiedDate", "PostSchedulingSlaTypeId", "PreSchedulingSlaTypeId", "SchedulingWeight" },
                values: new object[] { "System", new DateTime(2026, 2, 18, 14, 23, 45, 745, DateTimeKind.Local).AddTicks(8572), true, null, null, null, null, 0 });

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "CreatedBy", "CreatedDate", "IsActive", "ModifiedBy", "ModifiedDate", "PostSchedulingSlaTypeId", "PreSchedulingSlaTypeId", "SchedulingWeight" },
                values: new object[] { "System", new DateTime(2026, 2, 18, 14, 23, 45, 745, DateTimeKind.Local).AddTicks(8575), true, null, null, null, null, 0 });

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "CreatedBy", "CreatedDate", "IsActive", "ModifiedBy", "ModifiedDate", "PostSchedulingSlaTypeId", "PreSchedulingSlaTypeId", "SchedulingWeight" },
                values: new object[] { "System", new DateTime(2026, 2, 18, 14, 23, 45, 745, DateTimeKind.Local).AddTicks(8578), true, null, null, null, null, 0 });

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "CreatedBy", "CreatedDate", "IsActive", "ModifiedBy", "ModifiedDate", "PostSchedulingSlaTypeId", "PreSchedulingSlaTypeId", "SchedulingWeight" },
                values: new object[] { "System", new DateTime(2026, 2, 18, 14, 23, 45, 745, DateTimeKind.Local).AddTicks(8581), true, null, null, null, null, 0 });

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "CreatedBy", "CreatedDate", "IsActive", "ModifiedBy", "ModifiedDate", "PostSchedulingSlaTypeId", "PreSchedulingSlaTypeId", "SchedulingWeight" },
                values: new object[] { "System", new DateTime(2026, 2, 18, 14, 23, 45, 745, DateTimeKind.Local).AddTicks(8583), true, null, null, null, null, 0 });

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "CreatedBy", "CreatedDate", "IsActive", "ModifiedBy", "ModifiedDate", "PostSchedulingSlaTypeId", "PreSchedulingSlaTypeId", "SchedulingWeight" },
                values: new object[] { "System", new DateTime(2026, 2, 18, 14, 23, 45, 745, DateTimeKind.Local).AddTicks(8586), true, null, null, null, null, 0 });

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "CreatedBy", "CreatedDate", "IsActive", "ModifiedBy", "ModifiedDate", "PostSchedulingSlaTypeId", "PreSchedulingSlaTypeId", "SchedulingWeight" },
                values: new object[] { "System", new DateTime(2026, 2, 18, 14, 23, 45, 745, DateTimeKind.Local).AddTicks(8589), true, null, null, null, null, 0 });

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "CreatedBy", "CreatedDate", "IsActive", "ModifiedBy", "ModifiedDate", "PostSchedulingSlaTypeId", "PreSchedulingSlaTypeId", "SchedulingWeight" },
                values: new object[] { "System", new DateTime(2026, 2, 18, 14, 23, 45, 745, DateTimeKind.Local).AddTicks(8591), true, null, null, null, null, 0 });

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "CreatedBy", "CreatedDate", "IsActive", "ModifiedBy", "ModifiedDate", "PostSchedulingSlaTypeId", "PreSchedulingSlaTypeId", "SchedulingWeight" },
                values: new object[] { "System", new DateTime(2026, 2, 18, 14, 23, 45, 745, DateTimeKind.Local).AddTicks(8593), true, null, null, null, null, 0 });

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "CreatedBy", "CreatedDate", "IsActive", "ModifiedBy", "ModifiedDate", "PostSchedulingSlaTypeId", "PreSchedulingSlaTypeId", "SchedulingWeight" },
                values: new object[] { "System", new DateTime(2026, 2, 18, 14, 23, 45, 745, DateTimeKind.Local).AddTicks(8596), true, null, null, null, null, 0 });

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "CreatedBy", "CreatedDate", "IsActive", "ModifiedBy", "ModifiedDate", "PostSchedulingSlaTypeId", "PreSchedulingSlaTypeId", "SchedulingWeight" },
                values: new object[] { "System", new DateTime(2026, 2, 18, 14, 23, 45, 745, DateTimeKind.Local).AddTicks(8599), true, null, null, null, null, 0 });

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "CreatedBy", "CreatedDate", "IsActive", "ModifiedBy", "ModifiedDate", "PostSchedulingSlaTypeId", "PreSchedulingSlaTypeId", "SchedulingWeight" },
                values: new object[] { "System", new DateTime(2026, 2, 18, 14, 23, 45, 745, DateTimeKind.Local).AddTicks(8601), true, null, null, null, null, 0 });

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "CreatedBy", "CreatedDate", "IsActive", "ModifiedBy", "ModifiedDate", "PostSchedulingSlaTypeId", "PreSchedulingSlaTypeId", "SchedulingWeight" },
                values: new object[] { "System", new DateTime(2026, 2, 18, 14, 23, 45, 745, DateTimeKind.Local).AddTicks(8603), true, null, null, null, null, 0 });

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "CreatedBy", "CreatedDate", "IsActive", "ModifiedBy", "ModifiedDate", "PostSchedulingSlaTypeId", "PreSchedulingSlaTypeId", "SchedulingWeight" },
                values: new object[] { "System", new DateTime(2026, 2, 18, 14, 23, 45, 745, DateTimeKind.Local).AddTicks(8605), true, null, null, null, null, 0 });

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "CreatedBy", "CreatedDate", "IsActive", "ModifiedBy", "ModifiedDate", "PostSchedulingSlaTypeId", "PreSchedulingSlaTypeId", "SchedulingWeight" },
                values: new object[] { "System", new DateTime(2026, 2, 18, 14, 23, 45, 745, DateTimeKind.Local).AddTicks(8608), true, null, null, null, null, 0 });

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "CreatedBy", "CreatedDate", "IsActive", "ModifiedBy", "ModifiedDate", "PostSchedulingSlaTypeId", "PreSchedulingSlaTypeId", "SchedulingWeight" },
                values: new object[] { "System", new DateTime(2026, 2, 18, 14, 23, 45, 745, DateTimeKind.Local).AddTicks(8610), true, null, null, null, null, 0 });

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "CreatedBy", "CreatedDate", "IsActive", "ModifiedBy", "ModifiedDate", "PostSchedulingSlaTypeId", "PreSchedulingSlaTypeId", "SchedulingWeight" },
                values: new object[] { "System", new DateTime(2026, 2, 18, 14, 23, 45, 745, DateTimeKind.Local).AddTicks(8613), true, null, null, null, null, 0 });

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "CreatedBy", "CreatedDate", "IsActive", "ModifiedBy", "ModifiedDate", "PostSchedulingSlaTypeId", "PreSchedulingSlaTypeId", "SchedulingWeight" },
                values: new object[] { "System", new DateTime(2026, 2, 18, 14, 23, 45, 745, DateTimeKind.Local).AddTicks(8615), true, null, null, null, null, 0 });

            migrationBuilder.InsertData(
                table: "Skills",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "All Skills" },
                    { 2, "Electrical" },
                    { 3, "Mechanical" },
                    { 4, "Plumbing" },
                    { 5, "Carpentry" }
                });

            migrationBuilder.InsertData(
                table: "areas",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "Common Area" },
                    { 2, "Restricted Area" },
                    { 3, "Public Space" }
                });

            migrationBuilder.InsertData(
                table: "auto_create_task_po_options",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "Not Enabled" },
                    { 2, "Enabled (Manual)" },
                    { 3, "Enabled (Automatic)" }
                });

            migrationBuilder.InsertData(
                table: "building_branches",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "Dubai Main" },
                    { 2, "London North" },
                    { 3, "New York East" }
                });

            migrationBuilder.InsertData(
                table: "building_clients",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "Global Corp" },
                    { 2, "Local Govt" },
                    { 3, "Private Owner" }
                });

            migrationBuilder.InsertData(
                table: "building_complexes",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "North Campus" },
                    { 2, "South Industrial Park" },
                    { 3, "City Center Plaza" }
                });

            migrationBuilder.InsertData(
                table: "building_types",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "Office" },
                    { 2, "Warehouse" },
                    { 3, "Retail" },
                    { 4, "Laboratory" }
                });

            migrationBuilder.InsertData(
                table: "calendars",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "Academic Calendar" },
                    { 2, "Standard Working Days" },
                    { 3, "24/7 Support" }
                });

            migrationBuilder.InsertData(
                table: "charge_period_types",
                columns: new[] { "Id", "IsActive", "Name" },
                values: new object[,]
                {
                    { 1, true, "Per Hour" },
                    { 2, true, "Per Day" },
                    { 3, true, "Per Month" },
                    { 4, true, "Per Year" }
                });

            migrationBuilder.InsertData(
                table: "contract_auto_despatch_options",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "Despatch Manually Only" },
                    { 2, "Auto Despatch" }
                });

            migrationBuilder.InsertData(
                table: "contract_cost_calc_types",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "Distribute from Task Estimates" },
                    { 2, "Fixed Cost" },
                    { 3, "Time and Materials" }
                });

            migrationBuilder.InsertData(
                table: "contract_gateway_options",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "Yes" },
                    { 2, "No" }
                });

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 1,
                columns: new[] { "ContractStatus", "CreatedBy", "CreatedDate", "Currency", "ExcludesPpmsFromSla", "FamilyTaskOverride", "Fax", "FinishDate", "FullPpmId", "Hours", "IgnoreDatesForContractStatus", "IsActive", "ModifiedBy", "ModifiedDate", "PrefixTaskIds", "ReviewDate", "SchedulableByDefault", "Skill360Id", "StartDate", "Sum", "Supervisors", "SupplierId", "TaskPrefix", "TaxCode", "TaxRate", "Telephone", "Type", "Web" },
                values: new object[] { null, null, new DateTime(2026, 2, 18, 14, 23, 45, 752, DateTimeKind.Local).AddTicks(8202), null, false, true, null, null, false, 0, false, true, null, null, false, null, false, null, null, 0m, null, null, null, null, 0m, null, null, null });

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 2,
                columns: new[] { "ContractStatus", "CreatedBy", "CreatedDate", "Currency", "ExcludesPpmsFromSla", "FamilyTaskOverride", "Fax", "FinishDate", "FullPpmId", "Hours", "IgnoreDatesForContractStatus", "IsActive", "ModifiedBy", "ModifiedDate", "PrefixTaskIds", "ReviewDate", "SchedulableByDefault", "Skill360Id", "StartDate", "Sum", "Supervisors", "SupplierId", "TaskPrefix", "TaxCode", "TaxRate", "Telephone", "Type", "Web" },
                values: new object[] { null, null, new DateTime(2026, 2, 18, 14, 23, 45, 752, DateTimeKind.Local).AddTicks(9391), null, false, true, null, null, false, 0, false, true, null, null, false, null, false, null, null, 0m, null, null, null, null, 0m, null, null, null });

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 3,
                columns: new[] { "ContractStatus", "CreatedBy", "CreatedDate", "Currency", "ExcludesPpmsFromSla", "FamilyTaskOverride", "Fax", "FinishDate", "FullPpmId", "Hours", "IgnoreDatesForContractStatus", "IsActive", "ModifiedBy", "ModifiedDate", "PrefixTaskIds", "ReviewDate", "SchedulableByDefault", "Skill360Id", "StartDate", "Sum", "Supervisors", "SupplierId", "TaskPrefix", "TaxCode", "TaxRate", "Telephone", "Type", "Web" },
                values: new object[] { null, null, new DateTime(2026, 2, 18, 14, 23, 45, 752, DateTimeKind.Local).AddTicks(9407), null, false, true, null, null, false, 0, false, true, null, null, false, null, false, null, null, 0m, null, null, null, null, 0m, null, null, null });

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 4,
                columns: new[] { "ContractStatus", "CreatedBy", "CreatedDate", "Currency", "ExcludesPpmsFromSla", "FamilyTaskOverride", "Fax", "FinishDate", "FullPpmId", "Hours", "IgnoreDatesForContractStatus", "IsActive", "ModifiedBy", "ModifiedDate", "PrefixTaskIds", "ReviewDate", "SchedulableByDefault", "Skill360Id", "StartDate", "Sum", "Supervisors", "SupplierId", "TaskPrefix", "TaxCode", "TaxRate", "Telephone", "Type", "Web" },
                values: new object[] { null, null, new DateTime(2026, 2, 18, 14, 23, 45, 752, DateTimeKind.Local).AddTicks(9415), null, false, true, null, null, false, 0, false, true, null, null, false, null, false, null, null, 0m, null, null, null, null, 0m, null, null, null });

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 5,
                columns: new[] { "ContractStatus", "CreatedBy", "CreatedDate", "Currency", "ExcludesPpmsFromSla", "FamilyTaskOverride", "Fax", "FinishDate", "FullPpmId", "Hours", "IgnoreDatesForContractStatus", "IsActive", "ModifiedBy", "ModifiedDate", "PrefixTaskIds", "ReviewDate", "SchedulableByDefault", "Skill360Id", "StartDate", "Sum", "Supervisors", "SupplierId", "TaskPrefix", "TaxCode", "TaxRate", "Telephone", "Type", "Web" },
                values: new object[] { null, null, new DateTime(2026, 2, 18, 14, 23, 45, 752, DateTimeKind.Local).AddTicks(9421), null, false, true, null, null, false, 0, false, true, null, null, false, null, false, null, null, 0m, null, null, null, null, 0m, null, null, null });

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 6,
                columns: new[] { "ContractStatus", "CreatedBy", "CreatedDate", "Currency", "ExcludesPpmsFromSla", "FamilyTaskOverride", "Fax", "FinishDate", "FullPpmId", "Hours", "IgnoreDatesForContractStatus", "IsActive", "ModifiedBy", "ModifiedDate", "PrefixTaskIds", "ReviewDate", "SchedulableByDefault", "Skill360Id", "StartDate", "Sum", "Supervisors", "SupplierId", "TaskPrefix", "TaxCode", "TaxRate", "Telephone", "Type", "Web" },
                values: new object[] { null, null, new DateTime(2026, 2, 18, 14, 23, 45, 752, DateTimeKind.Local).AddTicks(9429), null, false, true, null, null, false, 0, false, true, null, null, false, null, false, null, null, 0m, null, null, null, null, 0m, null, null, null });

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 7,
                columns: new[] { "ContractStatus", "CreatedBy", "CreatedDate", "Currency", "ExcludesPpmsFromSla", "FamilyTaskOverride", "Fax", "FinishDate", "FullPpmId", "Hours", "IgnoreDatesForContractStatus", "IsActive", "ModifiedBy", "ModifiedDate", "PrefixTaskIds", "ReviewDate", "SchedulableByDefault", "Skill360Id", "StartDate", "Sum", "Supervisors", "SupplierId", "TaskPrefix", "TaxCode", "TaxRate", "Telephone", "Type", "Web" },
                values: new object[] { null, null, new DateTime(2026, 2, 18, 14, 23, 45, 752, DateTimeKind.Local).AddTicks(9435), null, false, true, null, null, false, 0, false, true, null, null, false, null, false, null, null, 0m, null, null, null, null, 0m, null, null, null });

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 8,
                columns: new[] { "ContractStatus", "CreatedBy", "CreatedDate", "Currency", "ExcludesPpmsFromSla", "FamilyTaskOverride", "Fax", "FinishDate", "FullPpmId", "Hours", "IgnoreDatesForContractStatus", "IsActive", "ModifiedBy", "ModifiedDate", "PrefixTaskIds", "ReviewDate", "SchedulableByDefault", "Skill360Id", "StartDate", "Sum", "Supervisors", "SupplierId", "TaskPrefix", "TaxCode", "TaxRate", "Telephone", "Type", "Web" },
                values: new object[] { null, null, new DateTime(2026, 2, 18, 14, 23, 45, 752, DateTimeKind.Local).AddTicks(9442), null, false, true, null, null, false, 0, false, true, null, null, false, null, false, null, null, 0m, null, null, null, null, 0m, null, null, null });

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 9,
                columns: new[] { "ContractStatus", "CreatedBy", "CreatedDate", "Currency", "ExcludesPpmsFromSla", "FamilyTaskOverride", "Fax", "FinishDate", "FullPpmId", "Hours", "IgnoreDatesForContractStatus", "IsActive", "ModifiedBy", "ModifiedDate", "PrefixTaskIds", "ReviewDate", "SchedulableByDefault", "Skill360Id", "StartDate", "Sum", "Supervisors", "SupplierId", "TaskPrefix", "TaxCode", "TaxRate", "Telephone", "Type", "Web" },
                values: new object[] { null, null, new DateTime(2026, 2, 18, 14, 23, 45, 752, DateTimeKind.Local).AddTicks(9449), null, false, true, null, null, false, 0, false, true, null, null, false, null, false, null, null, 0m, null, null, null, null, 0m, null, null, null });

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 10,
                columns: new[] { "ContractStatus", "CreatedBy", "CreatedDate", "Currency", "ExcludesPpmsFromSla", "FamilyTaskOverride", "Fax", "FinishDate", "FullPpmId", "Hours", "IgnoreDatesForContractStatus", "IsActive", "ModifiedBy", "ModifiedDate", "PrefixTaskIds", "ReviewDate", "SchedulableByDefault", "Skill360Id", "StartDate", "Sum", "Supervisors", "SupplierId", "TaskPrefix", "TaxCode", "TaxRate", "Telephone", "Type", "Web" },
                values: new object[] { null, null, new DateTime(2026, 2, 18, 14, 23, 45, 752, DateTimeKind.Local).AddTicks(9467), null, false, true, null, null, false, 0, false, true, null, null, false, null, false, null, null, 0m, null, null, null, null, 0m, null, null, null });

            migrationBuilder.InsertData(
                table: "floors",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "Basement" },
                    { 2, "Ground Floor" },
                    { 3, "First Floor" },
                    { 4, "Second Floor" }
                });

            migrationBuilder.InsertData(
                table: "location_conditions",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "Excelent" },
                    { 2, "Good" },
                    { 3, "Fair" },
                    { 4, "Poor" }
                });

            migrationBuilder.InsertData(
                table: "location_types",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "Office" },
                    { 2, "Laboratory" },
                    { 3, "Classroom" },
                    { 4, "Warehouse" }
                });

            migrationBuilder.InsertData(
                table: "locational_status",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "In Use" },
                    { 2, "Out of Service" },
                    { 3, "Under Maintenance" }
                });

            migrationBuilder.InsertData(
                table: "months_of_year",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "January" },
                    { 2, "February" },
                    { 3, "March" },
                    { 4, "April" },
                    { 5, "May" },
                    { 6, "June" },
                    { 7, "July" },
                    { 8, "August" },
                    { 9, "September" },
                    { 10, "October" },
                    { 11, "November" },
                    { 12, "December" }
                });

            migrationBuilder.InsertData(
                table: "ppm_issue_templates",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "Standard Template" },
                    { 2, "Safety Check Template" }
                });

            migrationBuilder.InsertData(
                table: "sla_types",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "Standard SLA" },
                    { 2, "Emergency SLA" },
                    { 3, "Planned SLA" },
                    { 4, "Contract SLA" }
                });

            migrationBuilder.InsertData(
                table: "sor_approval_sources",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "All Sources" },
                    { 2, "Internal Only" },
                    { 3, "External Only" },
                    { 4, "Selected Source Only" }
                });

            migrationBuilder.InsertData(
                table: "space_functions",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "Educational" },
                    { 2, "Administrative" },
                    { 3, "Storage" }
                });

            migrationBuilder.InsertData(
                table: "task_event_matrices",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "Standard Matrix" },
                    { 2, "Strict Matrix" }
                });

            migrationBuilder.InsertData(
                table: "time_zone_lookups",
                columns: new[] { "Id", "Name", "Offset" },
                values: new object[,]
                {
                    { 1, "GST - (GMT+4) Gulf Standard Time", "+04:00" },
                    { 2, "GMT - Greenwich Mean Time", "+00:00" },
                    { 3, "EST - Eastern Standard Time", "-05:00" }
                });

            migrationBuilder.InsertData(
                table: "week_days",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "Monday" },
                    { 2, "Tuesday" },
                    { 3, "Wednesday" },
                    { 4, "Thursday" },
                    { 5, "Friday" },
                    { 6, "Saturday" },
                    { 7, "Sunday" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Priorities_PostSchedulingSlaTypeId",
                table: "Priorities",
                column: "PostSchedulingSlaTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Priorities_PreSchedulingSlaTypeId",
                table: "Priorities",
                column: "PreSchedulingSlaTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_contracts_SupplierId",
                schema: "dbo",
                table: "contracts",
                column: "SupplierId");

            migrationBuilder.CreateIndex(
                name: "IX_building_details_BuildingId",
                table: "building_details",
                column: "BuildingId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_building_general_BuildingId",
                table: "building_general",
                column: "BuildingId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_building_geographic_BuildingId",
                table: "building_geographic",
                column: "BuildingId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_building_notes_BuildingId",
                table: "building_notes",
                column: "BuildingId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_building_other_BuildingId",
                table: "building_other",
                column: "BuildingId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_contract_contract_hours_ContractId",
                table: "contract_contract_hours",
                column: "ContractId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_contract_options_AutoDespatchAppointmentsId",
                table: "contract_options",
                column: "AutoDespatchAppointmentsId");

            migrationBuilder.CreateIndex(
                name: "IX_contract_options_AutoSendTasksToGatewayId",
                table: "contract_options",
                column: "AutoSendTasksToGatewayId");

            migrationBuilder.CreateIndex(
                name: "IX_contract_options_ContractId",
                table: "contract_options",
                column: "ContractId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_contract_options_DefaultCostCalculationTypeId",
                table: "contract_options",
                column: "DefaultCostCalculationTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_contract_options_DefaultLevelOfCompletionId",
                table: "contract_options",
                column: "DefaultLevelOfCompletionId");

            migrationBuilder.CreateIndex(
                name: "IX_contract_options_FirstDayOfWeekId",
                table: "contract_options",
                column: "FirstDayOfWeekId");

            migrationBuilder.CreateIndex(
                name: "IX_contract_options_FirstMonthOfYearId",
                table: "contract_options",
                column: "FirstMonthOfYearId");

            migrationBuilder.CreateIndex(
                name: "IX_contract_options_PpmIssueTemplateId",
                table: "contract_options",
                column: "PpmIssueTemplateId");

            migrationBuilder.CreateIndex(
                name: "IX_contract_options_TaskEventMatrixId",
                table: "contract_options",
                column: "TaskEventMatrixId");

            migrationBuilder.CreateIndex(
                name: "IX_contract_payment_mechanism_ContractId",
                table: "contract_payment_mechanism",
                column: "ContractId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_contract_payment_mechanism_ServicePaymentId",
                table: "contract_payment_mechanism",
                column: "ServicePaymentId");

            migrationBuilder.CreateIndex(
                name: "IX_contract_purchasing_AutoCreateTaskWorkOrderPOsId",
                table: "contract_purchasing",
                column: "AutoCreateTaskWorkOrderPOsId");

            migrationBuilder.CreateIndex(
                name: "IX_contract_purchasing_ContractId",
                table: "contract_purchasing",
                column: "ContractId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_contract_purchasing_SORApprovalSourceId",
                table: "contract_purchasing",
                column: "SORApprovalSourceId");

            migrationBuilder.CreateIndex(
                name: "IX_location_general_AreaId",
                table: "location_general",
                column: "AreaId");

            migrationBuilder.CreateIndex(
                name: "IX_location_general_BuildingId",
                table: "location_general",
                column: "BuildingId");

            migrationBuilder.CreateIndex(
                name: "IX_location_general_CalendarId",
                table: "location_general",
                column: "CalendarId");

            migrationBuilder.CreateIndex(
                name: "IX_location_general_ConditionId",
                table: "location_general",
                column: "ConditionId");

            migrationBuilder.CreateIndex(
                name: "IX_location_general_FloorId",
                table: "location_general",
                column: "FloorId");

            migrationBuilder.CreateIndex(
                name: "IX_location_general_LocationalStatusId",
                table: "location_general",
                column: "LocationalStatusId");

            migrationBuilder.CreateIndex(
                name: "IX_location_general_LocationId",
                table: "location_general",
                column: "LocationId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_location_general_LocationTypeId",
                table: "location_general",
                column: "LocationTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_location_general_SpaceFunctionId",
                table: "location_general",
                column: "SpaceFunctionId");

            migrationBuilder.CreateIndex(
                name: "IX_location_notes_LocationId",
                table: "location_notes",
                column: "LocationId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_location_other_CostCentreId",
                table: "location_other",
                column: "CostCentreId");

            migrationBuilder.CreateIndex(
                name: "IX_location_other_LocationId",
                table: "location_other",
                column: "LocationId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_location_other_PerId",
                table: "location_other",
                column: "PerId");

            migrationBuilder.AddForeignKey(
                name: "FK_company_addresses_companies_CompanyID",
                table: "company_addresses",
                column: "CompanyID",
                principalTable: "companies",
                principalColumn: "CompanyID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_company_financials_companies_CompanyID",
                table: "company_financials",
                column: "CompanyID",
                principalTable: "companies",
                principalColumn: "CompanyID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_contracts_companies_SupplierId",
                schema: "dbo",
                table: "contracts",
                column: "SupplierId",
                principalTable: "companies",
                principalColumn: "CompanyID");

            migrationBuilder.AddForeignKey(
                name: "FK_Priorities_sla_types_PostSchedulingSlaTypeId",
                table: "Priorities",
                column: "PostSchedulingSlaTypeId",
                principalTable: "sla_types",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Priorities_sla_types_PreSchedulingSlaTypeId",
                table: "Priorities",
                column: "PreSchedulingSlaTypeId",
                principalTable: "sla_types",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_WorkOrders_contracts_ContractId",
                table: "WorkOrders",
                column: "ContractId",
                principalSchema: "dbo",
                principalTable: "contracts",
                principalColumn: "ContractId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_company_addresses_companies_CompanyID",
                table: "company_addresses");

            migrationBuilder.DropForeignKey(
                name: "FK_company_financials_companies_CompanyID",
                table: "company_financials");

            migrationBuilder.DropForeignKey(
                name: "FK_contracts_companies_SupplierId",
                schema: "dbo",
                table: "contracts");

            migrationBuilder.DropForeignKey(
                name: "FK_Priorities_sla_types_PostSchedulingSlaTypeId",
                table: "Priorities");

            migrationBuilder.DropForeignKey(
                name: "FK_Priorities_sla_types_PreSchedulingSlaTypeId",
                table: "Priorities");

            migrationBuilder.DropForeignKey(
                name: "FK_WorkOrders_contracts_ContractId",
                table: "WorkOrders");

            migrationBuilder.DropTable(
                name: "building_branches");

            migrationBuilder.DropTable(
                name: "building_clients");

            migrationBuilder.DropTable(
                name: "building_complexes");

            migrationBuilder.DropTable(
                name: "building_details");

            migrationBuilder.DropTable(
                name: "building_general");

            migrationBuilder.DropTable(
                name: "building_geographic");

            migrationBuilder.DropTable(
                name: "building_notes");

            migrationBuilder.DropTable(
                name: "building_other");

            migrationBuilder.DropTable(
                name: "building_types");

            migrationBuilder.DropTable(
                name: "company_insurances");

            migrationBuilder.DropTable(
                name: "contract_contract_hours");

            migrationBuilder.DropTable(
                name: "contract_options");

            migrationBuilder.DropTable(
                name: "contract_payment_mechanism");

            migrationBuilder.DropTable(
                name: "contract_purchasing");

            migrationBuilder.DropTable(
                name: "location_general");

            migrationBuilder.DropTable(
                name: "location_notes");

            migrationBuilder.DropTable(
                name: "location_other");

            migrationBuilder.DropTable(
                name: "Skills");

            migrationBuilder.DropTable(
                name: "sla_types");

            migrationBuilder.DropTable(
                name: "time_zone_lookups");

            migrationBuilder.DropTable(
                name: "user_accounts");

            migrationBuilder.DropTable(
                name: "contract_auto_despatch_options");

            migrationBuilder.DropTable(
                name: "contract_cost_calc_types");

            migrationBuilder.DropTable(
                name: "contract_gateway_options");

            migrationBuilder.DropTable(
                name: "months_of_year");

            migrationBuilder.DropTable(
                name: "ppm_issue_templates");

            migrationBuilder.DropTable(
                name: "task_event_matrices");

            migrationBuilder.DropTable(
                name: "week_days");

            migrationBuilder.DropTable(
                name: "service_payment_types");

            migrationBuilder.DropTable(
                name: "auto_create_task_po_options");

            migrationBuilder.DropTable(
                name: "sor_approval_sources");

            migrationBuilder.DropTable(
                name: "areas");

            migrationBuilder.DropTable(
                name: "calendars");

            migrationBuilder.DropTable(
                name: "floors");

            migrationBuilder.DropTable(
                name: "location_conditions");

            migrationBuilder.DropTable(
                name: "location_types");

            migrationBuilder.DropTable(
                name: "locational_status");

            migrationBuilder.DropTable(
                name: "space_functions");

            migrationBuilder.DropTable(
                name: "charge_period_types");

            migrationBuilder.DropIndex(
                name: "IX_Priorities_PostSchedulingSlaTypeId",
                table: "Priorities");

            migrationBuilder.DropIndex(
                name: "IX_Priorities_PreSchedulingSlaTypeId",
                table: "Priorities");

            migrationBuilder.DropPrimaryKey(
                name: "PK_countries",
                table: "countries");

            migrationBuilder.DropPrimaryKey(
                name: "PK_companies",
                table: "companies");

            migrationBuilder.DropPrimaryKey(
                name: "PK_contracts",
                schema: "dbo",
                table: "contracts");

            migrationBuilder.DropIndex(
                name: "IX_contracts_SupplierId",
                schema: "dbo",
                table: "contracts");

            migrationBuilder.DropPrimaryKey(
                name: "PK_company_financials",
                table: "company_financials");

            migrationBuilder.DropPrimaryKey(
                name: "PK_company_addresses",
                table: "company_addresses");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "Priorities");

            migrationBuilder.DropColumn(
                name: "CreatedDate",
                table: "Priorities");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "Priorities");

            migrationBuilder.DropColumn(
                name: "ModifiedBy",
                table: "Priorities");

            migrationBuilder.DropColumn(
                name: "ModifiedDate",
                table: "Priorities");

            migrationBuilder.DropColumn(
                name: "PostSchedulingSlaTypeId",
                table: "Priorities");

            migrationBuilder.DropColumn(
                name: "PreSchedulingSlaTypeId",
                table: "Priorities");

            migrationBuilder.DropColumn(
                name: "SchedulingWeight",
                table: "Priorities");

            migrationBuilder.DropColumn(
                name: "CreatedDate",
                table: "Buildings");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "Buildings");

            migrationBuilder.DropColumn(
                name: "ModifiedDate",
                table: "Buildings");

            migrationBuilder.DropColumn(
                name: "ContractStatus",
                schema: "dbo",
                table: "contracts");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "dbo",
                table: "contracts");

            migrationBuilder.DropColumn(
                name: "CreatedDate",
                schema: "dbo",
                table: "contracts");

            migrationBuilder.DropColumn(
                name: "Currency",
                schema: "dbo",
                table: "contracts");

            migrationBuilder.DropColumn(
                name: "ExcludesPpmsFromSla",
                schema: "dbo",
                table: "contracts");

            migrationBuilder.DropColumn(
                name: "FamilyTaskOverride",
                schema: "dbo",
                table: "contracts");

            migrationBuilder.DropColumn(
                name: "Fax",
                schema: "dbo",
                table: "contracts");

            migrationBuilder.DropColumn(
                name: "FinishDate",
                schema: "dbo",
                table: "contracts");

            migrationBuilder.DropColumn(
                name: "FullPpmId",
                schema: "dbo",
                table: "contracts");

            migrationBuilder.DropColumn(
                name: "Hours",
                schema: "dbo",
                table: "contracts");

            migrationBuilder.DropColumn(
                name: "IgnoreDatesForContractStatus",
                schema: "dbo",
                table: "contracts");

            migrationBuilder.DropColumn(
                name: "IsActive",
                schema: "dbo",
                table: "contracts");

            migrationBuilder.DropColumn(
                name: "ModifiedBy",
                schema: "dbo",
                table: "contracts");

            migrationBuilder.DropColumn(
                name: "ModifiedDate",
                schema: "dbo",
                table: "contracts");

            migrationBuilder.DropColumn(
                name: "PrefixTaskIds",
                schema: "dbo",
                table: "contracts");

            migrationBuilder.DropColumn(
                name: "ReviewDate",
                schema: "dbo",
                table: "contracts");

            migrationBuilder.DropColumn(
                name: "SchedulableByDefault",
                schema: "dbo",
                table: "contracts");

            migrationBuilder.DropColumn(
                name: "Skill360Id",
                schema: "dbo",
                table: "contracts");

            migrationBuilder.DropColumn(
                name: "StartDate",
                schema: "dbo",
                table: "contracts");

            migrationBuilder.DropColumn(
                name: "Sum",
                schema: "dbo",
                table: "contracts");

            migrationBuilder.DropColumn(
                name: "Supervisors",
                schema: "dbo",
                table: "contracts");

            migrationBuilder.DropColumn(
                name: "SupplierId",
                schema: "dbo",
                table: "contracts");

            migrationBuilder.DropColumn(
                name: "TaskPrefix",
                schema: "dbo",
                table: "contracts");

            migrationBuilder.DropColumn(
                name: "TaxCode",
                schema: "dbo",
                table: "contracts");

            migrationBuilder.DropColumn(
                name: "TaxRate",
                schema: "dbo",
                table: "contracts");

            migrationBuilder.DropColumn(
                name: "Telephone",
                schema: "dbo",
                table: "contracts");

            migrationBuilder.DropColumn(
                name: "Type",
                schema: "dbo",
                table: "contracts");

            migrationBuilder.DropColumn(
                name: "Web",
                schema: "dbo",
                table: "contracts");

            migrationBuilder.RenameTable(
                name: "countries",
                newName: "Countries");

            migrationBuilder.RenameTable(
                name: "companies",
                newName: "Companies");

            migrationBuilder.RenameTable(
                name: "contracts",
                schema: "dbo",
                newName: "Contracts");

            migrationBuilder.RenameTable(
                name: "company_financials",
                newName: "CompanyFinancials");

            migrationBuilder.RenameTable(
                name: "company_addresses",
                newName: "CompanyAddresses");

            migrationBuilder.RenameColumn(
                name: "Name",
                table: "Priorities",
                newName: "Description");

            migrationBuilder.RenameColumn(
                name: "ContractId",
                table: "Contracts",
                newName: "Id");

            migrationBuilder.RenameIndex(
                name: "IX_company_addresses_CompanyID",
                table: "CompanyAddresses",
                newName: "IX_CompanyAddresses_CompanyID");

            migrationBuilder.AddColumn<string>(
                name: "Address",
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

            migrationBuilder.AlterColumn<string>(
                name: "Title",
                table: "Contracts",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(255)",
                oldMaxLength: 255);

            migrationBuilder.AlterColumn<string>(
                name: "Reference",
                table: "Contracts",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AddPrimaryKey(
                name: "PK_Countries",
                table: "Countries",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Companies",
                table: "Companies",
                column: "CompanyID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Contracts",
                table: "Contracts",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_CompanyFinancials",
                table: "CompanyFinancials",
                column: "CompanyID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_CompanyAddresses",
                table: "CompanyAddresses",
                column: "AddressID");

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Address", "Country", "PostCode" },
                values: new object[] { "123 University Ave", "USA", "12345" });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Address", "Country", "PostCode" },
                values: new object[] { "456 Science Park", "USA", "67890" });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Address", "Country", "PostCode" },
                values: new object[] { "789 Business Rd", "USA", "13579" });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Address", "Country", "PostCode" },
                values: new object[] { null, null, null });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Address", "Country", "PostCode" },
                values: new object[] { null, null, null });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Address", "Country", "PostCode" },
                values: new object[] { null, null, null });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "Address", "Country", "PostCode" },
                values: new object[] { null, null, null });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "Address", "Country", "PostCode" },
                values: new object[] { null, null, null });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "Address", "Country", "PostCode" },
                values: new object[] { null, null, null });

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "Address", "Country", "PostCode" },
                values: new object[] { null, null, null });

            migrationBuilder.AddForeignKey(
                name: "FK_CompanyAddresses_Companies_CompanyID",
                table: "CompanyAddresses",
                column: "CompanyID",
                principalTable: "Companies",
                principalColumn: "CompanyID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_CompanyFinancials_Companies_CompanyID",
                table: "CompanyFinancials",
                column: "CompanyID",
                principalTable: "Companies",
                principalColumn: "CompanyID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_WorkOrders_Contracts_ContractId",
                table: "WorkOrders",
                column: "ContractId",
                principalTable: "Contracts",
                principalColumn: "Id");
        }
    }
}
