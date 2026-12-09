using Microsoft.EntityFrameworkCore;
using TeaHouse.Domain.Entities;

namespace TeaHouse.DAL
{
    public class TeaHouseDbContext : DbContext
    {
        private readonly string _connectionString;

        public DbSet<User> Users { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<SalePoint> SalePoints { get; set; } // Исправлено на SalePoints
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Master> Masters { get; set; }
        public DbSet<Subscription> Subscriptions { get; set; }
        public DbSet<Ceremony> Ceremonies { get; set; }
        public DbSet<CeremonySchedule> CeremonySchedules { get; set; }
        public DbSet<Booking> Bookings { get; set; }

        public TeaHouseDbContext(string connectionString)
        {
            _connectionString = connectionString;
        }

        public TeaHouseDbContext() { }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured && !string.IsNullOrEmpty(_connectionString))
            {
                optionsBuilder.UseNpgsql(_connectionString);
            }
            else if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseNpgsql("Host=localhost;Port=5433;Database=teahouse_db;Username=postgres;Password=ваш_пароль;");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>().ToTable("users");
            modelBuilder.Entity<Product>().ToTable("products");
            modelBuilder.Entity<SalePoint>().ToTable("sale_points");
            modelBuilder.Entity<Order>().ToTable("orders");
            modelBuilder.Entity<OrderItem>().ToTable("order_items");
            modelBuilder.Entity<Category>().ToTable("categories");
            modelBuilder.Entity<Master>().ToTable("masters");
            modelBuilder.Entity<Subscription>().ToTable("subscriptions");
            modelBuilder.Entity<Ceremony>().ToTable("ceremonies");
            modelBuilder.Entity<CeremonySchedule>().ToTable("ceremony_schedules");
            modelBuilder.Entity<Booking>().ToTable("bookings");
        }
    }
}