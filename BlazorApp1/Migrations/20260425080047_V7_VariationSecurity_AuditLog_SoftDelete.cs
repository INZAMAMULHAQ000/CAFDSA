using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BlazorApp1.Migrations
{
    /// <inheritdoc />
    public partial class V7_VariationSecurity_AuditLog_SoftDelete : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // ── V7: Soft Delete columns on WorkOrders ──────────────────────────
            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "WorkOrders",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAt",
                table: "WorkOrders",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DeletedByUserId",
                table: "WorkOrders",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_WorkOrders_DeletedByUserId",
                table: "WorkOrders",
                column: "DeletedByUserId");

            migrationBuilder.AddForeignKey(
                name: "FK_WorkOrders_user_accounts_DeletedByUserId",
                table: "WorkOrders",
                column: "DeletedByUserId",
                principalTable: "user_accounts",
                principalColumn: "UserID",
                onDelete: ReferentialAction.Restrict);

            // ── V7: Variation Audit Log table ──────────────────────────────────
            migrationBuilder.CreateTable(
                name: "variation_audit_logs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    VariationWorkOrderId = table.Column<int>(type: "int", nullable: false),
                    Action = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: true),
                    UserName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Timestamp = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FieldName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    OldValue = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NewValue = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_variation_audit_logs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_variation_audit_logs_WorkOrders_VariationWorkOrderId",
                        column: x => x.VariationWorkOrderId,
                        principalTable: "WorkOrders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_variation_audit_logs_user_accounts_UserId",
                        column: x => x.UserId,
                        principalTable: "user_accounts",
                        principalColumn: "UserID",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateIndex(
                name: "IX_variation_audit_logs_VariationWorkOrderId",
                table: "variation_audit_logs",
                column: "VariationWorkOrderId");

            migrationBuilder.CreateIndex(
                name: "IX_variation_audit_logs_Timestamp",
                table: "variation_audit_logs",
                column: "Timestamp");

            migrationBuilder.CreateIndex(
                name: "IX_variation_audit_logs_UserId",
                table: "variation_audit_logs",
                column: "UserId");
            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 25, 12, 0, 46, 120, DateTimeKind.Local).AddTicks(7244));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 25, 12, 0, 46, 120, DateTimeKind.Local).AddTicks(9259));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 25, 12, 0, 46, 120, DateTimeKind.Local).AddTicks(9266));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 25, 12, 0, 46, 120, DateTimeKind.Local).AddTicks(9267));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 25, 12, 0, 46, 120, DateTimeKind.Local).AddTicks(9282));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 25, 12, 0, 46, 120, DateTimeKind.Local).AddTicks(9283));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 25, 12, 0, 46, 120, DateTimeKind.Local).AddTicks(9284));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 8,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 25, 12, 0, 46, 120, DateTimeKind.Local).AddTicks(9285));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 9,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 25, 12, 0, 46, 120, DateTimeKind.Local).AddTicks(9286));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 10,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 25, 12, 0, 46, 120, DateTimeKind.Local).AddTicks(9287));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 25, 12, 0, 46, 118, DateTimeKind.Local).AddTicks(7369));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 25, 12, 0, 46, 119, DateTimeKind.Local).AddTicks(7848));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 25, 12, 0, 46, 119, DateTimeKind.Local).AddTicks(7859));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 25, 12, 0, 46, 119, DateTimeKind.Local).AddTicks(7860));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 25, 12, 0, 46, 122, DateTimeKind.Local).AddTicks(7665));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 25, 12, 0, 46, 122, DateTimeKind.Local).AddTicks(9017));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 25, 12, 0, 46, 122, DateTimeKind.Local).AddTicks(9022));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 25, 12, 0, 46, 122, DateTimeKind.Local).AddTicks(9024));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 25, 12, 0, 46, 122, DateTimeKind.Local).AddTicks(9027));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 6,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 25, 12, 0, 46, 122, DateTimeKind.Local).AddTicks(9029));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 7,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 25, 12, 0, 46, 122, DateTimeKind.Local).AddTicks(9031));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 8,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 25, 12, 0, 46, 122, DateTimeKind.Local).AddTicks(9033));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 9,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 25, 12, 0, 46, 122, DateTimeKind.Local).AddTicks(9035));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 10,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 25, 12, 0, 46, 122, DateTimeKind.Local).AddTicks(9042));

            migrationBuilder.UpdateData(
                table: "floors",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 25, 8, 0, 46, 128, DateTimeKind.Utc).AddTicks(6558));

            migrationBuilder.UpdateData(
                table: "floors",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 25, 8, 0, 46, 128, DateTimeKind.Utc).AddTicks(7279));

            migrationBuilder.UpdateData(
                table: "floors",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 25, 8, 0, 46, 128, DateTimeKind.Utc).AddTicks(7282));

            migrationBuilder.UpdateData(
                table: "floors",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 25, 8, 0, 46, 128, DateTimeKind.Utc).AddTicks(7283));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // ── V7 rollback ────────────────────────────────────────────────────
            migrationBuilder.DropTable(name: "variation_audit_logs");

            migrationBuilder.DropForeignKey(
                name: "FK_WorkOrders_user_accounts_DeletedByUserId",
                table: "WorkOrders");

            migrationBuilder.DropIndex(
                name: "IX_WorkOrders_DeletedByUserId",
                table: "WorkOrders");

            migrationBuilder.DropColumn(name: "IsDeleted",       table: "WorkOrders");
            migrationBuilder.DropColumn(name: "DeletedAt",       table: "WorkOrders");
            migrationBuilder.DropColumn(name: "DeletedByUserId", table: "WorkOrders");
            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 24, 16, 48, 30, 308, DateTimeKind.Local).AddTicks(3744));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 24, 16, 48, 30, 308, DateTimeKind.Local).AddTicks(4948));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 24, 16, 48, 30, 308, DateTimeKind.Local).AddTicks(4955));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 24, 16, 48, 30, 308, DateTimeKind.Local).AddTicks(4975));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 24, 16, 48, 30, 308, DateTimeKind.Local).AddTicks(4978));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 24, 16, 48, 30, 308, DateTimeKind.Local).AddTicks(4979));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 24, 16, 48, 30, 308, DateTimeKind.Local).AddTicks(4981));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 8,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 24, 16, 48, 30, 308, DateTimeKind.Local).AddTicks(4983));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 9,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 24, 16, 48, 30, 308, DateTimeKind.Local).AddTicks(4984));

            migrationBuilder.UpdateData(
                table: "Buildings",
                keyColumn: "Id",
                keyValue: 10,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 24, 16, 48, 30, 308, DateTimeKind.Local).AddTicks(4986));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 24, 16, 48, 30, 305, DateTimeKind.Local).AddTicks(6887));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 24, 16, 48, 30, 307, DateTimeKind.Local).AddTicks(979));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 24, 16, 48, 30, 307, DateTimeKind.Local).AddTicks(993));

            migrationBuilder.UpdateData(
                table: "Priorities",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 24, 16, 48, 30, 307, DateTimeKind.Local).AddTicks(996));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 24, 16, 48, 30, 310, DateTimeKind.Local).AddTicks(8695));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 24, 16, 48, 30, 310, DateTimeKind.Local).AddTicks(9013));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 24, 16, 48, 30, 310, DateTimeKind.Local).AddTicks(9021));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 24, 16, 48, 30, 310, DateTimeKind.Local).AddTicks(9025));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 24, 16, 48, 30, 310, DateTimeKind.Local).AddTicks(9029));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 6,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 24, 16, 48, 30, 310, DateTimeKind.Local).AddTicks(9033));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 7,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 24, 16, 48, 30, 310, DateTimeKind.Local).AddTicks(9037));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 8,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 24, 16, 48, 30, 310, DateTimeKind.Local).AddTicks(9050));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 9,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 24, 16, 48, 30, 310, DateTimeKind.Local).AddTicks(9055));

            migrationBuilder.UpdateData(
                schema: "dbo",
                table: "contracts",
                keyColumn: "ContractId",
                keyValue: 10,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 24, 16, 48, 30, 310, DateTimeKind.Local).AddTicks(9066));

            migrationBuilder.UpdateData(
                table: "floors",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 24, 12, 48, 30, 321, DateTimeKind.Utc).AddTicks(2838));

            migrationBuilder.UpdateData(
                table: "floors",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 24, 12, 48, 30, 321, DateTimeKind.Utc).AddTicks(3803));

            migrationBuilder.UpdateData(
                table: "floors",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 24, 12, 48, 30, 321, DateTimeKind.Utc).AddTicks(3806));

            migrationBuilder.UpdateData(
                table: "floors",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2026, 4, 24, 12, 48, 30, 321, DateTimeKind.Utc).AddTicks(3808));
        }
    }
}
