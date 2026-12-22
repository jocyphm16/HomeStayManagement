using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace NhaTroManagement.Migrations
{
    /// <inheritdoc />
    public partial class AddServicesAndMeterAdjustments : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "MeterReadingAdjustments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    MeterReadingId = table.Column<int>(type: "integer", nullable: false),
                    OldElectricityOld = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    OldElectricityNew = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    OldWaterOld = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    OldWaterNew = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    Reason = table.Column<string>(type: "text", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MeterReadingAdjustments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MeterReadingAdjustments_MeterReadings_MeterReadingId",
                        column: x => x.MeterReadingId,
                        principalTable: "MeterReadings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ServiceTypes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    PropertyId = table.Column<int>(type: "integer", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false),
                    ChargeType = table.Column<int>(type: "integer", nullable: false),
                    Meter = table.Column<int>(type: "integer", nullable: true),
                    Unit = table.Column<string>(type: "text", nullable: false),
                    AutoAddToNewContracts = table.Column<bool>(type: "boolean", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    SortOrder = table.Column<int>(type: "integer", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ServiceTypes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ServiceTypes_Properties_PropertyId",
                        column: x => x.PropertyId,
                        principalTable: "Properties",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ServicePrices",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ServiceTypeId = table.Column<int>(type: "integer", nullable: false),
                    Price = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    EffectiveDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    Note = table.Column<string>(type: "text", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ServicePrices", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ServicePrices_ServiceTypes_ServiceTypeId",
                        column: x => x.ServiceTypeId,
                        principalTable: "ServiceTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ServiceRegistrations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ContractId = table.Column<int>(type: "integer", nullable: false),
                    ServiceTypeId = table.Column<int>(type: "integer", nullable: false),
                    Quantity = table.Column<int>(type: "integer", nullable: false),
                    StartDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    EndDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ServiceRegistrations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ServiceRegistrations_Contracts_ContractId",
                        column: x => x.ContractId,
                        principalTable: "Contracts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ServiceRegistrations_ServiceTypes_ServiceTypeId",
                        column: x => x.ServiceTypeId,
                        principalTable: "ServiceTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_MeterReadingAdjustments_MeterReadingId",
                table: "MeterReadingAdjustments",
                column: "MeterReadingId");

            migrationBuilder.CreateIndex(
                name: "IX_ServicePrices_ServiceTypeId",
                table: "ServicePrices",
                column: "ServiceTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_ServiceRegistrations_ContractId",
                table: "ServiceRegistrations",
                column: "ContractId");

            migrationBuilder.CreateIndex(
                name: "IX_ServiceRegistrations_ServiceTypeId",
                table: "ServiceRegistrations",
                column: "ServiceTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_ServiceTypes_PropertyId_Meter",
                table: "ServiceTypes",
                columns: new[] { "PropertyId", "Meter" },
                unique: true,
                filter: "\"Meter\" IS NOT NULL");

            // Chuyển đơn giá đang lưu ở cấu hình sang danh mục dịch vụ, giữ nguyên số tiền (BR29, BR31).
            // Mọi hợp đồng trước đây đều trả phí dịch vụ cố định nên được đăng ký "Dịch vụ chung" từ ngày bắt đầu.
            migrationBuilder.Sql(@"
INSERT INTO ""ServiceTypes"" (""PropertyId"", ""Name"", ""ChargeType"", ""Meter"", ""Unit"", ""AutoAddToNewContracts"", ""IsActive"", ""SortOrder"", ""CreatedAt"")
SELECT ""Id"", 'Điện', 0, 0, 'số', false, true, 1, LOCALTIMESTAMP FROM ""Properties""
UNION ALL SELECT ""Id"", 'Nước', 0, 1, 'số', false, true, 2, LOCALTIMESTAMP FROM ""Properties""
UNION ALL SELECT ""Id"", 'Dịch vụ chung', 1, NULL, 'phòng', true, true, 3, LOCALTIMESTAMP FROM ""Properties"";

INSERT INTO ""ServicePrices"" (""ServiceTypeId"", ""Price"", ""EffectiveDate"", ""Note"", ""CreatedAt"")
SELECT s.""Id"",
       CASE s.""SortOrder"" WHEN 1 THEN p.""ElectricityUnitPrice"" WHEN 2 THEN p.""WaterUnitPrice"" ELSE p.""FixedServiceFee"" END,
       TIMESTAMP '2000-01-01', 'Giá đang dùng trước khi có trang Dịch vụ', LOCALTIMESTAMP
FROM ""ServiceTypes"" s JOIN ""Properties"" p ON p.""Id"" = s.""PropertyId"";

INSERT INTO ""ServiceRegistrations"" (""ContractId"", ""ServiceTypeId"", ""Quantity"", ""StartDate"", ""EndDate"", ""CreatedAt"")
SELECT c.""Id"", s.""Id"", 1, c.""StartDate"",
       CASE WHEN c.""Status"" <> 0 THEN date_trunc('day', c.""ActualEndDate"") END, LOCALTIMESTAMP
FROM ""Contracts"" c
JOIN ""ServiceTypes"" s ON s.""Meter"" IS NULL AND s.""SortOrder"" = 3
     AND s.""PropertyId"" = (SELECT min(""Id"") FROM ""Properties"");
");

            migrationBuilder.DropColumn(
                name: "ElectricityUnitPrice",
                table: "Properties");

            migrationBuilder.DropColumn(
                name: "FixedServiceFee",
                table: "Properties");

            migrationBuilder.DropColumn(
                name: "WaterUnitPrice",
                table: "Properties");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "ElectricityUnitPrice",
                table: "Properties",
                type: "numeric(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "FixedServiceFee",
                table: "Properties",
                type: "numeric(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "WaterUnitPrice",
                table: "Properties",
                type: "numeric(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            // Lấy lại đơn giá đang áp dụng hôm nay về cấu hình
            migrationBuilder.Sql(@"
UPDATE ""Properties"" p SET
  ""ElectricityUnitPrice"" = COALESCE((SELECT sp.""Price"" FROM ""ServicePrices"" sp JOIN ""ServiceTypes"" s ON s.""Id"" = sp.""ServiceTypeId"" WHERE s.""PropertyId"" = p.""Id"" AND s.""Meter"" = 0 AND sp.""EffectiveDate"" <= LOCALTIMESTAMP ORDER BY sp.""EffectiveDate"" DESC LIMIT 1), 0),
  ""WaterUnitPrice"" = COALESCE((SELECT sp.""Price"" FROM ""ServicePrices"" sp JOIN ""ServiceTypes"" s ON s.""Id"" = sp.""ServiceTypeId"" WHERE s.""PropertyId"" = p.""Id"" AND s.""Meter"" = 1 AND sp.""EffectiveDate"" <= LOCALTIMESTAMP ORDER BY sp.""EffectiveDate"" DESC LIMIT 1), 0),
  ""FixedServiceFee"" = COALESCE((SELECT sp.""Price"" FROM ""ServicePrices"" sp JOIN ""ServiceTypes"" s ON s.""Id"" = sp.""ServiceTypeId"" WHERE s.""PropertyId"" = p.""Id"" AND s.""Meter"" IS NULL AND s.""AutoAddToNewContracts"" AND sp.""EffectiveDate"" <= LOCALTIMESTAMP ORDER BY s.""SortOrder"", sp.""EffectiveDate"" DESC LIMIT 1), 0);
");

            migrationBuilder.DropTable(
                name: "MeterReadingAdjustments");

            migrationBuilder.DropTable(
                name: "ServicePrices");

            migrationBuilder.DropTable(
                name: "ServiceRegistrations");

            migrationBuilder.DropTable(
                name: "ServiceTypes");
        }
    }
}
