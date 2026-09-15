namespace NhaTroManagement.Models.Entities
{
    public enum ContractRenewalStatus
    {
        Pending = 0,      // Chưa tới lúc quyết định, hoặc chưa quyết định
        Renewed = 1,      // Đã xác nhận gia hạn (tạm thời, sẽ reset về Pending sau khi RenewAsync xong)
        NotRenewing = 2   // Đã xác nhận KHÔNG gia hạn -> bắt đầu trừ tạm ứng vào hóa đơn
    }
}