using NhaTroManagement.Models.Entities;
using NhaTroManagement.Models.ViewModels;
using NhaTroManagement.Repositories.Interfaces;
using NhaTroManagement.Services.Interfaces;

namespace NhaTroManagement.Services.Implementations
{
    public class ServiceTypeService : IServiceTypeService
    {
        private readonly IServiceTypeRepository _serviceRepository;
        private readonly IPropertyRepository _propertyRepository;
        private readonly IContractRepository _contractRepository;

        public ServiceTypeService(
            IServiceTypeRepository serviceRepository,
            IPropertyRepository propertyRepository,
            IContractRepository contractRepository)
        {
            _serviceRepository = serviceRepository;
            _propertyRepository = propertyRepository;
            _contractRepository = contractRepository;
        }

        public async Task<ServiceCatalogViewModel> GetCatalogAsync()
        {
            var property = await _propertyRepository.GetCurrentAsync();
            var types = await _serviceRepository.GetAllAsync(property.Id);
            var active = (await _contractRepository.GetAllAsync()).Where(c => c.Status == ContractStatus.Active).ToList();
            return new ServiceCatalogViewModel
            {
                Types = types,
                ActiveContracts = types.ToDictionary(t => t.Id, t => t.Meter.HasValue
                    ? active.Count
                    : active.Count(c => c.Services.Any(s => s.ServiceTypeId == t.Id && s.IsActiveOn(DateTime.Today))))
            };
        }

        public async Task<List<ServiceType>> GetActiveAsync()
        {
            var property = await _propertyRepository.GetCurrentAsync();
            return (await _serviceRepository.GetAllAsync(property.Id)).Where(t => t.IsActive).ToList();
        }

        public async Task<ServiceDetailsViewModel?> GetDetailsAsync(int id)
        {
            var type = await _serviceRepository.GetByIdAsync(id);
            if (type == null) return null;

            var registrations = await _serviceRepository.GetRegistrationsAsync(id);
            var model = new ServiceDetailsViewModel { Type = type, Registrations = registrations };
            if (!type.Meter.HasValue && type.IsActive)
            {
                model.AvailableContracts = (await _contractRepository.GetAllAsync())
                    .Where(c => c.Status == ContractStatus.Active
                                && !registrations.Any(r => r.ContractId == c.Id && (r.EndDate == null || r.EndDate >= DateTime.Today)))
                    .OrderBy(c => c.Room?.RoomCode).ToList();
            }
            return model;
        }

        public async Task<(int? Id, string? Error)> SaveAsync(ServiceTypeInput input)
        {
            var property = await _propertyRepository.GetCurrentAsync();
            var name = input.Name.Trim();
            if (await _serviceRepository.NameExistsAsync(property.Id, name, input.Id))
                return (null, $"Đã có dịch vụ tên {name}");

            ServiceType? type;
            if (input.Id == 0)
            {
                // Điện, nước theo đồng hồ đã có sẵn; dịch vụ thêm mới tính theo phòng, người hoặc số lượng (BR30)
                if (input.ChargeType == ServiceChargeType.TheoDongHo) return (null, "Chọn cách tính theo phòng, theo người hoặc theo số lượng");
                if (input.Price == null) return (null, "Nhập đơn giá");
                type = new ServiceType { PropertyId = property.Id, ChargeType = input.ChargeType, SortOrder = 10 };
                type.Prices.Add(new ServicePrice { Price = input.Price.Value, EffectiveDate = input.EffectiveDate.Date });
            }
            else
            {
                type = await _serviceRepository.GetByIdAsync(input.Id);
                if (type == null) return (null, "Không tìm thấy dịch vụ");
                // Đổi cách tính làm sai các hóa đơn sẽ lập, nên chỉ đổi được khi chưa có hợp đồng nào dùng
                if (!type.Meter.HasValue && type.ChargeType != input.ChargeType)
                {
                    if (input.ChargeType == ServiceChargeType.TheoDongHo) return (null, "Chọn cách tính theo phòng, theo người hoặc theo số lượng");
                    if ((await _serviceRepository.GetRegistrationsAsync(type.Id)).Count > 0)
                        return (null, "Dịch vụ đã có hợp đồng dùng nên không đổi cách tính được. Ngừng dịch vụ này rồi thêm dịch vụ mới");
                    type.ChargeType = input.ChargeType;
                }
            }

            type.Name = name;
            type.Unit = string.IsNullOrWhiteSpace(input.Unit) ? DefaultUnit(type.ChargeType) : input.Unit.Trim();
            type.AutoAddToNewContracts = !type.Meter.HasValue && input.AutoAddToNewContracts;

            if (type.Id == 0) await _serviceRepository.AddAsync(type);
            else await _serviceRepository.SaveAsync();
            return (type.Id, null);
        }

        public async Task<(bool Success, string? Error)> AddPriceAsync(int id, ServicePriceInput input)
        {
            var type = await _serviceRepository.GetByIdAsync(id);
            if (type == null) return (false, "Không tìm thấy dịch vụ");
            if (input.Price is not decimal price || price < 0) return (false, "Nhập đơn giá");
            if (type.Prices.Any(p => p.EffectiveDate.Date == input.EffectiveDate.Date))
                return (false, $"Đã có đơn giá áp dụng từ {input.EffectiveDate:dd/MM/yyyy}. Xóa mức đó trước nếu nhập nhầm");

            type.Prices.Add(new ServicePrice
            {
                Price = price,
                EffectiveDate = input.EffectiveDate.Date,
                // Nước tính theo đồng hồ hoặc theo người từ ngày áp dụng (CR-09); điện luôn theo đồng hồ
                ChargeType = type.Meter == MeterKind.Nuoc
                    ? input.ChargeType == ServiceChargeType.TheoNguoi ? ServiceChargeType.TheoNguoi : ServiceChargeType.TheoDongHo
                    : null,
                Note = string.IsNullOrWhiteSpace(input.Note) ? null : input.Note.Trim()
            });
            await _serviceRepository.SaveAsync();
            return (true, null);
        }

