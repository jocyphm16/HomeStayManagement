namespace NhaTroManagement.Helpers
{
    public static class TransactionCode
    {
        // Bỏ khoảng trắng, viết hoa: "ft26 156" và "FT26156" là một mã
        public static string? Normalize(string? code)
        {
            if (string.IsNullOrWhiteSpace(code)) return null;
            return new string(code.Where(c => !char.IsWhiteSpace(c)).ToArray()).ToUpperInvariant();
        }
    }
}
