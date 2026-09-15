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

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Room>()
                .HasIndex(r => r.RoomCode)
                .IsUnique();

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
                .HasFilter("[Status] <> 3");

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

        //sprint 5: 
        public DbSet<SystemSettings> SystemSettings { get; set; }

        //Sprint 6: 
        public DbSet<MeterReading> MeterReadings { get; set; }

        //Sprint 7: 
        public DbSet<Invoice> Invoices { get; set; }
        public DbSet<InvoiceDetail> InvoiceDetails { get; set; }

        //Sprint 8:
        public DbSet<Payment> Payments { get; set; }
    }
}