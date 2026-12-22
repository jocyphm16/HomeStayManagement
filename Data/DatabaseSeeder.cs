using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using NhaTroManagement.Models.Entities;

namespace NhaTroManagement.Data
{
    // Chạy mỗi lần ứng dụng khởi động: cập nhật bảng và tạo dữ liệu phải có sẵn
    public static class DatabaseSeeder
    {
        private const string LocalPassword = "Admin@123";

        public static void Run(WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            // Máy chủ miễn phí không có chỗ để chạy lệnh migration nên làm ngay ở đây
            db.Database.Migrate();

            SeedOwner(db, app);
            SeedProperty(db);
            SeedServices(db);
        }

        private static void SeedOwner(ApplicationDbContext db, WebApplication app)
        {
            var password = app.Configuration["AdminPassword"];
            var owner = db.Users.OrderBy(u => u.Id).FirstOrDefault();

            // Mất cả mật khẩu lẫn mã khôi phục: đặt AdminPassword và AdminPasswordReset=true rồi khởi động lại
            var reset = owner != null && app.Configuration.GetValue<bool>("AdminPasswordReset");
            if (owner != null && !reset) return;

            // Mật khẩu có sẵn trong mã nguồn chỉ dùng khi chạy trên máy cá nhân
            if (string.IsNullOrWhiteSpace(password))
            {
                if (!app.Environment.IsDevelopment())
                    throw new InvalidOperationException(
                        "Chưa đặt biến môi trường AdminPassword (mật khẩu cho tài khoản admin lần đầu).");
                password = LocalPassword;
            }

            if (owner == null)
            {
                owner = new User { Username = "admin", FullName = "Chủ nhà trọ" };
                db.Users.Add(owner);
            }
            owner.PasswordHash = new PasswordHasher<User>().HashPassword(owner, password);
            owner.MustChangePassword = true;
            owner.SecurityStamp = Guid.NewGuid().ToString("N");
            owner.FailedLoginCount = 0;
            owner.LockedUntil = null;
            db.SaveChanges();
        }

        private static void SeedProperty(ApplicationDbContext db)
        {
            if (db.Properties.Any()) return;

            db.Properties.Add(new Property { Name = "Nhà trọ của tôi" });
            db.SaveChanges();
        }

        // Điện theo đồng hồ, nước theo người (CR-09) và phí dịch vụ chung, giá khởi tạo theo BR29; chủ nhà trọ sửa ở trang Dịch vụ
        private static void SeedServices(ApplicationDbContext db)
        {
            var property = db.Properties.OrderBy(p => p.Id).First();
            if (db.ServiceTypes.Any(s => s.PropertyId == property.Id)) return;

            var start = new DateTime(2000, 1, 1);
            ServiceType Make(string name, ServiceChargeType type, MeterKind? meter, string unit, bool auto, int order, decimal price,
                ServiceChargeType? priceType = null) => new()
            {
                PropertyId = property.Id, Name = name, ChargeType = type, Meter = meter, Unit = unit,
                AutoAddToNewContracts = auto, SortOrder = order,
                Prices = { new ServicePrice { Price = price, EffectiveDate = start, ChargeType = priceType, Note = "Giá khởi tạo" } }
            };
            db.ServiceTypes.AddRange(
                Make("Điện", ServiceChargeType.TheoDongHo, MeterKind.Dien, "số", false, 1, 3800),
                Make("Nước", ServiceChargeType.TheoDongHo, MeterKind.Nuoc, "số", false, 2, 100000, ServiceChargeType.TheoNguoi),
                Make("Dịch vụ chung", ServiceChargeType.TheoPhong, null, "phòng", true, 3, 150000));
            db.SaveChanges();
        }
    }
}
