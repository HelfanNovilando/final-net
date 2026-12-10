using IPhoneRental.Models;
using Microsoft.EntityFrameworkCore;
namespace IPhoneRental.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Customer> Customers { get; set; }
    public DbSet<Device> Devices { get; set; }
    public DbSet<Rental> Rentals { get; set; }
    public DbSet<AppUser> Users { get; set; }

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<Rental>().HasOne(r => r.Customer).WithMany(c => c.Rentals)
            .HasForeignKey(r => r.CustomerId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<Rental>().HasOne(r => r.Device).WithMany(d => d.Rentals)
            .HasForeignKey(r => r.DeviceId).OnDelete(DeleteBehavior.Restrict);

        b.Entity<AppUser>().Property(u => u.Email).HasMaxLength(150);
        b.Entity<AppUser>().HasIndex(u => u.Email).IsUnique();
        b.Entity<AppUser>().HasOne(u => u.Customer).WithMany()
            .HasForeignKey(u => u.CustomerId).OnDelete(DeleteBehavior.Cascade);

        b.Entity<Customer>().HasData(
            new Customer { Id = 1, FullName = "Budi Santoso", KtpNumber = "3201010101010001", Phone = "081200000001", KycStatus = "Verified" },
            new Customer { Id = 2, FullName = "Siti Aminah", KtpNumber = "3201010101010002", Phone = "081200000002", KycStatus = "Pending" });

        b.Entity<Device>().HasData(
            new Device { Id = 1, Model = "iPhone 15 Pro", Storage = "256GB", Color = "Natural Titanium", Imei = "350000000000001", DailyPrice = 150000, Deposit = 2000000, Status = "Available" },
            new Device { Id = 2, Model = "iPhone 13", Storage = "128GB", Color = "Midnight", Imei = "350000000000002", DailyPrice = 80000, Deposit = 1000000, Status = "Available" });
    }
}