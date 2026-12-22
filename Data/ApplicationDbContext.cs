using Microsoft.EntityFrameworkCore;
using NhaTroManagement.Models.Entities;
namespace NhaTroManagement.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // Sprint 1 sẽ thêm: public DbSet<User> Users { get; set; }
        public DbSet<User> Users { get; set; }
        // Sprint 2 sẽ thêm: public DbSet<Room> Rooms { get; set; }
        public DbSet<Room> Rooms { get; set; }

        protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
        {
            // Ứng dụng dùng giờ Việt Nam (DateTime.Now, ngày nhập từ form), không dùng giờ UTC.
            // Kiểu mặc định của Npgsql (timestamp with time zone) chỉ nhận UTC và sẽ báo lỗi khi ghi.
            configurationBuilder.Properties<DateTime>().HaveColumnType("timestamp without time zone");

            // Giữ đúng độ chính xác của bản SQL Server cũ
            configurationBuilder.Properties<decimal>().HavePrecision(18, 2);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Mã phòng chỉ cần không trùng trong cùng một cơ sở (BR04)
            modelBuilder.Entity<Room>()
                .HasIndex(r => new { r.PropertyId, r.RoomCode })
                .IsUnique();

            modelBuilder.Entity<Room>()
                .HasOne(r => r.Property)
                .WithMany()
                .HasForeignKey(r => r.PropertyId)
                .OnDelete(DeleteBehavior.Restrict);

            // Một phòng chỉ có một hợp đồng hiệu lực tại một thời điểm (BR11)
            modelBuilder.Entity<Contract>()
                .HasIndex(c => c.RoomId)
                .IsUnique()
                .HasDatabaseName("IX_Contracts_RoomId_Active")
                .HasFilter("\"Status\" = 0");

            modelBuilder.Entity<ContractChange>()
                .HasOne(c => c.Contract)
                .WithMany(c => c.Changes)
                .HasForeignKey(c => c.ContractId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ContractOccupant>(entity =>
            {
                entity.HasOne(o => o.Contract).WithMany(c => c.Occupants)
                    .HasForeignKey(o => o.ContractId).OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(o => o.Tenant).WithMany()
                    .HasForeignKey(o => o.TenantId).OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<HeldMoneyEntry>(entity =>
            {
                entity.HasOne(e => e.Contract).WithMany(c => c.HeldMoney)
                    .HasForeignKey(e => e.ContractId).OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(e => e.Invoice).WithMany()
                    .HasForeignKey(e => e.InvoiceId).OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<ServiceType>(entity =>
            {
                entity.HasOne(s => s.Property).WithMany()
                    .HasForeignKey(s => s.PropertyId).OnDelete(DeleteBehavior.Restrict);
                // Mỗi cơ sở chỉ có một dịch vụ điện và một dịch vụ nước theo đồng hồ
                entity.HasIndex(s => new { s.PropertyId, s.Meter }).IsUnique().HasFilter("\"Meter\" IS NOT NULL");
            });

            modelBuilder.Entity<ServicePrice>()
                .HasOne(p => p.ServiceType).WithMany(s => s.Prices)
                .HasForeignKey(p => p.ServiceTypeId).OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ServiceRegistration>(entity =>
            {
                entity.HasOne(r => r.Contract).WithMany(c => c.Services)
                    .HasForeignKey(r => r.ContractId).OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(r => r.ServiceType).WithMany()
                    .HasForeignKey(r => r.ServiceTypeId).OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<MeterReadingAdjustment>()
                .HasOne(a => a.MeterReading).WithMany(m => m.Adjustments)
                .HasForeignKey(a => a.MeterReadingId).OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<RoomAsset>()
                .HasOne(a => a.Room).WithMany()
                .HasForeignKey(a => a.RoomId).OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Handover>(entity =>
            {
                entity.HasOne(h => h.Contract).WithMany(c => c.Handovers)
                    .HasForeignKey(h => h.ContractId).OnDelete(DeleteBehavior.Restrict);
                // Mỗi hợp đồng có một biên bản nhận phòng và một biên bản trả phòng
                entity.HasIndex(h => new { h.ContractId, h.Type }).IsUnique();
            });

            modelBuilder.Entity<HandoverItem>(entity =>
            {
                entity.HasOne(i => i.Handover).WithMany(h => h.Items)
                    .HasForeignKey(i => i.HandoverId).OnDelete(DeleteBehavior.Cascade);
                entity.HasOne(i => i.Asset).WithMany()
                    .HasForeignKey(i => i.AssetId).OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Repair>(entity =>
            {
                entity.HasOne(r => r.Room).WithMany()
                    .HasForeignKey(r => r.RoomId).OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(r => r.Asset).WithMany()
                    .HasForeignKey(r => r.AssetId).OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<InvoiceDetail>()
                .HasOne(d => d.Repair).WithMany()
                .HasForeignKey(d => d.RepairId).OnDelete(DeleteBehavior.Restrict);

            // Một mã giao dịch chỉ ghi một lần (BR50); khoản đã hủy thì không tính
            modelBuilder.Entity<Payment>()
                .HasIndex(p => p.TransactionCode).IsUnique()
                .HasFilter("\"TransactionCode\" IS NOT NULL AND \"CancelledAt\" IS NULL");

            //S6
            modelBuilder.Entity<MeterReading>()
                 .HasIndex(m => new { m.ContractId, m.Period })
                 .IsUnique();

            modelBuilder.Entity<MeterReading>()
                .HasOne(m => m.Contract)
                .WithMany()
                .HasForeignKey(m => m.ContractId)
                .OnDelete(DeleteBehavior.Restrict);

            //S7
            modelBuilder.Entity<Invoice>()
                .HasIndex(i => new { i.ContractId, i.Period })
                .IsUnique()
                // PostgreSQL tự đổi tên cột không có nháy kép thành chữ thường, nên phải ghi "Status"
                .HasFilter("\"Status\" <> 3");

            modelBuilder.Entity<Invoice>()
                .HasOne(i => i.Contract)
                .WithMany()
                .HasForeignKey(i => i.ContractId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<InvoiceDetail>()
                .HasOne(d => d.Invoice)
                .WithMany(i => i.Details)
                .HasForeignKey(d => d.InvoiceId)
                .OnDelete(DeleteBehavior.Cascade); // Xóa Invoice thì xóa luôn Details của nó

            //S8
            modelBuilder.Entity<Payment>()
                .HasOne(p => p.Invoice)
                .WithMany()
                .HasForeignKey(p => p.InvoiceId)
                .OnDelete(DeleteBehavior.Restrict);
        }


        // Các Entity khác sẽ được thêm dần theo từng Sprint tương ứng
        //Sprint 3: 
        public DbSet<Tenant> Tenants { get; set; }

        //srpint 4:
        public DbSet<Contract> Contracts { get; set; }
        public DbSet<ContractChange> ContractChanges { get; set; }
        public DbSet<ContractOccupant> ContractOccupants { get; set; }
        public DbSet<HeldMoneyEntry> HeldMoneyEntries { get; set; }
        public DbSet<Handover> Handovers { get; set; }
        public DbSet<HandoverItem> HandoverItems { get; set; }
        public DbSet<RoomAsset> RoomAssets { get; set; }
        public DbSet<Repair> Repairs { get; set; }
        public DbSet<ServiceType> ServiceTypes { get; set; }
        public DbSet<ServicePrice> ServicePrices { get; set; }
        public DbSet<ServiceRegistration> ServiceRegistrations { get; set; }
        public DbSet<MeterReadingAdjustment> MeterReadingAdjustments { get; set; }

        // Cơ sở cho thuê (trước đây là bảng SystemSettings)
        public DbSet<Property> Properties { get; set; }

        //Sprint 6: 
        public DbSet<MeterReading> MeterReadings { get; set; }

        //Sprint 7: 
        public DbSet<Invoice> Invoices { get; set; }
        public DbSet<InvoiceDetail> InvoiceDetails { get; set; }

        //Sprint 8:
        public DbSet<Payment> Payments { get; set; }

        // Khóa ký cookie, xem DatabaseXmlRepository
        public DbSet<DataProtectionKey> DataProtectionKeys { get; set; }
    }
}