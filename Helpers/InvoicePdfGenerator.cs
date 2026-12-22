using NhaTroManagement.Models.Entities;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace NhaTroManagement.Helpers
{
    public static class InvoicePdfGenerator
    {
        public static byte[] Generate(Invoice invoice, Property property)
        {
            byte[]? qrBytes = null;
            var remaining = invoice.TotalAmount - invoice.PaidAmount;
            var isCancelled = invoice.Status == InvoiceStatus.Cancelled;
            if (remaining > 0 && !isCancelled && !string.IsNullOrEmpty(property.BankBin) && !string.IsNullOrEmpty(property.BankAccountNumber))
            {
                var payload = VietQrHelper.BuildPayload(
                    property.BankBin, property.BankAccountNumber,
                    property.BankAccountHolder ?? "", remaining, invoice.InvoiceCode);
                qrBytes = VietQrHelper.GeneratePng(payload);
            }

            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A5);
                    page.Margin(30);
                    page.DefaultTextStyle(x => x.FontSize(10));

                    page.Header().Column(col =>
                    {
                        col.Item().Text("HÓA ĐƠN TIỀN PHÒNG").FontSize(16).Bold().AlignCenter();
                        col.Item().Text($"Mã: {invoice.InvoiceCode}  •  Kỳ: {invoice.Period}").AlignCenter().FontSize(9);
                        if (isCancelled)
                            col.Item().Text("ĐÃ HỦY - KHÔNG THANH TOÁN").Bold().FontColor(Colors.Red.Medium).AlignCenter();
                        if (!string.IsNullOrEmpty(property.OwnerName))
                        {
                            col.Item().PaddingTop(5).Text($"Bên cho thuê: {property.OwnerName}").FontSize(9);
                            if (!string.IsNullOrEmpty(property.OwnerPhone))
                                col.Item().Text($"SĐT: {property.OwnerPhone}").FontSize(9);
                        }
                    });

                    page.Content().PaddingVertical(10).Column(col =>
                    {
                        col.Item().Text($"Phòng: {invoice.Contract?.Room?.RoomCode}");
                        col.Item().Text($"Người thuê: {invoice.Contract?.Tenant?.FullName}");
                        col.Item().PaddingTop(8);

                        col.Item().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn(3);
                                columns.RelativeColumn(2);
                                columns.RelativeColumn(2);
                                columns.RelativeColumn(3);
                            });

                            table.Header(header =>
                            {
                                header.Cell().Text("Khoản mục").Bold();
                                header.Cell().Text("Số cũ/mới").Bold();
                                header.Cell().Text("SL").Bold();
                                header.Cell().Text("Thành tiền").Bold();
                            });

                            foreach (var d in invoice.Details)
                            {
                                var itemName = d.ItemType switch
                                {
                                    InvoiceItemType.Rent => "Tiền phòng",
                                    InvoiceItemType.Electricity => "Tiền điện",
                                    InvoiceItemType.Water => d.OldValue.HasValue ? "Tiền nước" : "Tiền nước (theo người)",
                                    InvoiceItemType.Service => string.IsNullOrEmpty(d.Note) ? "Dịch vụ" : d.Note,
                                    InvoiceItemType.Other => $"Phí khác{(string.IsNullOrEmpty(d.Note) ? "" : $" ({d.Note})")}",
                                    InvoiceItemType.Repair => $"Sửa chữa{(string.IsNullOrEmpty(d.Note) ? "" : $" ({d.Note})")}",
                                    InvoiceItemType.Discount => $"Giảm trừ{(string.IsNullOrEmpty(d.Note) ? "" : $" ({d.Note})")}",
                                    _ => d.ItemType.ToString()
                                };

                                var oldNew = (d.OldValue.HasValue && d.NewValue.HasValue)
                                    ? $"{d.OldValue} → {d.NewValue}" : "-";

                                var sign = d.ItemType == InvoiceItemType.Discount ? "-" : "";

                                table.Cell().Text(itemName);
                                table.Cell().Text(oldNew);
                                table.Cell().Text(d.ItemType == InvoiceItemType.Water && !d.OldValue.HasValue
                                    ? $"{d.Quantity:0} người" : d.Quantity.ToString("N1"));
                                table.Cell().Text($"{sign}{d.Amount:N0}đ");
                            }
                        });

                        col.Item().PaddingTop(10).LineHorizontal(1);

                        col.Item().PaddingTop(5).Row(row =>
                        {
                            row.RelativeItem().Text("Trừ tạm ứng:");
                            row.RelativeItem().AlignRight().Text($"-{invoice.AdvanceDeducted:N0}đ");
                        });
                        col.Item().PaddingTop(5).Row(row =>
                        {
                            row.RelativeItem().Text("TỔNG HÓA ĐƠN KỲ NÀY:").Bold().FontSize(12);
                            row.RelativeItem().AlignRight().Text($"{invoice.TotalAmount:N0}đ").Bold().FontSize(12);
                        });
                        col.Item().Row(row =>
                        {
                            row.RelativeItem().Text("Đã thu:");
                            row.RelativeItem().AlignRight().Text($"{invoice.PaidAmount:N0}đ");
                        });
                        col.Item().Row(row =>
                        {
                            row.RelativeItem().Text("Còn phải thu:").Bold();
                            row.RelativeItem().AlignRight().Text($"{remaining:N0}đ").Bold();
                        });
                        if (invoice.PreviousDebtAmount > 0)
                        {
                            // Chỉ để khách biết, không cộng vào tổng hóa đơn (BR40)
                            col.Item().PaddingTop(5).Row(row =>
                            {
                                row.RelativeItem(2).Text("Nợ các kỳ trước lúc lập (chưa gồm ở trên):").FontSize(9);
                                row.RelativeItem().AlignRight().Text($"{invoice.PreviousDebtAmount:N0}đ").FontSize(9);
                            });
                        }

                        if (qrBytes != null)
                        {
                            col.Item().PaddingTop(10).AlignCenter().Column(qrCol =>
                            {
                                qrCol.Item().Text("Quét mã để chuyển khoản").FontSize(9).AlignCenter();
                                qrCol.Item().Height(120).Image(qrBytes);
                                qrCol.Item().Text($"{property.BankAccountHolder} - {property.BankAccountNumber}")
                                    .FontSize(8).AlignCenter();
                            });
                        }
                    });

                    page.Footer().AlignCenter().Column(col =>
                    {
                        col.Item().Text("Đây là phiếu tính tiền nội bộ, không phải hóa đơn điện tử theo quy định pháp luật.")
                            .FontSize(7).FontColor(Colors.Grey.Medium);
                        col.Item().Text($"Xuất ngày {DateTime.Now:dd/MM/yyyy HH:mm}").FontSize(7).FontColor(Colors.Grey.Medium);
                    });
                });
            });

            return document.GeneratePdf();
        }
    }
}