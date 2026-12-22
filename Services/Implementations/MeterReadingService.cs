using NhaTroManagement.Helpers;
using NhaTroManagement.Models.Entities;
using NhaTroManagement.Models.ViewModels;
using NhaTroManagement.Repositories.Interfaces;
using NhaTroManagement.Services.Interfaces;

namespace NhaTroManagement.Services.Implementations
{
    public class MeterReadingService : IMeterReadingService
    {
        private readonly IMeterReadingRepository _meterReadingRepository;
        private readonly IContractRepository _contractRepository;
        private readonly IPropertyRepository _propertyRepository;
        private readonly IServiceTypeRepository _serviceTypeRepository;

        public MeterReadingService(
            IMeterReadingRepository meterReadingRepository,
            IContractRepository contractRepository,
            IPropertyRepository propertyRepository,
            IServiceTypeRepository serviceTypeRepository)
        {
            _meterReadingRepository = meterReadingRepository;
            _contractRepository = contractRepository;
            _propertyRepository = propertyRepository;
            _serviceTypeRepository = serviceTypeRepository;
        }

        public async Task<MeterReadingBatchViewModel> PrepareBatchFormAsync(string period)
        {
            var allContracts = await _contractRepository.GetAllAsync();
            var activeContracts = allContracts
                .Where(c => c.Status == ContractStatus.Active)
                .OrderBy(c => c.Room?.RoomCode)
                .ToList();

            var property = await _propertyRepository.GetCurrentAsync();
            var since = DateTime.ParseExact(period, "yyyy-MM", null).AddMonths(-6).ToString("yyyy-MM");
            var history = await _meterReadingRepository.GetSinceAsync(since);
            var water = await _serviceTypeRepository.GetMeteredAsync(property.Id, MeterKind.Nuoc);

            var model = new MeterReadingBatchViewModel
            {
                Period = period,
                ElectricityUnitPrice = (await _serviceTypeRepository.GetMeteredAsync(property.Id, MeterKind.Dien))?.PriceOn(DateTime.Today) ?? 0,
                WaterUnitPrice = water?.PriceOn(DateTime.Today) ?? 0,
                // Ngày chốt chỉ số là ngày ghi, nên cách tính nước lấy theo hôm nay (CR-09)
                WaterMetered = WaterMeteredOn(water, DateTime.Today),
                History = history
                    .Where(m => string.CompareOrdinal(m.Period, period) <= 0)
                    .OrderByDescending(m => m.Period).ThenBy(m => m.Contract?.Room?.RoomCode)
                    .Select(m => new MeterHistoryRow
                    {
                        Id = m.Id,
                        RoomId = m.Contract?.RoomId ?? 0,
                        Adjusted = m.Adjustments.Count > 0,
                        Period = m.Period,
                        RoomCode = m.Contract?.Room?.RoomCode ?? "",
                        TenantName = m.Contract?.Tenant?.FullName ?? "",
                        ElectricityOld = m.ElectricityOld,
                        ElectricityNew = m.ElectricityNew,
                        WaterOld = m.WaterOld,
                        WaterNew = m.WaterNew,
                        WaterMetered = WaterMeteredOn(water, m.RecordedAt)
                    })
                    .ToList()
            };

            foreach (var contract in activeContracts)
            {
                // Khách mới nối tiếp chỉ số của khách cũ (BR32, sửa lỗi L9)
                var latest = await _meterReadingRepository.GetLatestBeforeAsync(contract.RoomId, period, contract.Id);
                var existingThisPeriod = await _meterReadingRepository
                    .GetByContractAndPeriodAsync(contract.Id, period);

                var row = new MeterReadingRowViewModel
                {
                    ContractId = contract.Id,
                    ReadingId = existingThisPeriod?.Id,
                    RoomCode = contract.Room?.RoomCode ?? "",
                    TenantName = contract.Tenant?.FullName ?? "",
                    ElectricityOld = latest?.ElectricityNew ?? 0,
                    WaterOld = latest?.WaterNew ?? 0,
                    IsFirstReading = latest == null,
                    AlreadyRecorded = existingThisPeriod != null,
                    PreviousElectricity = latest?.ElectricityNew - latest?.ElectricityOld,
                    PreviousWater = latest?.WaterNew - latest?.WaterOld
                };

                if (existingThisPeriod != null)
                {
                    row.ElectricityOld = existingThisPeriod.ElectricityOld;
                    row.WaterOld = existingThisPeriod.WaterOld;
                    row.ElectricityNew = existingThisPeriod.ElectricityNew;
                    row.WaterNew = existingThisPeriod.WaterNew;
                }

                model.Rows.Add(row);
            }

            return model;
        }