        // Chỉ xóa được mức giá chưa tới ngày áp dụng: giá đã áp dụng có thể đã nằm trong hóa đơn
        public async Task<(bool Success, string? Error, int? ServiceTypeId)> DeletePriceAsync(int priceId)
        {
            var types = await _serviceRepository.GetAllAsync((await _propertyRepository.GetCurrentAsync()).Id);
            var type = types.FirstOrDefault(t => t.Prices.Any(p => p.Id == priceId));
            var price = type?.Prices.First(p => p.Id == priceId);
            if (type == null || price == null) return (false, "Không tìm thấy mức giá", null);
            if (price.EffectiveDate.Date <= DateTime.Today) return (false, "Mức giá này đã áp dụng nên không xóa được. Muốn đổi thì thêm mức giá mới", type.Id);
            if (type.Prices.Count == 1) return (false, "Dịch vụ phải có ít nhất một mức giá", type.Id);

            await _serviceRepository.DeletePriceAsync(price);
            return (true, null, type.Id);
        }

        public async Task<(bool Success, string? Error)> SetActiveAsync(int id, bool active)
        {
            var type = await _serviceRepository.GetByIdAsync(id);
            if (type == null) return (false, "Không tìm thấy dịch vụ");
            if (type.Meter.HasValue) return (false, "Điện, nước luôn được tính tiền nên không ngừng được. Nước muốn tính theo người thì đổi ở mục Đổi giá");

            type.IsActive = active;
            if (!active)
            {
                // Ngừng dịch vụ thì kết thúc mọi đăng ký từ hôm nay
                foreach (var registration in (await _serviceRepository.GetRegistrationsAsync(id)).Where(r => r.EndDate == null || r.EndDate > DateTime.Today))
                    registration.EndDate = DateTime.Today;
            }
            await _serviceRepository.SaveAsync();
            return (true, null);
        }

        public async Task<(bool Success, string? Error)> DeleteAsync(int id)
        {
            var type = await _serviceRepository.GetByIdAsync(id);
            if (type == null) return (false, "Không tìm thấy dịch vụ");
            if (type.Meter.HasValue) return (false, "Không xóa được điện, nước");
            if ((await _serviceRepository.GetRegistrationsAsync(id)).Count > 0)
                return (false, "Dịch vụ đã có hợp đồng dùng nên không xóa được, chỉ ngừng");

            await _serviceRepository.DeleteAsync(type);
            return (true, null);
        }

        public async Task<(bool Success, string? Error)> RegisterAsync(RegistrationInput input)
        {
            var contract = await _contractRepository.GetByIdAsync(input.ContractId);
            if (contract == null) return (false, "Hợp đồng không tồn tại");
            if (contract.Status != ContractStatus.Active) return (false, "Hợp đồng đã kết thúc");

            var type = await _serviceRepository.GetByIdAsync(input.ServiceTypeId);
            if (type == null || type.Meter.HasValue) return (false, "Chọn dịch vụ");
            if (!type.IsActive) return (false, $"Dịch vụ {type.Name} đã ngừng");

            var start = (input.StartDate ?? DateTime.Today).Date;
            if (start < contract.StartDate.Date) start = contract.StartDate.Date;
            if (contract.Services.Any(s => s.ServiceTypeId == type.Id && (s.EndDate == null || s.EndDate >= start)))
                return (false, $"Hợp đồng đã dùng {type.Name}. Muốn đổi số lượng thì ngừng rồi đăng ký lại");
            if (type.ChargeType == ServiceChargeType.TheoSoLuong && input.Quantity < 1)
                return (false, "Số lượng phải từ 1 trở lên");

            contract.Services.Add(new ServiceRegistration
            {
                ServiceTypeId = type.Id,
                Quantity = type.ChargeType == ServiceChargeType.TheoSoLuong ? input.Quantity : 1,
                StartDate = start
            });
            await _contractRepository.UpdateAsync(contract);
            return (true, null);
        }

        public async Task<(bool Success, string? Error, int? ContractId)> EndRegistrationAsync(int registrationId, DateTime? endDate)
        {
            var contract = (await _contractRepository.GetAllAsync()).FirstOrDefault(c => c.Services.Any(s => s.Id == registrationId));
            var registration = contract?.Services.First(s => s.Id == registrationId);
            if (contract == null || registration == null) return (false, "Không tìm thấy đăng ký", null);
            if (registration.EndDate != null && registration.EndDate <= DateTime.Today) return (false, "Đăng ký này đã ngừng", contract.Id);

            var end = (endDate ?? DateTime.Today).Date;
            if (end < registration.StartDate.Date) end = registration.StartDate.Date;
            registration.EndDate = end;
            await _contractRepository.UpdateAsync(contract);
            return (true, null, contract.Id);
        }

        public static string DefaultUnit(ServiceChargeType type) => type switch
        {
            ServiceChargeType.TheoNguoi => "người",
            ServiceChargeType.TheoSoLuong => "cái",
            ServiceChargeType.TheoDongHo => "số",
            _ => "phòng"
        };
    }
}
