namespace NhaTroManagement.Models.Entities
{
    public enum RoomStatus
    {
        Trong = 0,
        DangThue = 1,
        DangSuaChua = 2,
        NgungSuDung = 3   // Phòng đã từng có hợp đồng thì không xóa, chỉ ngừng sử dụng (BR09)
    }
}