        public async Task<(bool Success, List<string> Errors)> SaveBatchAsync(MeterReadingBatchViewModel model)
        {
            var errors = new List<string>();
            // Không tin cờ gửi từ trình duyệt: cách tính nước lấy lại theo ngày ghi là hôm nay (CR-09)
            var property = await _propertyRepository.GetCurrentAsync();
            var waterMetered = WaterMeteredOn(await _serviceTypeRepository.GetMeteredAsync(property.Id, MeterKind.Nuoc), DateTime.Today);

            foreach (var row in model.Rows)
            {
                if (row.AlreadyRecorded)
                    continue; // Bỏ qua dòng đã có dữ liệu kỳ này (chống ghi trùng)

                if (row.ElectricityNew == null || (waterMetered && row.WaterNew == null))
                    continue; // Bỏ qua dòng chưa nhập (cho phép nhập không đủ 4 phòng cùng lúc)

                var contract = await _contractRepository.GetByIdAsync(row.ContractId);
                if (contract == null || contract.Status != ContractStatus.Active) continue;
                // Không tin cờ "đã ghi" gửi từ trình duyệt: mỗi kỳ một lần (BR33)
                if (await _meterReadingRepository.GetByContractAndPeriodAsync(contract.Id, model.Period) != null) continue;

                // Số cũ lấy lại từ dữ liệu của phòng, không tin số cũ gửi lên từ trình duyệt
                var previous = await _meterReadingRepository.GetLatestBeforeAsync(contract.RoomId, model.Period, contract.Id);
                if (previous != null)
                {
                    row.ElectricityOld = previous.ElectricityNew;
                    row.WaterOld = previous.WaterNew;
                }

                // Nước tính theo người: giữ nguyên số nước của phòng để khi quay lại tính theo đồng hồ vẫn nối được (BR32)
                if (!waterMetered)
                {
                    if (previous == null) row.WaterOld = 0;
                    row.WaterNew = row.WaterOld;
                }

                // NFR-04: bắt buộc validate lại ở Server, không tin tưởng riêng client-side
                if (row.ElectricityNew < row.ElectricityOld)
                {
                    errors.Add($"Phòng {row.RoomCode}: Số điện mới ({row.ElectricityNew}) " +
                               $"không được nhỏ hơn số cũ ({row.ElectricityOld})");
                    continue;
                }

                if (row.WaterNew < row.WaterOld)
                {
                    errors.Add($"Phòng {row.RoomCode}: Số nước mới ({row.WaterNew}) " +
                               $"không được nhỏ hơn số cũ ({row.WaterOld})");
                    continue;
                }

                var reading = new MeterReading
                {
                    ContractId = row.ContractId,
                    Period = model.Period,
                    ElectricityOld = row.ElectricityOld,
                    ElectricityNew = row.ElectricityNew.Value,
                    WaterOld = row.WaterOld,
                    WaterNew = row.WaterNew ?? row.WaterOld
                };

                await _meterReadingRepository.AddAsync(reading);
            }

            return (errors.Count == 0, errors);
        }

