using Microsoft.EntityFrameworkCore;

namespace Lab3AutoService.Models
{
    public class MobileContext : DbContext
    {
        public MobileContext(DbContextOptions<MobileContext> options) : base(options)
        {
            //Database.EnsureCreated(); Створює БД автоматично, якщо її ще немає
        }

        public DbSet<Car> Cars { get; set; }
        public DbSet<WorkOrder> WorkOrders { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    modelBuilder.Entity<WorkOrder>()
        .Property(w => w.Price)
        .HasColumnType("decimal(18,2)"); // Встановлює точність для валюти

    modelBuilder.Entity<Car>().HasData(
        new Car { Id = 1, Brand = "Audi A6", LicensePlate = "AA0001BB" },
        new Car { Id = 2, Brand = "BMW M5", LicensePlate = "BC2222CC" },
        new Car { Id = 3, Brand = "Mercedes-Benz E-Class", LicensePlate = "AI3333EE" },
        new Car { Id = 4, Brand = "Tesla Model 3", LicensePlate = "BH4444TT" },
        new Car { Id = 5, Brand = "Volkswagen Golf", LicensePlate = "AM5555GG" },
        new Car { Id = 6, Brand = "Ford Mustang", LicensePlate = "AE6666FF" }
    );
}
    }
}