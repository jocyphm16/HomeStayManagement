using NhaTroManagement.Models.Entities;
using NhaTroManagement.Models.ViewModels;
using NhaTroManagement.Repositories.Interfaces;
using NhaTroManagement.Services.Interfaces;

namespace NhaTroManagement.Services.Implementations
{
    public class HandoverService : IHandoverService
    {
        private readonly IHandoverRepository _handoverRepository;
        private readonly IContractRepository _contractRepository;
        private readonly IAssetRepository _assetRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IServiceTypeRepository _serviceTypeRepository;
        private readonly IPropertyRepository _propertyRepository;

        public HandoverService(
            IHandoverRepository handoverRepository,
            IContractRepository contractRepository,
            IAssetRepository assetRepository,
            IUnitOfWork unitOfWork,
            IServiceTypeRepository serviceTypeRepository,
            IPropertyRepository propertyRepository)
        {
            _handoverRepository = handoverRepository;
            _contractRepository = contractRepository;
            _assetRepository = assetRepository;
            _unitOfWork = unitOfWork;
            _serviceTypeRepository = serviceTypeRepository;
            _propertyRepository = propertyRepository;
        }

        // Nước tính theo người vào ngày đó thì biên bản không cần chỉ số nước (CR-09)
        public async Task<bool> IsWaterMeteredOnAsync(DateTime date)
        {
            var property = await _propertyRepository.GetCurrentAsync();
            return (await _serviceTypeRepository.GetMeteredAsync(property.Id, MeterKind.Nuoc))?.IsMeteredOn(date) ?? true;
        }

        public async Task<Handover?> GetAsync(int contractId, HandoverType type) =>
            await _handoverRepository.GetAsync(contractId, type);

        public async Task<HandoverFormViewModel?> PrepareAsync(int contractId, HandoverType type)
        {
            var contract = await _contractRepository.GetByIdAsync(contractId);
            if (contract == null) return null;

            var existing = contract.Handovers.FirstOrDefault(h => h.Type == type);
            var moveIn = contract.Handovers.FirstOrDefault(h => h.Type == HandoverType.NhanPhong);
            var assets = (await _assetRepository.GetByRoomAsync(contract.RoomId)).Where(a => a.IsInUse).ToList();

            var model = new HandoverFormViewModel
            {
                ContractId = contractId,
                Type = type,
                Contract = contract,
                Exists = existing != null,
                HasMoveIn = moveIn != null
            };

            if (existing != null)
            {
                model.Date = existing.Date;
                model.ElectricityIndex = existing.ElectricityIndex;
                model.WaterIndex = existing.WaterIndex;
                model.Note = existing.Note;
                model.Items = existing.Items.OrderBy(i => i.Id).Select(i => new HandoverItemInput
                {
                    AssetId = i.AssetId,
                    AssetName = i.AssetName,
                    Quantity = i.Quantity,
                    CompensationValue = assets.FirstOrDefault(a => a.Id == i.AssetId)?.CompensationValue ?? 0,
                    Condition = i.Condition,
                    AffectedQuantity = i.AffectedQuantity,
                    TenantAtFault = i.TenantAtFault,
                    Compensation = i.Compensation,
                    Note = i.Note
                }).ToList();
            }
            else
            {
                model.Date = type == HandoverType.NhanPhong && contract.StartDate > DateTime.Today.AddDays(-7)
                    ? contract.StartDate : DateTime.Today;
                await FillIndexesAsync(model, contract);
            }

            // Biên bản đã có số nước thì vẫn hiện để sửa được
            model.WaterMetered = (model.WaterIndex.HasValue && existing != null) || await IsWaterMeteredOnAsync(model.Date);
            if (!model.WaterMetered) model.WaterIndex = null;

            // Đồ thêm vào phòng sau khi lập biên bản cũng được đưa vào để kiểm
            foreach (var asset in assets.Where(a => model.Items.All(i => i.AssetId != a.Id)))
            {
                model.Items.Add(new HandoverItemInput
                {
                    AssetId = asset.Id,
                    AssetName = asset.Name,
                    Quantity = asset.Quantity,
                    CompensationValue = asset.CompensationValue,
                    Condition = asset.Condition,
                    AffectedQuantity = asset.Condition == AssetCondition.Tot ? 0 : asset.Quantity
                });
            }

            foreach (var item in model.Items)
            {
                var before = moveIn?.Items.FirstOrDefault(i => i.AssetId != null && i.AssetId == item.AssetId);
                item.MoveInCondition = type == HandoverType.TraPhong ? before?.Condition : null;
                item.MoveInNote = type == HandoverType.TraPhong ? before?.Note : null;
            }
            return model;
        }

