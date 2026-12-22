using NhaTroManagement.Models.Entities;
using static NhaTroManagement.Helpers.DisplayText;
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
        private readonly IPropertyRepository _propertyRepository;
        private readonly IPaymentRepository _paymentRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IRepairRepository _repairRepository;
        private readonly IServiceTypeRepository _serviceTypeRepository;

        public InvoiceService(
            IInvoiceRepository invoiceRepository,
            IContractRepository contractRepository,
            IMeterReadingRepository meterReadingRepository,
            IPropertyRepository propertyRepository,
            IPaymentRepository paymentRepository,
            IUnitOfWork unitOfWork,
            IRepairRepository repairRepository,
            IServiceTypeRepository serviceTypeRepository)
        {
            _invoiceRepository = invoiceRepository;
            _contractRepository = contractRepository;
            _meterReadingRepository = meterReadingRepository;
            _propertyRepository = propertyRepository;
            _paymentRepository = paymentRepository;
            _unitOfWork = unitOfWork;
            _repairRepository = repairRepository;
            _serviceTypeRepository = serviceTypeRepository;
        }

        public async Task<InvoiceBatchPreviewViewModel> PreparePreviewAsync(string period)
        {
            var property = await _propertyRepository.GetCurrentAsync();
            var electricity = await _serviceTypeRepository.GetMeteredAsync(property.Id, MeterKind.Dien);
            var water = await _serviceTypeRepository.GetMeteredAsync(property.Id, MeterKind.Nuoc);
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

                CalculateInvoiceAmounts(contract, meterReading, electricity, water, row, period);

                // Sửa chữa khách chịu được cộng vào hóa đơn kế tiếp (BR58; DFD 6.1 đọc "chi phí khách chịu" từ D9).
                // Chỉ lấy lần sửa xong trước khi hết tháng của kỳ: lập bù hóa đơn tháng cũ thì không kéo chi phí mới vào.
                TryParsePeriod(period, out var periodStart);
                row.RepairCharges = await _repairRepository.GetUnbilledTenantChargesAsync(
                    contract.RoomId, contract.StartDate, periodStart.AddMonths(1));
                row.GrossAmount += row.RepairAmount;

                // BR40: nợ kỳ trước chỉ in kèm để khách biết, KHÔNG cộng vào tổng hóa đơn.
                // Khoản nợ đó vẫn nằm ở hóa đơn của kỳ cũ, cộng thêm vào đây là tính hai lần.
                var unpaidInvoices = await _invoiceRepository.GetUnpaidByContractIdAsync(contract.Id);
                row.PreviousDebtAmount = unpaidInvoices
                    .Where(i => string.CompareOrdinal(i.Period, period) < 0)
                    .Sum(i => i.TotalAmount - i.PaidAmount);

                row.TotalAmount = row.GrossAmount - row.AdvanceDeducted;

                result.Rows.Add(row);
            }

            return result;
        }

        private void CalculateInvoiceAmounts(
            Contract contract, MeterReading meterReading, ServiceType? electricity, ServiceType? water,
            InvoicePreviewRowViewModel row, string period)
        {
            // Đơn giá và số người ở lấy theo ngày chốt chỉ số (BR14, BR31)
            var date = meterReading.RecordedAt.Date;

            row.ElectricityUnitPrice = electricity?.PriceOn(date) ?? 0;
            row.ElectricityQuantity = meterReading.ElectricityNew - meterReading.ElectricityOld;
            row.ElectricityAmount = row.ElectricityQuantity * row.ElectricityUnitPrice;

            // Nước theo đồng hồ, hoặc theo số người ở vào ngày chốt, gồm người đứng tên (CR-09, BR14)
            row.WaterUnitPrice = water?.PriceOn(date) ?? 0;
            row.WaterByPerson = water != null && !water.IsMeteredOn(date);
            row.WaterQuantity = row.WaterByPerson
                ? contract.OccupantCountOn(date)
                : meterReading.WaterNew - meterReading.WaterOld;
            row.WaterAmount = row.WaterQuantity * row.WaterUnitPrice;

            // Dịch vụ hợp đồng đang dùng vào ngày chốt (5.1.3), tính theo phòng, theo người hoặc theo số lượng (BR30)
            foreach (var registration in contract.Services.Where(s => s.ServiceType != null && s.IsActiveOn(date))
                         .OrderBy(s => s.ServiceType!.SortOrder).ThenBy(s => s.ServiceType!.Name))
            {
                var type = registration.ServiceType!;
                var (quantity, basis) = type.ChargeType switch
                {
                    ServiceChargeType.TheoNguoi => (contract.OccupantCountOn(date), $"{contract.OccupantCountOn(date)} người"),
                    ServiceChargeType.TheoSoLuong => (registration.Quantity, $"{registration.Quantity} {type.Unit}"),
                    _ => (1, "")
                };
                row.ServiceLines.Add(new ServiceLine
                {
                    ServiceTypeId = type.Id,
                    Name = type.Name,
                    Quantity = quantity,
                    UnitPrice = type.PriceOn(date),
                    Basis = basis
                });
            }
            row.ServiceAmount = row.ServiceLines.Sum(l => l.Amount);

            // Giá thuê của đúng tháng này: giá đổi khi gia hạn chỉ áp dụng từ tháng hiệu lực (BR23)
            TryParsePeriod(period, out var month);
            row.RentAmount = contract.RentPriceFor(month);

            row.GrossAmount = row.RentAmount + row.ElectricityAmount + row.WaterAmount + row.ServiceAmount;

            row.AdvanceDeducted = contract.RenewalStatus == ContractRenewalStatus.NotRenewing
                ? Math.Max(0, Math.Min(contract.AdvanceHeld, row.RentAmount))
                : 0;
        }

        public async Task<(bool Success, List<string> Errors, int CreatedCount)> ConfirmBatchAsync(
            string period, List<InvoiceAdjustmentInput> adjustments)
        {
            // Server tự tính lại toàn bộ — KHÔNG tin bất kỳ số liệu tính toán nào gửi từ client
            var preview = await PreparePreviewAsync(period);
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
                    UnitPrice = row.ElectricityUnitPrice,
                    Amount = row.ElectricityAmount
                });

                invoice.Details.Add(new InvoiceDetail
                {
                    ItemType = InvoiceItemType.Water,
                    // Tính theo người thì không có số cũ, số mới; số lượng là số người (CR-09)
                    OldValue = row.WaterByPerson ? null : meterReading?.WaterOld,
                    NewValue = row.WaterByPerson ? null : meterReading?.WaterNew,
                    Quantity = row.WaterQuantity,
                    UnitPrice = row.WaterUnitPrice,
                    Amount = row.WaterAmount
                });

                foreach (var line in row.ServiceLines)
                {
                    invoice.Details.Add(new InvoiceDetail
                    {
                        ItemType = InvoiceItemType.Service,
                        Quantity = line.Quantity,
                        UnitPrice = line.UnitPrice,
                        Amount = line.Amount,
                        Note = line.Name
                    });
                }

                foreach (var repair in row.RepairCharges)
                {
                    invoice.Details.Add(new InvoiceDetail
                    {
                        ItemType = InvoiceItemType.Repair,
                        Quantity = 1,
                        UnitPrice = repair.ActualCost ?? 0,
                        Amount = repair.ActualCost ?? 0,
                        Note = repair.Title,
                        RepairId = repair.Id
                    });
                }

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

                // Hóa đơn và khoản trừ tạm ứng ghi cùng lúc: lỗi giữa chừng thì không ghi gì
                await _unitOfWork.InTransactionAsync(async () =>
                {
                    await _invoiceRepository.AddAsync(invoice);

                    // Sinh InvoiceCode SAU khi lưu (cần Id đã có) rồi update lại
                    invoice.InvoiceCode = $"HD{period.Replace("-", "")}-{row.RoomCode}-{invoice.Id}";
                    await _invoiceRepository.UpdateAsync(invoice);

                    if (row.AdvanceDeducted > 0)
                    {
                        contract.HeldMoney.Add(new HeldMoneyEntry
                        {
                            Fund = HeldMoneyFund.TamUng,
                            Kind = HeldMoneyKind.TruVaoHoaDon,
                            Amount = -row.AdvanceDeducted,
                            InvoiceId = invoice.Id,
                            Note = $"Trừ vào tiền phòng {PeriodName(period)}"
                        });
                        await _contractRepository.UpdateAsync(contract);
                    }
                });

                createdCount++;
            }

            return (errors.Count == 0, errors, createdCount);
        }

        public async Task<InvoiceLedgerViewModel> GetLedgerAsync(string period)
        {
            var invoices = await _invoiceRepository.GetByPeriodAsync(period);
            var unpaid = await _invoiceRepository.GetAllUnpaidAsync();
            var recorded = await _meterReadingRepository.GetContractIdsByPeriodAsync(period);
            var contracts = await _contractRepository.GetAllAsync();
            var valid = invoices.Where(i => i.Status != InvoiceStatus.Cancelled).ToList();

            // Phòng đang thuê, cộng với hợp đồng đã kết thúc nhưng có hóa đơn trong kỳ
            var rows = contracts
                .Where(c => c.Status == ContractStatus.Active || valid.Any(i => i.ContractId == c.Id))
                .Select(c => new LedgerRow
                {
                    ContractId = c.Id,
                    RoomCode = c.Room?.RoomCode ?? "",
                    TenantName = c.Tenant?.FullName ?? "",
                    Invoice = valid.FirstOrDefault(i => i.ContractId == c.Id),
                    HasReading = recorded.Contains(c.Id),
                    OldDebt = unpaid
                        .Where(i => i.ContractId == c.Id && string.CompareOrdinal(i.Period, period) < 0)
                        .Sum(i => i.TotalAmount - i.PaidAmount)
                })
                .OrderBy(r => r.RoomCode)
                .ToList();

            // Năm tháng gần nhất, cộng các tháng còn nợ và tháng đang xem
            var current = DateTime.Today;
            var debtPeriods = unpaid.Select(i => i.Period).ToHashSet();
            var periods = Enumerable.Range(0, 5)
                .Select(n => current.AddMonths(-n).ToString("yyyy-MM"))
                .Concat(debtPeriods)
                .Append(period)
                .Distinct()
                .OrderDescending()
                .Take(8)
                .Order()
                .Select(p => new LedgerPeriod { Period = p, HasDebt = debtPeriods.Contains(p) })
                .ToList();

            return new InvoiceLedgerViewModel
            {
                Period = period,
                Periods = periods,
                Rows = rows,
                Cancelled = invoices.Where(i => i.Status == InvoiceStatus.Cancelled).ToList()
            };
        }

        public async Task<InvoiceDetailsViewModel?> GetDetailsAsync(int id)
        {
            var invoice = await _invoiceRepository.GetByIdAsync(id);
            if (invoice == null) return null;

            var property = await _propertyRepository.GetCurrentAsync();
            var unpaid = await _invoiceRepository.GetUnpaidByContractIdAsync(invoice.ContractId);

            return new InvoiceDetailsViewModel
            {
                Invoice = invoice,
                Payments = await _paymentRepository.GetByInvoiceIdAsync(id),
                OtherUnpaid = unpaid.Where(i => i.Id != id).ToList(),
                HasBankAccount = !string.IsNullOrEmpty(property.BankBin)
                                 && !string.IsNullOrEmpty(property.BankAccountNumber)
            };
        }

        public async Task<List<DebtorViewModel>> GetDebtorsAsync()
        {
            var unpaid = await _invoiceRepository.GetAllUnpaidAsync();
            return unpaid
                .GroupBy(i => i.ContractId)
                .Select(g => new DebtorViewModel { Contract = g.First().Contract!, Invoices = g.OrderBy(i => i.Period).ToList() })
                .OrderByDescending(d => d.LateDays)
                .ThenByDescending(d => d.Total)
                .ToList();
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

            // Tạm ứng đã trừ vào hóa đơn này được trả lại sổ (BR43)
            var contract = await _contractRepository.GetByIdAsync(invoice.ContractId);
            foreach (var entry in contract?.HeldMoney.Where(e => e.InvoiceId == invoice.Id && e.CancelledAt == null) ?? [])
            {
                entry.CancelledAt = DateTime.Now;
                entry.CancelReason = $"Hủy hóa đơn {invoice.InvoiceCode}";
            }

            invoice.Status = InvoiceStatus.Cancelled;
            await _unitOfWork.InTransactionAsync(async () =>
            {
                if (contract != null) await _contractRepository.UpdateAsync(contract);
                await _invoiceRepository.UpdateAsync(invoice);
            });

            return (true, null);
        }
    }
}