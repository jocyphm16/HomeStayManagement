namespace NhaTroManagement.Helpers
{
    public static class VietQrBankList
    {
        // Mã BIN theo chuẩn NAPAS — dữ liệu công khai, không phải thông tin riêng của người dùng
        public static readonly Dictionary<string, string> Banks = new()
        {
            { "970436", "Vietcombank" },
            { "970418", "BIDV" },
            { "970405", "Agribank" },
            { "970415", "VietinBank" }
        };
    }
}