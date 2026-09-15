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

        public MeterReadingService(
            IMeterReadingRepository meterReadingRepository,
            IContractRepository contractRepository)
        {
            _meterReadingRepository = meterReadingRepository;
            _contractRepository = contractRepository;
        }

        public async Task<MeterReadingBatchViewModel> PrepareBatchFormAsync(string period)
        {
            var allContracts = await _contractRepository.GetAllAsync();
            var activeContracts = allContracts
                .Where(c => c.Status == ContractStatus.Active)
                .ToList();

            var model = new MeterReadingBatchViewModel { Period = period };

            foreach (var contract in activeContracts)
            {
                var latest = await _meterReadingRepository.GetLatestByContractIdAsync(contract.Id);
                var existingThisPeriod = await _meterReadingRepository
                    .GetByContractAndPeriodAsync(contract.Id, period);

                var row = new MeterReadingRowViewModel
                {
                    ContractId = contract.Id,
                    RoomCode = contract.Room?.RoomCode ?? "",
                    TenantName = contract.Tenant?.FullName ?? "",
                    ElectricityOld = latest?.ElectricityNew ?? 0,
                    WaterOld = latest?.WaterNew ?? 0,
                    IsFirstReading = latest == null,
                    AlreadyRecorded = existingThisPeriod != null
                };

                if (existingThisPeriod != null)
                {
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

            foreach (var row in model.Rows)
            {
                if (row.AlreadyRecorded)
                    continue; // Bỏ qua dòng đã có dữ liệu kỳ này (chống ghi trùng)

                if (row.ElectricityNew == null || row.WaterNew == null)
                    continue; // Bỏ qua dòng chưa nhập (cho phép nhập không đủ 4 phòng cùng lúc)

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
                    WaterNew = row.WaterNew.Value
                };

                await _meterReadingRepository.AddAsync(reading);
            }

            return (errors.Count == 0, errors);
        }
    }
}