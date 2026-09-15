using NhaTroManagement.Models.Entities;
using NhaTroManagement.Models.ViewModels;
using NhaTroManagement.Repositories.Interfaces;
using NhaTroManagement.Services.Interfaces;

namespace NhaTroManagement.Services.Implementations
{
    public class InvoiceService : IInvoiceService
    {
        private readonly IInvoiceRepository _invoiceRepository;
        private readonly IContractRepository _contractRepository;
        private readonly IMeterReadingRepository _meterReadingRepository;
        private readonly ISystemSettingsRepository _settingsRepository;

        public InvoiceService(
            IInvoiceRepository invoiceRepository,
            IContractRepository contractRepository,
            IMeterReadingRepository meterReadingRepository,
            ISystemSettingsRepository settingsRepository)
        {
            _invoiceRepository = invoiceRepository;
            _contractRepository = contractRepository;
            _meterReadingRepository = meterReadingRepository;
            _settingsRepository = settingsRepository;
        }

        public async Task<InvoiceBatchPreviewViewModel> PreparePreviewAsync(string period)
        {
            var settings = await _settingsRepository.GetCurrentAsync();
            var allContracts = await _contractRepository.GetAllAsync();
            var activeContracts = allContracts.Where(c => c.Status == ContractStatus.Active).ToList();

            var result = new InvoiceBatchPreviewViewModel { Period = period };

            foreach (var contract in activeContracts)
            {
                var row = new InvoicePreviewRowViewModel
                {
                    ContractId = contract.Id,
                    RoomCode = contract.Room?.RoomCode ?? "",
                    TenantName = contract.Tenant?.FullName ?? ""
                };

                var existingInvoice = await _invoiceRepository.GetByContractAndPeriodAsync(contract.Id, period);
                if (existingInvoice != null)
                {
                    row.AlreadyInvoiced = true;
                    result.Rows.Add(row);
                    continue;
                }

                var meterReading = await _meterReadingRepository.GetByContractAndPeriodAsync(contract.Id, period);
                if (meterReading == null)
                {
                    row.MissingMeterReading = true;
                    result.Rows.Add(row);
                    continue;
                }

                CalculateInvoiceAmounts(contract, meterReading, settings, row);

                var previousInvoice = await _invoiceRepository.GetLatestByContractIdAsync(contract.Id);
                row.PreviousDebtAmount = previousInvoice != null
                    ? previousInvoice.TotalAmount - previousInvoice.PaidAmount
                    : 0;

                row.TotalAmount = row.GrossAmount - row.AdvanceDeducted + row.PreviousDebtAmount;

                result.Rows.Add(row);
            }

            return result;
        }

        private void CalculateInvoiceAmounts(
            Contract contract, MeterReading meterReading, SystemSettings settings,
            InvoicePreviewRowViewModel row)
        {
            row.ElectricityQuantity = meterReading.ElectricityNew - meterReading.ElectricityOld;
            row.ElectricityAmount = row.ElectricityQuantity * settings.ElectricityUnitPrice;

            row.WaterQuantity = meterReading.WaterNew - meterReading.WaterOld;
            row.WaterAmount = row.WaterQuantity * settings.WaterUnitPrice;

            row.ServiceAmount = settings.FixedServiceFee;
            row.RentAmount = contract.RentPrice;

            row.GrossAmount = row.RentAmount + row.ElectricityAmount + row.WaterAmount + row.ServiceAmount;

            row.AdvanceDeducted = contract.RenewalStatus == ContractRenewalStatus.NotRenewing
                ? Math.Min(contract.AdvanceBalance, row.RentAmount)
                : 0;
        }

