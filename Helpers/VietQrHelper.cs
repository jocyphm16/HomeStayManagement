using System.Globalization;
using System.Text;

namespace NhaTroManagement.Helpers
{
    public static class VietQrHelper
    {
        private static string TLV(string tag, string value) => $"{tag}{value.Length:D2}{value}";

        private static string RemoveDiacritics(string text)
        {
            var normalized = text.Normalize(NormalizationForm.FormD);
            var sb = new StringBuilder();
            foreach (var c in normalized)
            {
                var category = CharUnicodeInfo.GetUnicodeCategory(c);
                if (category != UnicodeCategory.NonSpacingMark)
                    sb.Append(c);
            }
            return sb.ToString().Replace('đ', 'd').Replace('Đ', 'D');
        }

        private static string ComputeCrc16(string input)
        {
            ushort crc = 0xFFFF;
            foreach (char c in input)
            {
                crc ^= (ushort)(c << 8);
                for (int i = 0; i < 8; i++)
                {
                    crc = (crc & 0x8000) != 0
                        ? (ushort)((crc << 1) ^ 0x1021)
                        : (ushort)(crc << 1);
                }
            }
            return crc.ToString("X4");
        }

        // Sinh chuỗi payload chuẩn VietQR (NAPAS 247) — dùng để tạo QR chuyển khoản
        public static string BuildPayload(string bankBin, string accountNumber, string accountHolderName,
            decimal amount, string addInfo)
        {
            var beneficiaryOrg = TLV("00", bankBin) + TLV("01", accountNumber);
            var acctInfoContent = TLV("00", "A000000727") + TLV("01", beneficiaryOrg) + TLV("02", "QRIBFTTA");
            var field38 = TLV("38", acctInfoContent);

            var merchantName = RemoveDiacritics(accountHolderName ?? "").ToUpperInvariant();
            merchantName = new string(merchantName.Where(c => char.IsLetterOrDigit(c) || c == ' ').ToArray());
            if (string.IsNullOrWhiteSpace(merchantName)) merchantName = "NGUOI BAN";
            if (merchantName.Length > 25) merchantName = merchantName[..25];

            var safeAddInfo = RemoveDiacritics(addInfo ?? "");
            safeAddInfo = new string(safeAddInfo.Where(c => char.IsLetterOrDigit(c) || c == ' ' || c == '-').ToArray());
            if (safeAddInfo.Length > 25) safeAddInfo = safeAddInfo[..25];

            var amountStr = ((long)amount).ToString(CultureInfo.InvariantCulture);

            var sb = new StringBuilder();
            sb.Append(TLV("00", "01"));
            sb.Append(TLV("01", "12")); // Dynamic QR — có kèm số tiền cụ thể
            sb.Append(field38);
            sb.Append(TLV("52", "0000"));
            sb.Append(TLV("53", "704")); // VND
            sb.Append(TLV("54", amountStr));
            sb.Append(TLV("58", "VN"));
            sb.Append(TLV("59", merchantName));
            sb.Append(TLV("60", "VIETNAM"));
            sb.Append(TLV("62", TLV("08", safeAddInfo)));
            sb.Append("6304");

            var crc = ComputeCrc16(sb.ToString());
            sb.Append(crc);
            return sb.ToString();
        }

        // Sinh ảnh PNG (byte[]) từ payload — chạy hoàn toàn offline, không gọi API ngoài
        public static byte[] GeneratePng(string payload)
        {
            using var qrGenerator = new QRCoder.QRCodeGenerator();
            using var qrCodeData = qrGenerator.CreateQrCode(payload, QRCoder.QRCodeGenerator.ECCLevel.M);
            var pngQr = new QRCoder.PngByteQRCode(qrCodeData);
            return pngQr.GetGraphic(10);
        }
    }
}