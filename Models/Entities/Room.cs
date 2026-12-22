namespace NhaTroManagement.Models.Entities
{
    public class Room
    {
        public int Id { get; set; }

        public int PropertyId { get; set; }
        public Property? Property { get; set; }

        public string RoomCode { get; set; } = string.Empty;
        public decimal Area { get; set; }
        public decimal BaseRent { get; set; }
        public RoomStatus Status { get; set; } = RoomStatus.Trong;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? UpdatedAt { get; set; }
    }
}