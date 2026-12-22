namespace NhaTroManagement.Repositories.Interfaces
{
    // Gộp nhiều lần ghi thành một giao dịch: lỗi giữa chừng thì không ghi gì cả
    public interface IUnitOfWork
    {
        Task InTransactionAsync(Func<Task> work);
    }
}