        public async Task<(bool Success, List<string> Errors, int CreatedCount)> ConfirmBatchAsync(
            string period, List<InvoiceAdjustmentInput> adjustments)
        {
            // Server tự tính lại toàn bộ — KHÔNG tin bất kỳ số liệu tính toán nào gửi từ client
            var preview = await PreparePreviewAsync(period);
            var settings = await _settingsRepository.GetCurrentAsync();
            var errors = new List<string>();
            int createdCount = 0;

            foreach (var row in preview.Rows)
            {
                if (row.AlreadyInvoiced || row.MissingMeterReading)
                    continue;

                var contract = await _contractRepository.GetByIdAsync(row.ContractId);
                if (contract == null)
                {
                    errors.Add($"Phòng {row.RoomCode}: Không tìm thấy hợp đồng");
                    continue;
                }

                var meterReading = await _meterReadingRepository.GetByContractAndPeriodAsync(row.ContractId, period);

                // Chỉ lấy phần Phí khác/Giảm trừ do người dùng nhập tay — mọi số khác đều tự tính lại
                var adj = adjustments.FirstOrDefault(a => a.ContractId == row.ContractId);
                var otherFee = adj?.OtherFeeAmount ?? 0;
                var discount = adj?.DiscountAmount ?? 0;

                var finalTotal = row.TotalAmount + otherFee - discount;

                var invoice = new Invoice
                {
                    ContractId = row.ContractId,
                    Period = period,
                    PreviousDebtAmount = row.PreviousDebtAmount,
                    AdvanceDeducted = row.AdvanceDeducted,
                    TotalAmount = finalTotal,
                    PaidAmount = 0,
                    Status = InvoiceStatus.ChuaThu,
                    DueDate = DateTime.Now.AddDays(10)
                };

                invoice.Details.Add(new InvoiceDetail
                {
                    ItemType = InvoiceItemType.Rent,
                    Quantity = 1,
                    UnitPrice = row.RentAmount,
                    Amount = row.RentAmount
                });

                invoice.Details.Add(new InvoiceDetail
                {
                    ItemType = InvoiceItemType.Electricity,
                    OldValue = meterReading?.ElectricityOld,
                    NewValue = meterReading?.ElectricityNew,
                    Quantity = row.ElectricityQuantity,
                    UnitPrice = settings.ElectricityUnitPrice,
                    Amount = row.ElectricityAmount
                });

                invoice.Details.Add(new InvoiceDetail
                {
                    ItemType = InvoiceItemType.Water,
                    OldValue = meterReading?.WaterOld,
                    NewValue = meterReading?.WaterNew,
                    Quantity = row.WaterQuantity,
                    UnitPrice = settings.WaterUnitPrice,
                    Amount = row.WaterAmount
                });

                invoice.Details.Add(new InvoiceDetail
                {
                    ItemType = InvoiceItemType.Service,
                    Quantity = 1,
                    UnitPrice = row.ServiceAmount,
                    Amount = row.ServiceAmount
                });

                if (otherFee > 0)
                {
                    invoice.Details.Add(new InvoiceDetail
                    {
                        ItemType = InvoiceItemType.Other,
                        Quantity = 1,
                        UnitPrice = otherFee,
                        Amount = otherFee,
                        Note = adj?.OtherFeeNote
                    });
                }

                if (discount > 0)
                {
                    invoice.Details.Add(new InvoiceDetail
                    {
                        ItemType = InvoiceItemType.Discount,
                        Quantity = 1,
                        UnitPrice = discount,
                        Amount = discount,
                        Note = adj?.DiscountNote
                    });
                }

                await _invoiceRepository.AddAsync(invoice);

                // Sinh InvoiceCode SAU khi lưu (cần Id đã có) rồi update lại
                invoice.InvoiceCode = $"HD{period.Replace("-", "")}-{row.RoomCode}-{invoice.Id}";
                await _invoiceRepository.UpdateAsync(invoice);

                if (row.AdvanceDeducted > 0)
                {
                    contract.AdvanceBalance -= row.AdvanceDeducted;
                    await _contractRepository.UpdateAsync(contract);
                }

                createdCount++;
            }

            return (errors.Count == 0, errors, createdCount);
        }

        public async Task<List<Invoice>> GetAllAsync() => await _invoiceRepository.GetAllAsync();

        public async Task<Invoice?> GetByIdAsync(int id) => await _invoiceRepository.GetByIdAsync(id);

        public async Task<(bool Success, string? Error)> CancelAsync(int invoiceId)
        {
            var invoice = await _invoiceRepository.GetByIdAsync(invoiceId);
            if (invoice == null)
                return (false, "Không tìm thấy hóa đơn");

            if (invoice.Status == InvoiceStatus.Cancelled)
                return (false, "Hóa đơn này đã được hủy trước đó");

            if (invoice.PaidAmount > 0)
                return (false, "Không thể hủy hóa đơn đã có thanh toán.");

            if (invoice.AdvanceDeducted > 0)
            {
                var contract = await _contractRepository.GetByIdAsync(invoice.ContractId);
                if (contract != null)
                {
                    contract.AdvanceBalance += invoice.AdvanceDeducted;
                    await _contractRepository.UpdateAsync(contract);
                }
            }

            invoice.Status = InvoiceStatus.Cancelled;
            await _invoiceRepository.UpdateAsync(invoice);

            return (true, null);
        }
    }
}