        // Chỉ số ghi trên biên bản lấy từ dữ liệu điện nước đã có (luồng "chỉ số chốt" trong DFD 4.4)
        private async Task FillIndexesAsync(HandoverFormViewModel model, Contract contract)
        {
            MeterReading? reading;
            if (model.Type == HandoverType.TraPhong)
            {
                reading = await _handoverRepository.GetLatestReadingAsync(contract.RoomId, contract.Id);
                model.ElectricityIndex = reading?.ElectricityNew;
                model.WaterIndex = reading?.WaterNew;
                return;
            }

            reading = await _handoverRepository.GetFirstReadingAsync(contract.Id);
            if (reading != null)
            {
                model.ElectricityIndex = reading.ElectricityOld;
                model.WaterIndex = reading.WaterOld;
                return;
            }
            reading = await _handoverRepository.GetLatestReadingAsync(contract.RoomId);
            model.ElectricityIndex = reading?.ElectricityNew;
            model.WaterIndex = reading?.WaterNew;
        }

        public async Task<(bool Success, string? Error)> SaveAsync(HandoverFormViewModel input)
        {
            var contract = await _contractRepository.GetByIdAsync(input.ContractId);
            if (contract == null) return (false, "Hợp đồng không tồn tại");
            if (contract.Status != ContractStatus.Active) return (false, "Hợp đồng đã kết thúc, không sửa biên bản được nữa");
            if (input.Date.Date > DateTime.Today) return (false, "Ngày lập biên bản không được ở tương lai");

            var assets = (await _assetRepository.GetByRoomAsync(contract.RoomId)).ToDictionary(a => a.Id);
            var isMoveOut = input.Type == HandoverType.TraPhong;
            var items = new List<HandoverItem>();
            foreach (var row in input.Items)
            {
                var asset = row.AssetId is int id && assets.TryGetValue(id, out var a) ? a : null;
                if (asset == null) continue;   // Món đồ không thuộc phòng này

                var item = new HandoverItem
                {
                    AssetId = asset.Id,
                    AssetName = asset.Name,
                    Quantity = asset.Quantity,
                    Condition = row.Condition,
                    Note = string.IsNullOrWhiteSpace(row.Note) ? null : row.Note.Trim()
                };
                if (row.Condition != AssetCondition.Tot)
                {
                    if (row.AffectedQuantity < 1 || row.AffectedQuantity > asset.Quantity)
                        return (false, $"{asset.Name}: số cái hỏng hoặc mất phải từ 1 đến {asset.Quantity}");
                    item.AffectedQuantity = row.AffectedQuantity;

                    // Chỉ biên bản trả phòng mới tính đền bù, và chỉ khi do khách (không phải hao mòn)
                    if (isMoveOut && row.TenantAtFault)
                    {
                        if (row.Compensation < 0) return (false, $"{asset.Name}: tiền đền không hợp lệ");
                        item.TenantAtFault = true;
                        item.Compensation = row.Compensation;
                    }
                }
                items.Add(item);
            }

            var handover = contract.Handovers.FirstOrDefault(h => h.Type == input.Type);
            await _unitOfWork.InTransactionAsync(async () =>
            {
                if (handover == null)
                {
                    handover = new Handover { ContractId = contract.Id, Type = input.Type };
                    contract.Handovers.Add(handover);
                }
                else
                {
                    handover.Items.Clear();
                    handover.UpdatedAt = DateTime.Now;
                }

                handover.Date = input.Date.Date;
                handover.ElectricityIndex = input.ElectricityIndex;
                handover.WaterIndex = input.WaterIndex;
                handover.Note = string.IsNullOrWhiteSpace(input.Note) ? null : input.Note.Trim();
                handover.Items.AddRange(items);

                // Kiểm kê xong thì cập nhật tình trạng hiện tại của từng món (2.3.2)
                foreach (var item in items) assets[item.AssetId!.Value].Condition = item.Condition;

                await _contractRepository.UpdateAsync(contract);
            });
            return (true, null);
        }
    }
}
