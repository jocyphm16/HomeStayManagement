using NhaTroManagement.Models.Entities;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using static NhaTroManagement.Helpers.DisplayText;

namespace NhaTroManagement.Helpers
{
    // Bản in hợp đồng để hai bên ký. Các điều khoản lấy từ quy tắc phần mềm đang áp dụng
    // (docs/business-analysis/06_Business_Rules.md: BR19, BR24, BR26, BR41); hai bên tự bổ sung nếu cần.
    public static class ContractPdfGenerator
    {
        private const string Blank = "....................................";

        public static byte[] Generate(Contract contract, Property property, List<ServiceType> services)
        {
            var tenant = contract.Tenant!;
            var room = contract.Room!;
            var occupants = contract.Occupants.Where(o => o.MoveOutDate == null).OrderBy(o => o.MoveInDate).ToList();
            var term = contract.EndDate.HasValue
                ? $"từ ngày {contract.StartDate:dd/MM/yyyy} đến ngày {contract.EndDate:dd/MM/yyyy}"
                : $"từ ngày {contract.StartDate:dd/MM/yyyy}, không xác định thời hạn";

            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.MarginVertical(36);
                    page.MarginHorizontal(48);
                    page.DefaultTextStyle(x => x.FontSize(10.5f).LineHeight(1.3f));

                    page.Content().Column(col =>
                    {
                        col.Spacing(3);

                        col.Item().AlignCenter().Text("CỘNG HÒA XÃ HỘI CHỦ NGHĨA VIỆT NAM").Bold();
                        col.Item().AlignCenter().Text("Độc lập - Tự do - Hạnh phúc");
                        col.Item().PaddingTop(10).AlignCenter().Text("HỢP ĐỒNG THUÊ PHÒNG").FontSize(15).Bold();
                        col.Item().PaddingBottom(10).AlignCenter().Text($"Số: {contract.Id}/HĐ-{room.RoomCode}").FontSize(9.5f);

                        col.Item().Text("BÊN CHO THUÊ (Bên A)").Bold();
                        col.Item().Text($"Họ tên: {Or(property.OwnerName)}");
                        col.Item().Text($"Điện thoại: {Or(property.OwnerPhone)}");
                        col.Item().Text($"Địa chỉ nhà trọ: {Or(property.Address)}");

                        col.Item().PaddingTop(8).Text("BÊN THUÊ (Bên B)").Bold();
                        col.Item().Text($"Họ tên: {tenant.FullName}");
                        col.Item().Text($"Số CCCD: {Or(tenant.IdentityCardNumber)}");
                        col.Item().Text($"Điện thoại: {Or(tenant.Phone)}");
                        if (occupants.Count > 0)
                        {
                            col.Item().Text("Người ở cùng:");
                            foreach (var o in occupants)
                                col.Item().PaddingLeft(14).Text($"- {o.Tenant?.FullName}{(string.IsNullOrEmpty(o.Tenant?.IdentityCardNumber) ? "" : $", CCCD {o.Tenant.IdentityCardNumber}")}, ở từ {o.MoveInDate:dd/MM/yyyy}");
                        }

                        col.Item().PaddingTop(8).Text("Hai bên thỏa thuận các nội dung sau:");

                        Clause(col, 1, $"Bên A cho Bên B thuê phòng {room.RoomCode}, diện tích {room.Area:0.##} m², {term}.");
                        Clause(col, 2, $"Giá thuê {Money(contract.RentPriceFor(contract.StartDate))} mỗi tháng. " + Fees(contract, services) +
                                       " Điện, nước, dịch vụ tính theo đơn giá đang áp dụng vào ngày chốt chỉ số.");
                        Clause(col, 3, "Hằng tháng Bên A gửi phiếu tính tiền gồm tiền phòng, điện, nước, dịch vụ. " +
                                       "Bên B thanh toán trong 10 ngày kể từ ngày lập phiếu, bằng tiền mặt hoặc chuyển khoản.");
                        Clause(col, 4, $"Khi ký, Bên B đặt cọc {Money(contract.DepositAmount)} và nộp tạm ứng {Money(contract.AdvanceAmount)}. " +
                                       "Tạm ứng được giữ trong suốt thời gian thuê; khi Bên B báo không gia hạn, tạm ứng được trừ dần vào tiền phòng các tháng cuối.");
                        Clause(col, 5, "Bên B trả phòng đúng hạn, hoặc trả trước hạn nhưng báo trước ít nhất 30 ngày, thì được hoàn đủ tiền cọc. " +
                                       "Trả trước hạn mà không báo trước thì mất tiền cọc. Tạm ứng còn dư luôn được hoàn.");
                        Clause(col, 6, "Khi trả phòng, số tiền hoàn cho Bên B bằng tiền cọc được hoàn cộng tạm ứng còn dư, trừ các khoản Bên B còn nợ.");
                        Clause(col, 7, "Điều khoản khác: " + Blank + Blank);

                        var changes = contract.Changes.OrderBy(c => c.CreatedAt).ToList();
                        if (changes.Count > 0)
                        {
                            col.Item().PaddingTop(10).Text("PHỤ LỤC: GIA HẠN VÀ THAY ĐỔI").Bold();
                            foreach (var change in changes)
                            {
                                var kind = change.Type == ContractChangeType.GiaHan ? "gia hạn" : "thay đổi điều khoản";
                                var lines = ChangeLines(change);
                                if (!string.IsNullOrEmpty(change.Note)) lines.Add($"Ghi chú: {change.Note}");
                                col.Item().Text($"Ngày {change.CreatedAt:dd/MM/yyyy}, {kind}. {string.Join(". ", lines)}.");
                            }
                        }

                        col.Item().PaddingTop(10).Text("Hợp đồng lập thành 2 bản, mỗi bên giữ 1 bản có giá trị như nhau.");

                        // Chữ ký không bị tách sang trang sau
                        col.Item().PaddingTop(18).ShowEntire().Row(row =>
                        {
                            Sign(row.RelativeItem(), "BÊN A", property.OwnerName);
                            Sign(row.RelativeItem(), "BÊN B", tenant.FullName);
                        });
                    });

                    page.Footer().AlignCenter().Text(text =>
                    {
                        text.DefaultTextStyle(x => x.FontSize(8).FontColor(Colors.Grey.Medium));
                        text.Span($"In ngày {DateTime.Now:dd/MM/yyyy}. Trang ");
                        text.CurrentPageNumber();
                        text.Span("/");
                        text.TotalPages();
                    });
                });
            });

            return document.GeneratePdf();
        }

        // Điện, nước và các dịch vụ hợp đồng đang dùng, theo đơn giá hôm nay
        private static string Fees(Contract contract, List<ServiceType> services)
        {
            var today = DateTime.Today;
            var parts = services.Where(s => s.Meter.HasValue)
                .Select(s => $"tiền {s.Name.ToLower()} {Money(s.PriceOn(today))} mỗi {s.Unit}")
                .Concat(contract.Services.Where(r => r.ServiceType != null && (r.EndDate == null || r.EndDate >= today))
                    .Select(r => r.ServiceType!.ChargeType switch
                    {
                        ServiceChargeType.TheoNguoi => $"{r.ServiceType.Name.ToLower()} {Money(r.ServiceType.PriceOn(today))} mỗi người mỗi tháng",
                        ServiceChargeType.TheoSoLuong => $"{r.ServiceType.Name.ToLower()} {Money(r.ServiceType.PriceOn(today))} mỗi {r.ServiceType.Unit} mỗi tháng, {r.Quantity} {r.ServiceType.Unit}",
                        _ => $"{r.ServiceType.Name.ToLower()} {Money(r.ServiceType.PriceOn(today))} mỗi tháng"
                    }))
                .ToList();
            return parts.Count == 0 ? "" : Capitalize(string.Join(", ", parts)) + ".";
        }

        private static string Or(string? value) => string.IsNullOrWhiteSpace(value) ? Blank : value;

        private static void Clause(ColumnDescriptor col, int number, string text) =>
            col.Item().PaddingTop(4).Text(t =>
            {
                t.Span($"Điều {number}. ").Bold();
                t.Span(text);
            });

        private static void Sign(IContainer container, string side, string? name) =>
            container.Column(c =>
            {
                c.Item().AlignCenter().Text(side).Bold();
                c.Item().AlignCenter().Text("(Ký, ghi rõ họ tên)").Italic().FontSize(9);
                c.Item().Height(56);
                c.Item().AlignCenter().Text(name ?? "");
            });
    }
}
