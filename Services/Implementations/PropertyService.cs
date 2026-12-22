using NhaTroManagement.Models.Entities;
using NhaTroManagement.Repositories.Interfaces;
using NhaTroManagement.Services.Interfaces;

namespace NhaTroManagement.Services.Implementations
{
    public class PropertyService : IPropertyService
    {
        private readonly IPropertyRepository _repository;

        public PropertyService(IPropertyRepository repository)
        {
            _repository = repository;
        }

        public async Task<Property> GetCurrentAsync() => await _repository.GetCurrentAsync();

        public async Task<(bool Success, string? Error)> UpdateAsync(Property property)
        {
            // Thiếu một trong ba ô thì không tạo được mã QR, nên không cho lưu dở dang
            var bank = new[] { property.BankBin, property.BankAccountNumber, property.BankAccountHolder };
            if (bank.Any(string.IsNullOrWhiteSpace) && bank.Any(b => !string.IsNullOrWhiteSpace(b)))
                return (false, "Tài khoản nhận tiền cần đủ ngân hàng, số tài khoản và tên chủ tài khoản");

            await _repository.UpdateAsync(property);
            return (true, null);
        }
    }
}
