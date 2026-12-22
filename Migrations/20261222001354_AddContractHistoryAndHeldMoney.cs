using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace NhaTroManagement.Migrations
{
    /// <inheritdoc />
    public partial class AddContractHistoryAndHeldMoney : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "AdvanceBalance",
                table: "Contracts",
                newName: "AdvanceAmount");

            migrationBuilder.CreateTable(
                name: "ContractChanges",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ContractId = table.Column<int>(type: "integer", nullable: false),
                    Type = table.Column<int>(type: "integer", nullable: false),
                    OldEndDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    NewEndDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    OldRentPrice = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    NewRentPrice = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    RentEffectiveDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    OldDepositAmount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    NewDepositAmount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    Note = table.Column<string>(type: "text", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContractChanges", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ContractChanges_Contracts_ContractId",
                        column: x => x.ContractId,
                        principalTable: "Contracts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ContractOccupants",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ContractId = table.Column<int>(type: "integer", nullable: false),
                    TenantId = table.Column<int>(type: "integer", nullable: false),
                    MoveInDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    MoveOutDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContractOccupants", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ContractOccupants_Contracts_ContractId",
                        column: x => x.ContractId,
                        principalTable: "Contracts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ContractOccupants_Tenants_TenantId",
                        column: x => x.TenantId,
                        principalTable: "Tenants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "HeldMoneyEntries",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ContractId = table.Column<int>(type: "integer", nullable: false),
                    Fund = table.Column<int>(type: "integer", nullable: false),
                    Kind = table.Column<int>(type: "integer", nullable: false),
                    Amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    Date = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    Method = table.Column<int>(type: "integer", nullable: true),
                    TransactionCode = table.Column<string>(type: "text", nullable: true),
                    Note = table.Column<string>(type: "text", nullable: true),
                    InvoiceId = table.Column<int>(type: "integer", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    CancelledAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    CancelReason = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HeldMoneyEntries", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HeldMoneyEntries_Contracts_ContractId",
                        column: x => x.ContractId,
                        principalTable: "Contracts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HeldMoneyEntries_Invoices_InvoiceId",
                        column: x => x.InvoiceId,
                        principalTable: "Invoices",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ContractChanges_ContractId",
                table: "ContractChanges",
                column: "ContractId");

            migrationBuilder.CreateIndex(
                name: "IX_ContractOccupants_ContractId",
                table: "ContractOccupants",
                column: "ContractId");

            migrationBuilder.CreateIndex(
                name: "IX_ContractOccupants_TenantId",
                table: "ContractOccupants",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_HeldMoneyEntries_ContractId",
                table: "HeldMoneyEntries",
                column: "ContractId");

            migrationBuilder.CreateIndex(
                name: "IX_HeldMoneyEntries_InvoiceId",
                table: "HeldMoneyEntries",
                column: "InvoiceId");

            // Chuyển số tạm ứng cũ (cột AdvanceBalance, vừa đổi tên) sang sổ tiền giữ hộ.
            // Phần mềm cũ coi như khách đã nộp đủ khi ký, nên số dư ban đầu ghi là "chuyển từ dữ liệu cũ".
            migrationBuilder.Sql(@"
                INSERT INTO ""HeldMoneyEntries"" (""ContractId"", ""Fund"", ""Kind"", ""Amount"", ""Date"", ""Method"", ""Note"", ""CreatedAt"")
                SELECT c.""Id"", 0, 3, c.""DepositAmount"", c.""StartDate"", 2, 'Số dư chuyển từ dữ liệu cũ', now()
                FROM ""Contracts"" c WHERE c.""DepositAmount"" > 0;

                -- Tạm ứng ban đầu = số còn lại + phần đã trừ vào các hóa đơn chưa hủy
                INSERT INTO ""HeldMoneyEntries"" (""ContractId"", ""Fund"", ""Kind"", ""Amount"", ""Date"", ""Method"", ""Note"", ""CreatedAt"")
                SELECT c.""Id"", 1, 3, c.""AdvanceAmount"" + coalesce(d.tru, 0), c.""StartDate"", 2, 'Số dư chuyển từ dữ liệu cũ', now()
                FROM ""Contracts"" c
                LEFT JOIN (SELECT ""ContractId"", sum(""AdvanceDeducted"") AS tru FROM ""Invoices""
                           WHERE ""Status"" <> 3 GROUP BY ""ContractId"") d ON d.""ContractId"" = c.""Id""
                WHERE c.""AdvanceAmount"" + coalesce(d.tru, 0) > 0;

                INSERT INTO ""HeldMoneyEntries"" (""ContractId"", ""Fund"", ""Kind"", ""Amount"", ""Date"", ""InvoiceId"", ""Note"", ""CreatedAt"")
                SELECT i.""ContractId"", 1, 1, -i.""AdvanceDeducted"", date_trunc('day', i.""CreatedAt""), i.""Id"",
                       'Trừ vào tiền phòng kỳ ' || i.""Period"", now()
                FROM ""Invoices"" i WHERE i.""Status"" <> 3 AND i.""AdvanceDeducted"" > 0;

                -- Hợp đồng đã kết thúc: cọc và tạm ứng đã tất toán khi trả phòng
                INSERT INTO ""HeldMoneyEntries"" (""ContractId"", ""Fund"", ""Kind"", ""Amount"", ""Date"", ""Note"", ""CreatedAt"")
                SELECT c.""Id"", f.fund, 2, -f.amount, date_trunc('day', coalesce(c.""ActualEndDate"", now())), 'Tất toán khi trả phòng', now()
                FROM ""Contracts"" c
                CROSS JOIN LATERAL (VALUES (0, c.""DepositAmount""), (1, c.""AdvanceAmount"")) AS f(fund, amount)
                WHERE c.""Status"" = 1 AND f.amount > 0;

                -- Cột giờ là mức tạm ứng thỏa thuận: phần mềm cũ luôn thu 2 tháng tiền phòng
                UPDATE ""Contracts"" SET ""AdvanceAmount"" = ""RentPrice"" * 2;
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Trả lại số tạm ứng còn giữ vào cột cũ
            migrationBuilder.Sql(@"
                UPDATE ""Contracts"" c SET ""AdvanceAmount"" = coalesce((
                    SELECT sum(e.""Amount"") FROM ""HeldMoneyEntries"" e
                    WHERE e.""ContractId"" = c.""Id"" AND e.""Fund"" = 1 AND e.""CancelledAt"" IS NULL), 0);
            ");

            migrationBuilder.DropTable(
                name: "ContractChanges");

            migrationBuilder.DropTable(
                name: "ContractOccupants");

            migrationBuilder.DropTable(
                name: "HeldMoneyEntries");

            migrationBuilder.RenameColumn(
                name: "AdvanceAmount",
                table: "Contracts",
                newName: "AdvanceBalance");
        }
    }
}
