namespace NhaTroManagement.Models.Entities
{
    // Người ở cùng, không gồm người đại diện. Rời đi thì ghi ngày đi, không xóa (BR10, BR13).
    public class ContractOccupant
    {
        public int Id { get; set; }

        public int ContractId { get; set; }
        public Contract? Contract { get; set; }

        public int TenantId { get; set; }
        public Tenant? Tenant { get; set; }

        public DateTime MoveInDate { get; set; }
        public DateTime? MoveOutDate { get; set; }

        // Ngày đi vẫn tính là còn ở
        public bool IsPresentOn(DateTime date) =>
            MoveInDate.Date <= date.Date && (MoveOutDate == null || MoveOutDate.Value.Date >= date.Date);
    }
}