        public async Task<MeterAdjustInput?> PrepareAdjustAsync(int id)
        {
            var reading = await _meterReadingRepository.GetByIdAsync(id);
            if (reading == null) return null;

            var model = new MeterAdjustInput
            {
                Id = id,
                Reading = reading,
                ElectricityOld = reading.ElectricityOld,
                ElectricityNew = reading.ElectricityNew,
                WaterOld = reading.WaterOld,
                WaterNew = reading.WaterNew,
                WaterMetered = await WaterMeteredOnAsync(reading.RecordedAt)
            };
            await CheckAdjustAsync(model, reading);
            return model;
        }

        public async Task<(bool Success, string? Error)> AdjustAsync(MeterAdjustInput input)
        {
            var reading = await _meterReadingRepository.GetByIdAsync(input.Id);
            if (reading == null) return (false, "Không tìm thấy lần ghi chỉ số");

            await CheckAdjustAsync(input, reading);
            if (input.Blocker != null) return (false, input.Blocker);
            if (string.IsNullOrWhiteSpace(input.Reason)) return (false, "Ghi lý do sửa");

            // Nước tính theo người vào ngày ghi thì không có số nước để sửa (CR-09)
            if (!await WaterMeteredOnAsync(reading.RecordedAt))
            {
                input.WaterOld = reading.WaterOld;
                input.WaterNew = reading.WaterNew;
            }

            // Số cũ nối từ kỳ trước nên chỉ sửa được ở lần ghi đầu tiên của phòng (BR32)
            var electricityOld = input.CanEditOld ? input.ElectricityOld : reading.ElectricityOld;
            var waterOld = input.CanEditOld ? input.WaterOld : reading.WaterOld;
            if (input.ElectricityNew < electricityOld) return (false, $"Số điện mới không được nhỏ hơn số cũ ({electricityOld:0.##})");
            if (input.WaterNew < waterOld) return (false, $"Số nước mới không được nhỏ hơn số cũ ({waterOld:0.##})");
            if (electricityOld == reading.ElectricityOld && input.ElectricityNew == reading.ElectricityNew
                && waterOld == reading.WaterOld && input.WaterNew == reading.WaterNew)
                return (false, "Chưa có số nào thay đổi");

            reading.Adjustments.Add(new MeterReadingAdjustment
            {
                OldElectricityOld = reading.ElectricityOld,
                OldElectricityNew = reading.ElectricityNew,
                OldWaterOld = reading.WaterOld,
                OldWaterNew = reading.WaterNew,
                Reason = input.Reason.Trim()
            });
            reading.ElectricityOld = electricityOld;
            reading.ElectricityNew = input.ElectricityNew;
            reading.WaterOld = waterOld;
            reading.WaterNew = input.WaterNew;
            await _meterReadingRepository.SaveAsync();
            return (true, null);
        }

        private static bool WaterMeteredOn(ServiceType? water, DateTime date) => water?.IsMeteredOn(date) ?? true;

        private async Task<bool> WaterMeteredOnAsync(DateTime date)
        {
            var property = await _propertyRepository.GetCurrentAsync();
            return WaterMeteredOn(await _serviceTypeRepository.GetMeteredAsync(property.Id, MeterKind.Nuoc), date);
        }

        // BR35: đã lập hóa đơn thì phải hủy hóa đơn trước; chỉ sửa lần ghi gần nhất của phòng
        private async Task CheckAdjustAsync(MeterAdjustInput model, MeterReading reading)
        {
            var roomId = reading.Contract!.RoomId;
            var latest = (await _meterReadingRepository.GetByRoomAsync(roomId)).First();
            model.CanEditOld = await _meterReadingRepository.GetLatestBeforeAsync(roomId, reading.Period, reading.ContractId) == null;

            if (latest.Id != reading.Id)
                model.Blocker = $"Chỉ sửa được lần ghi gần nhất của phòng ({DisplayText.PeriodName(latest.Period)}), vì số cũ của kỳ sau nối từ kỳ này";
            else if (await _meterReadingRepository.HasActiveInvoiceAsync(reading.ContractId, reading.Period))
                model.Blocker = $"Đã lập hóa đơn {DisplayText.PeriodName(reading.Period)} theo chỉ số này. Hủy hóa đơn đó trước rồi sửa";
        }
    }
}
