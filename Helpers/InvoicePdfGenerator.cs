using NhaTroManagement.Models.Entities;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace NhaTroManagement.Helpers
{
    public static class InvoicePdfGenerator
    {
        public static byte[] Generate(Invoice invoice, SystemSettings settings)
        {
            byte[]? qrBytes = null;
            var remaining = invoice.TotalAmount - invoice.PaidAmount;
            if (remaining > 0 && !string.IsNullOrEmpty(settings.BankBin) && !string.IsNullOrEmpty(settings.BankAccountNumber))
            {
                var payload = VietQrHelper.BuildPayload(
                    settings.BankBin, settings.BankAccountNumber,
                    settings.BankAccountHolder ?? "", remaining, invoice.InvoiceCode);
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
                        if (!string.IsNullOrEmpty(settings.OwnerName))
                        {
                            col.Item().PaddingTop(5).Text($"Bên cho thuê: {settings.OwnerName}").FontSize(9);
                            if (!string.IsNullOrEmpty(settings.OwnerPhone))
                                col.Item().Text($"SĐT: {settings.OwnerPhone}").FontSize(9);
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
                                    InvoiceItemType.Water => "Tiền nước",
                                    InvoiceItemType.Service => "Dịch vụ cố định",
                                    InvoiceItemType.Other => $"Phí khác{(string.IsNullOrEmpty(d.Note) ? "" : $" ({d.Note})")}",
                                    InvoiceItemType.Discount => $"Giảm trừ{(string.IsNullOrEmpty(d.Note) ? "" : $" ({d.Note})")}",
                                    _ => d.ItemType.ToString()
                                };

                                var oldNew = (d.OldValue.HasValue && d.NewValue.HasValue)
                                    ? $"{d.OldValue} → {d.NewValue}" : "-";

                                var sign = d.ItemType == InvoiceItemType.Discount ? "-" : "";

                                table.Cell().Text(itemName);
                                table.Cell().Text(oldNew);
                                table.Cell().Text(d.Quantity.ToString("N1"));
                                table.Cell().Text($"{sign}{d.Amount:N0}đ");
                            }
                        });

                        col.Item().PaddingTop(10).LineHorizontal(1);

                        col.Item().PaddingTop(5).Row(row =>
                        {
                            row.RelativeItem().Text("Trừ tạm ứng:");
                            row.RelativeItem().AlignRight().Text($"-{invoice.AdvanceDeducted:N0}đ");
                        });
                        col.Item().Row(row =>
                        {
                            row.RelativeItem().Text("Nợ kỳ trước:");
                            row.RelativeItem().AlignRight().Text($"+{invoice.PreviousDebtAmount:N0}đ");
                        });
                        col.Item().PaddingTop(5).Row(row =>
                        {
                            row.RelativeItem().Text("TỔNG PHẢI THU:").Bold().FontSize(12);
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

                        if (qrBytes != null)
                        {
                            col.Item().PaddingTop(10).AlignCenter().Column(qrCol =>
                            {
                                qrCol.Item().Text("Quét mã để chuyển khoản").FontSize(9).AlignCenter();
                                qrCol.Item().Height(120).Image(qrBytes);
                                qrCol.Item().Text($"{settings.BankAccountHolder} - {settings.BankAccountNumber}")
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