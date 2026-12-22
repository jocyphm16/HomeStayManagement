using Microsoft.AspNetCore.WebUtilities;
using Npgsql;

namespace NhaTroManagement.Data
{
    // Nhận chuỗi kết nối ở cả hai dạng:
    //  - Dạng của Npgsql: Host=...;Database=...;Username=...;Password=...
    //  - Dạng URL mà Neon, Render... cung cấp: postgresql://user:pass@host/db?sslmode=require
    public static class PostgresConnection
    {
        public static string Normalize(string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new InvalidOperationException(
                    "Chưa cấu hình chuỗi kết nối PostgreSQL. Đặt biến môi trường ConnectionStrings__DefaultConnection.");

            value = value.Trim();
            var isUrl = value.StartsWith("postgresql://", StringComparison.OrdinalIgnoreCase)
                        || value.StartsWith("postgres://", StringComparison.OrdinalIgnoreCase);

            var builder = isUrl ? FromUrl(value) : new NpgsqlConnectionStringBuilder(value);

            // Database miễn phí tự ngủ sau vài phút không dùng và cắt các kết nối đang mở.
            // Bỏ kết nối rảnh sớm hơn mốc đó để không dùng lại một kết nối đã chết.
            if (builder.ConnectionIdleLifetime == 300)
                builder.ConnectionIdleLifetime = 60;

            return builder.ConnectionString;
        }

        private static NpgsqlConnectionStringBuilder FromUrl(string url)
        {
            var uri = new Uri(url);
            var userInfo = uri.UserInfo.Split(':', 2);

            var builder = new NpgsqlConnectionStringBuilder
            {
                Host = uri.Host,
                Port = uri.Port > 0 ? uri.Port : 5432,
                Database = Uri.UnescapeDataString(uri.AbsolutePath.TrimStart('/')),
                Username = Uri.UnescapeDataString(userInfo[0]),
                Password = userInfo.Length > 1 ? Uri.UnescapeDataString(userInfo[1]) : null
            };

            var query = QueryHelpers.ParseQuery(uri.Query);
            if (query.TryGetValue("sslmode", out var sslMode))
                builder.SslMode = Enum.Parse<SslMode>(sslMode.ToString().Replace("-", ""), ignoreCase: true);
            if (query.TryGetValue("channel_binding", out var channelBinding))
                builder.ChannelBinding = Enum.Parse<ChannelBinding>(channelBinding.ToString(), ignoreCase: true);

            return builder;
        }
    }
}
