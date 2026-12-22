using NhaTroManagement.Models.Entities;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using static NhaTroManagement.Helpers.DisplayText;

namespace NhaTroManagement.Helpers
{
    // Biên bản nhận phòng, trả phòng để hai bên ký (4.4.1)
    public static class HandoverPdfGenerator
    {
        public static byte[] Generate(Contract contract, Handover handover, Property property, bool showWater = true)
        {
            var isMoveOut = handover.Type == HandoverType.TraPhong;
            var moveIn = contract.Handovers.FirstOrDefault(h => h.Type == HandoverType.NhanPhong);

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
                        col.Item().AlignCenter().Text(isMoveOut ? "BIÊN BẢN TRẢ PHÒNG" : "BIÊN BẢN NHẬN PHÒNG").FontSize(15).Bold();
                        col.Item().PaddingBottom(10).AlignCenter()
                            .Text($"Phòng {contract.Room?.RoomCode}, theo hợp đồng số {contract.Id}/HĐ-{contract.Room?.RoomCode}").FontSize(9.5f);

                        col.Item().Text($"Ngày lập: {handover.Date:dd/MM/yyyy}");
                        col.Item().Text($"Bên cho thuê: {property.OwnerName}");
                        col.Item().Text($"Bên thuê: {contract.Tenant?.FullName}{(string.IsNullOrEmpty(contract.Tenant?.IdentityCardNumber) ? "" : $", CCCD {contract.Tenant.IdentityCardNumber}")}");
                        col.Item().Text(showWater
                            ? $"Chỉ số điện: {Index(handover.ElectricityIndex)}    Chỉ số nước: {Index(handover.WaterIndex)}"
                            : $"Chỉ số điện: {Index(handover.ElectricityIndex)}    Nước: tính theo số người ở");

                        col.Item().PaddingTop(8).Table(table =>
                        {
                            table.ColumnsDefinition(c =>
                            {
                                c.RelativeColumn(4);
                                c.RelativeColumn(1.2f);
                                if (isMoveOut) c.RelativeColumn(2);
                                c.RelativeColumn(2.4f);
                                if (isMoveOut) c.RelativeColumn(2.2f);
                            });
                            table.Header(h =>
                            {
                                Head(h.Cell(), "Món đồ");
                                Head(h.Cell(), "Số lượng");
                                if (isMoveOut) Head(h.Cell(), "Lúc nhận");
                                Head(h.Cell(), isMoveOut ? "Lúc trả" : "Tình trạng");
                                if (isMoveOut) Head(h.Cell(), "Tiền đền");
                            });
                            foreach (var item in handover.Items.OrderBy(i => i.Id))
                            {
                                Cell(table.Cell(), item.AssetName + (string.IsNullOrEmpty(item.Note) ? "" : $" ({item.Note})"));
                                Cell(table.Cell(), item.Quantity.ToString());
                                if (isMoveOut)
                                {
                                    var before = moveIn?.Items.FirstOrDefault(i => i.AssetId == item.AssetId);
                                    Cell(table.Cell(), before == null ? "Không ghi" : State(before));
                                }
                                Cell(table.Cell(), State(item) + (isMoveOut && item.Condition != AssetCondition.Tot && !item.TenantAtFault ? ", hao mòn" : ""));
                                if (isMoveOut) Cell(table.Cell(), item.Compensation > 0 ? Money(item.Compensation) : "");
                            }
                        });

                        if (isMoveOut)
                            col.Item().PaddingTop(6).AlignRight().Text($"Tổng tiền đền: {Money(handover.CompensationTotal)}").Bold();
                        if (!string.IsNullOrEmpty(handover.Note))
                            col.Item().PaddingTop(6).Text($"Ghi chú: {handover.Note}");
                        col.Item().PaddingTop(6).Text(isMoveOut
                            ? "Tiền đền được trừ vào tiền cọc khi thanh lý hợp đồng."
                            : "Bên thuê đã kiểm tra và nhận đủ các món đồ trên.");

                        col.Item().PaddingTop(18).ShowEntire().Row(row =>
                        {
                            Sign(row.RelativeItem(), "BÊN CHO THUÊ", property.OwnerName);
                            Sign(row.RelativeItem(), "BÊN THUÊ", contract.Tenant?.FullName);
                        });
                    });

                    page.Footer().AlignCenter().Text($"In ngày {DateTime.Now:dd/MM/yyyy}")
                        .FontSize(8).FontColor(Colors.Grey.Medium);
                });
            });
            return document.GeneratePdf();
        }

        private static string Index(decimal? value) => value?.ToString("0.##") ?? "..........";

        private static string State(HandoverItem item) =>
            item.Condition == AssetCondition.Tot ? "Tốt" : $"{ConditionName(item.Condition)} {item.AffectedQuantity}/{item.Quantity}";

        private static void Head(IContainer cell, string text) =>
            cell.BorderBottom(1).PaddingVertical(4).Text(text).Bold();

        private static void Cell(IContainer cell, string text) =>
            cell.BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten1).PaddingVertical(4).Text(text);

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
