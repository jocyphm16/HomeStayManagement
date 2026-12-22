using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NhaTroManagement.Migrations
{
    // CR-09: nước tính theo người. Mỗi mức giá của nước ghi cách tính (theo đồng hồ hoặc theo người) kèm ngày áp dụng
    /// <inheritdoc />
    public partial class WaterChargeByPerson : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ChargeType",
                table: "ServicePrices",
                type: "integer",
                nullable: true);

            // Dữ liệu đang có: nước 100.000đ mỗi người mỗi tháng, áp dụng từ ngày 1 của tháng chạy cập nhật (giờ Việt Nam).
            // Hóa đơn đã lập giữ nguyên. Cơ sở dữ liệu mới thì DatabaseSeeder tạo sẵn nước theo người.
            // Meter = 1 là nước, ChargeType = 2 là theo số người ở
            migrationBuilder.Sql(@"
UPDATE ""ServicePrices"" p SET ""Price"" = 100000, ""ChargeType"" = 2, ""Note"" = 'Tính theo người (CR-09)'
FROM ""ServiceTypes"" s
WHERE p.""ServiceTypeId"" = s.""Id"" AND s.""Meter"" = 1
  AND p.""EffectiveDate"" = date_trunc('month', now() AT TIME ZONE 'Asia/Ho_Chi_Minh');

INSERT INTO ""ServicePrices"" (""ServiceTypeId"", ""Price"", ""EffectiveDate"", ""ChargeType"", ""Note"", ""CreatedAt"")
SELECT s.""Id"", 100000, date_trunc('month', now() AT TIME ZONE 'Asia/Ho_Chi_Minh'), 2, 'Tính theo người (CR-09)', now() AT TIME ZONE 'Asia/Ho_Chi_Minh'
FROM ""ServiceTypes"" s
WHERE s.""Meter"" = 1
  AND NOT EXISTS (SELECT 1 FROM ""ServicePrices"" p WHERE p.""ServiceTypeId"" = s.""Id""
                  AND p.""EffectiveDate"" = date_trunc('month', now() AT TIME ZONE 'Asia/Ho_Chi_Minh'));");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Bỏ các mức giá tính theo người; nếu nước chỉ có mức đó thì trả về giá theo đồng hồ khởi tạo
            migrationBuilder.Sql(@"
DELETE FROM ""ServicePrices"" p WHERE p.""ChargeType"" = 2
  AND EXISTS (SELECT 1 FROM ""ServicePrices"" o WHERE o.""ServiceTypeId"" = p.""ServiceTypeId"" AND o.""ChargeType"" IS DISTINCT FROM 2);
UPDATE ""ServicePrices"" SET ""Price"" = 15000, ""Note"" = 'Giá khởi tạo' WHERE ""ChargeType"" = 2;");

            migrationBuilder.DropColumn(
                name: "ChargeType",
                table: "ServicePrices");
        }
    }
}
