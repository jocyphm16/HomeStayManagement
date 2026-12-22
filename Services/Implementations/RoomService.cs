using NhaTroManagement.Models.Entities;
using NhaTroManagement.Models.ViewModels;
using NhaTroManagement.Repositories.Interfaces;
using NhaTroManagement.Services.Interfaces;

namespace NhaTroManagement.Services.Implementations
{
    public class RoomService : IRoomService
    {
        private readonly IRoomRepository _roomRepository;
        private readonly IContractRepository _contractRepository;
        private readonly IInvoiceRepository _invoiceRepository;
        private readonly IPropertyRepository _propertyRepository;
        private readonly IAssetRepository _assetRepository;
        private readonly IRepairRepository _repairRepository;
        private readonly IMeterReadingRepository _meterReadingRepository;
        private readonly IServiceTypeRepository _serviceTypeRepository;

        public RoomService(
            IRoomRepository roomRepository,
            IContractRepository contractRepository,
            IInvoiceRepository invoiceRepository,
            IPropertyRepository propertyRepository,
            IAssetRepository assetRepository,
            IRepairRepository repairRepository,
            IMeterReadingRepository meterReadingRepository,
            IServiceTypeRepository serviceTypeRepository)
        {
            _roomRepository = roomRepository;
            _contractRepository = contractRepository;
            _invoiceRepository = invoiceRepository;
            _propertyRepository = propertyRepository;
            _assetRepository = assetRepository;
            _repairRepository = repairRepository;
            _meterReadingRepository = meterReadingRepository;
            _serviceTypeRepository = serviceTypeRepository;
        }

        public async Task<List<RoomListItem>> GetListAsync()
        {
            var rooms = await _roomRepository.GetAllAsync();
            var active = (await _contractRepository.GetAllAsync()).Where(c => c.Status == ContractStatus.Active).ToList();
            var unpaid = await _invoiceRepository.GetAllUnpaidAsync();

            return rooms.Select(room =>
            {
                var contract = active.FirstOrDefault(c => c.RoomId == room.Id);
                return new RoomListItem
                {
                    Room = room,
                    Contract = contract,
                    Debt = unpaid.Where(i => i.ContractId == contract?.Id).Sum(i => i.TotalAmount - i.PaidAmount)
                };
            }).ToList();
        }

        public async Task<RoomDetailsViewModel?> GetDetailsAsync(int id)
        {
            var room = await _roomRepository.GetByIdAsync(id);
            if (room == null) return null;

            var contracts = (await _contractRepository.GetAllAsync())
                .Where(c => c.RoomId == id)
                .OrderByDescending(c => c.StartDate)
                .ToList();
            var invoices = (await _invoiceRepository.GetAllAsync())
                .Where(i => i.Contract?.RoomId == id && i.Status != InvoiceStatus.Cancelled)
                .ToList();
            var current = contracts.FirstOrDefault(c => c.Status == ContractStatus.Active);

            return new RoomDetailsViewModel
            {
                Room = room,
                Contract = current,
                Contracts = contracts,
                Invoices = invoices.Take(12).ToList(),
                Assets = await _assetRepository.GetByRoomAsync(id),
                Repairs = await _repairRepository.GetByRoomAsync(id),
                Readings = (await _meterReadingRepository.GetByRoomAsync(id)).Take(12).ToList(),
                Water = await _serviceTypeRepository.GetMeteredAsync((await _propertyRepository.GetCurrentAsync()).Id, MeterKind.Nuoc),
                Debt = invoices
                    .Where(i => i.ContractId == current?.Id && i.Status != InvoiceStatus.DaThuDu)
                    .Sum(i => i.TotalAmount - i.PaidAmount)
            };
        }

        public async Task<List<Room>> GetAllAsync() => await _roomRepository.GetAllAsync();

        public async Task<Room?> GetByIdAsync(int id) => await _roomRepository.GetByIdAsync(id);

        public async Task<(bool Success, string? Error)> CreateAsync(Room room)
        {
            room.RoomCode = room.RoomCode.Trim();
            room.PropertyId = (await _propertyRepository.GetCurrentAsync()).Id;
            if (await _roomRepository.ExistsByCodeAsync(room.PropertyId, room.RoomCode))
                return (false, $"Mã phòng '{room.RoomCode}' đã tồn tại");

            await _roomRepository.AddAsync(room);
            return (true, null);
        }

        public async Task<(bool Success, string? Error)> UpdateAsync(
            int id, string roomCode, decimal area, decimal baseRent, RoomStatus? status)
        {
            var room = await _roomRepository.GetByIdAsync(id);
            if (room == null) return (false, "Phòng không tồn tại");

            roomCode = roomCode.Trim();
            if (await _roomRepository.ExistsByCodeAsync(room.PropertyId, roomCode, id))
                return (false, $"Mã phòng '{roomCode}' đã tồn tại");

            // Trạng thái đang thuê chỉ đổi khi lập hoặc thanh lý hợp đồng (BR05, BR06, BR07)
            var canChange = room.Status is RoomStatus.Trong or RoomStatus.DangSuaChua;
            if (canChange && status is RoomStatus.Trong or RoomStatus.DangSuaChua)
                room.Status = status.Value;

            room.RoomCode = roomCode;
            room.Area = area;
            room.BaseRent = baseRent;
            await _roomRepository.UpdateAsync(room);
            return (true, null);
        }

        public async Task<(bool Success, string? Error)> RetireAsync(int id)
        {
            var room = await _roomRepository.GetByIdAsync(id);
            if (room == null) return (false, "Phòng không tồn tại");
            if (room.Status == RoomStatus.DangThue || await _contractRepository.GetActiveByRoomIdAsync(id) != null)
                return (false, "Phòng đang có khách, phải làm trả phòng trước");

            await _roomRepository.UpdateStatusAsync(id, RoomStatus.NgungSuDung);
            return (true, null);
        }

        public async Task<(bool Success, string? Error)> RestoreAsync(int id)
        {
            var room = await _roomRepository.GetByIdAsync(id);
            if (room == null) return (false, "Phòng không tồn tại");
            if (room.Status != RoomStatus.NgungSuDung) return (false, "Phòng này đang được sử dụng");

            await _roomRepository.UpdateStatusAsync(id, RoomStatus.Trong);
            return (true, null);
        }

        // Chỉ xóa được phòng chưa từng có hợp đồng, ví dụ nhập nhầm (BR09)
        public async Task<(bool Success, string? Error)> DeleteAsync(int id)
        {
            var room = await _roomRepository.GetByIdAsync(id);
            if (room == null) return (false, "Phòng không tồn tại");
            if (await _roomRepository.HasContractsAsync(id))
                return (false, "Phòng đã từng có hợp đồng nên không xóa được, chỉ ngừng sử dụng");

            await _roomRepository.DeleteAsync(room);
            return (true, null);
        }
    }
}
