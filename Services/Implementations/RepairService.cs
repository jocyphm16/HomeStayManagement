using NhaTroManagement.Models.Entities;
using NhaTroManagement.Models.ViewModels;
using NhaTroManagement.Repositories.Interfaces;
using NhaTroManagement.Services.Interfaces;

namespace NhaTroManagement.Services.Implementations
{
    public class RepairService : IRepairService
    {
        private readonly IRepairRepository _repairRepository;
        private readonly IRoomRepository _roomRepository;
        private readonly IAssetRepository _assetRepository;
        private readonly IContractRepository _contractRepository;
        private readonly IUnitOfWork _unitOfWork;

        public RepairService(
            IRepairRepository repairRepository,
            IRoomRepository roomRepository,
            IAssetRepository assetRepository,
            IContractRepository contractRepository,
            IUnitOfWork unitOfWork)
        {
            _repairRepository = repairRepository;
            _roomRepository = roomRepository;
            _assetRepository = assetRepository;
            _contractRepository = contractRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<List<Repair>> GetAllAsync() => await _repairRepository.GetAllAsync();

        public async Task<RepairDetailsViewModel?> GetDetailsAsync(int id)
        {
            var repair = await _repairRepository.GetByIdAsync(id);
            if (repair == null) return null;

            return new RepairDetailsViewModel
            {
                Repair = repair,
                IsBilled = await _repairRepository.IsBilledAsync(id),
                RoomHasTenant = await _contractRepository.GetActiveByRoomIdAsync(repair.RoomId) != null,
                Assign = new RepairAssignInput
                {
                    WorkerName = repair.WorkerName,
                    WorkerPhone = repair.WorkerPhone,
                    ScheduledDate = repair.ScheduledDate,
                    EstimatedCost = repair.EstimatedCost
                },
                Result = new RepairResultInput
                {
                    CompletedDate = repair.CompletedDate ?? DateTime.Today,
                    ActualCost = repair.ActualCost ?? repair.EstimatedCost,
                    Payer = repair.Payer,
                    Result = repair.Result
                }
            };
        }

        public async Task FillFormAsync(RepairInput input)
        {
            input.Rooms = (await _roomRepository.GetAllAsync()).Where(r => r.Status != RoomStatus.NgungSuDung)
                .OrderBy(r => r.RoomCode).ToList();
            input.Assets = new List<RoomAsset>();
            foreach (var room in input.Rooms)
                input.Assets.AddRange((await _assetRepository.GetByRoomAsync(room.Id)).Where(a => a.IsInUse));
        }

        public async Task<(int? RepairId, string? Error)> CreateAsync(RepairInput input)
        {
            var room = await _roomRepository.GetByIdAsync(input.RoomId);
            if (room == null) return (null, "Phòng không tồn tại");
            if (input.ReportedDate.Date > DateTime.Today) return (null, "Ngày báo không được ở tương lai");

            var repair = new Repair
            {
                RoomId = room.Id,
                Kind = input.Kind,
                Title = input.Title.Trim(),
                Description = Clean(input.Description),
                Source = input.Source,
                ReportedDate = input.ReportedDate.Date,
                Status = RepairStatus.MoiGhi
            };

            if (input.Kind == RepairKind.LapThem)
            {
                if (string.IsNullOrWhiteSpace(input.NewAssetName)) return (null, "Ghi tên món đồ lắp thêm");
                repair.NewAssetName = input.NewAssetName.Trim();
                repair.NewAssetQuantity = input.NewAssetQuantity is > 0 ? input.NewAssetQuantity : 1;
                repair.NewAssetValue = input.NewAssetValue ?? 0;
            }
            else if (input.AssetId is int assetId)
            {
                var asset = await _assetRepository.GetByIdAsync(assetId);
                if (asset == null || asset.RoomId != room.Id || !asset.IsInUse) return (null, "Món đồ không thuộc phòng này");
                repair.AssetId = asset.Id;
            }

            if (!input.Assign.IsEmpty) Assign(repair, input.Assign);

            if (input.AlreadyDone)
            {
                var error = await CheckResultAsync(repair, input.Result);
                if (error != null) return (null, error);
            }

            await _unitOfWork.InTransactionAsync(async () =>
            {
                await _repairRepository.AddAsync(repair);
                if (input.AlreadyDone) await CompleteAsync(repair, input.Result);
            });
            return (repair.Id, null);
        }

        public async Task<(bool Success, string? Error)> AssignAsync(int id, RepairAssignInput input)
        {
            var repair = await _repairRepository.GetByIdAsync(id);
            if (repair == null) return (false, "Không tìm thấy lần sửa chữa");
            if (!repair.IsOpen) return (false, "Việc này đã xong hoặc đã hủy");
            if (input.IsEmpty) return (false, "Nhập tên thợ, ngày hẹn hoặc chi phí dự kiến");

            Assign(repair, input);
            await _repairRepository.SaveAsync();
            return (true, null);
        }

        public async Task<(bool Success, string? Error)> SaveResultAsync(int id, RepairResultInput input)
        {
            var repair = await _repairRepository.GetByIdAsync(id);
            if (repair == null) return (false, "Không tìm thấy lần sửa chữa");
            if (repair.Status == RepairStatus.DaHuy) return (false, "Việc này đã hủy");
            // Đã tính vào hóa đơn thì không sửa được, để hóa đơn và sổ sửa chữa không lệch nhau
            if (repair.Status == RepairStatus.HoanThanh && await _repairRepository.IsBilledAsync(id))
                return (false, "Chi phí này đã tính vào hóa đơn của khách. Muốn sửa thì hủy hóa đơn đó trước");

            var error = await CheckResultAsync(repair, input);
            if (error != null) return (false, error);

            await _unitOfWork.InTransactionAsync(async () => await CompleteAsync(repair, input));
            return (true, null);
        }

        public async Task<(bool Success, string? Error)> CancelAsync(int id, string? reason)
        {
            var repair = await _repairRepository.GetByIdAsync(id);
            if (repair == null) return (false, "Không tìm thấy lần sửa chữa");
            if (!repair.IsOpen) return (false, "Chỉ hủy được việc chưa làm xong");
            if (string.IsNullOrWhiteSpace(reason)) return (false, "Nhập lý do hủy");

            repair.Status = RepairStatus.DaHuy;
            repair.CancelReason = reason.Trim();
            repair.UpdatedAt = DateTime.Now;
            await _repairRepository.SaveAsync();
            return (true, null);
        }

        private static void Assign(Repair repair, RepairAssignInput input)
        {
            repair.WorkerName = Clean(input.WorkerName);
            repair.WorkerPhone = Clean(input.WorkerPhone);
            repair.ScheduledDate = input.ScheduledDate?.Date;
            repair.EstimatedCost = input.EstimatedCost;
            if (repair.Status == RepairStatus.MoiGhi) repair.Status = RepairStatus.DangLam;
            repair.UpdatedAt = DateTime.Now;
        }

        private async Task<string?> CheckResultAsync(Repair repair, RepairResultInput input)
        {
            if (input.CompletedDate is not DateTime done) return "Nhập ngày làm xong";
            if (done.Date > DateTime.Today) return "Ngày làm xong không được ở tương lai";
            if (done.Date < repair.ReportedDate.Date) return "Ngày làm xong không được trước ngày báo";
            if (input.ActualCost < 0) return "Chi phí không hợp lệ";
            if (input.ActualCost > 0 && input.Payer == null) return "Chọn ai chịu tiền sửa chữa";

            // Khách chịu thì cộng vào hóa đơn kế tiếp, nên phòng phải đang có khách (BR58)
            if (input.ActualCost > 0 && input.Payer == RepairPayer.Khach
                && await _contractRepository.GetActiveByRoomIdAsync(repair.RoomId) == null)
                return "Phòng đang trống nên không có khách để tính tiền. Chọn chủ trọ chịu";
            return null;
        }

        private async Task CompleteAsync(Repair repair, RepairResultInput input)
        {
            var firstTime = repair.Status != RepairStatus.HoanThanh;
            repair.Status = RepairStatus.HoanThanh;
            repair.CompletedDate = input.CompletedDate!.Value.Date;
            repair.ActualCost = input.ActualCost ?? 0;
            repair.Payer = repair.ActualCost > 0 ? input.Payer : null;
            repair.Result = Clean(input.Result);
            repair.UpdatedAt = DateTime.Now;

            if (firstTime && repair.Kind == RepairKind.LapThem)
            {
                // Đồ lắp thêm vào danh sách đồ của phòng
                var asset = new RoomAsset
                {
                    RoomId = repair.RoomId,
                    Name = repair.NewAssetName!,
                    Quantity = repair.NewAssetQuantity ?? 1,
                    CompensationValue = repair.NewAssetValue ?? 0,
                    AddedDate = repair.CompletedDate.Value,
                    Note = $"Lắp thêm ngày {repair.CompletedDate:dd/MM/yyyy}"
                };
                await _assetRepository.AddAsync(asset);
                repair.AssetId = asset.Id;
            }
            else if (firstTime && repair.AssetId is int assetId && await _assetRepository.GetByIdAsync(assetId) is { } asset)
            {
                // Sửa xong thì món đồ trở lại tình trạng tốt
                asset.Condition = AssetCondition.Tot;
            }
            await _repairRepository.SaveAsync();
        }

        private static string? Clean(string? text) => string.IsNullOrWhiteSpace(text) ? null : text.Trim();
    }
}
