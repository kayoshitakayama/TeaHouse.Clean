using Microsoft.EntityFrameworkCore;
using TeaHouse.Domain.Entities;

namespace TeaHouse.DAL
{
    // EF-контекст базы данных
    public class TeaHouseDbContext : DbContext
    {
        // конструктор для DI (AddDbContext передаёт опции)
        public TeaHouseDbContext(DbContextOptions<TeaHouseDbContext> options) : base(options) { }

        // пустой конструктор для миграций/дизайнера (если используется)
        public TeaHouseDbContext() { }

        // наборы сущностей
        public DbSet<User> Users { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<SalePoint> SalePoints { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Master> Masters { get; set; }
        public DbSet<Subscription> Subscriptions { get; set; }
        public DbSet<Ceremony> Ceremonies { get; set; }
        public DbSet<CeremonySchedule> CeremonySchedules { get; set; }
        public DbSet<Booking> Bookings { get; set; }

        // маппинг сущностей на таблицы (Fluent API — вся конфигурация EF в DAL)
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>(e =>
            {
                e.ToTable("users");
                e.HasKey(x => x.Id);
                e.Property(x => x.Id).HasColumnName("id_user");
                e.Property(x => x.Phone).HasColumnName("phone");
                e.Property(x => x.Password).HasColumnName("password");
                e.Property(x => x.Role).HasColumnName("role");
                e.Property(x => x.FullName).HasColumnName("full_name");
                e.Property(x => x.RegistrationDate).HasColumnName("registration_date");
            });

            modelBuilder.Entity<Product>(e =>
            {
                e.ToTable("products");
                e.HasKey(x => x.Id);
                e.Property(x => x.Id).HasColumnName("id_product");
                e.Property(x => x.CategoryId).HasColumnName("id_category");
                e.Property(x => x.Name).HasColumnName("name");
                e.Property(x => x.Description).HasColumnName("description");
                e.Property(x => x.PurchasePrice).HasColumnName("purchase_price");
                e.Property(x => x.SalePrice).HasColumnName("sale_price");
                e.Property(x => x.StockQuantity).HasColumnName("stock_quantity");
                e.Property(x => x.IsActive).HasColumnName("is_active");
                e.Property(x => x.ImagePath).HasColumnName("image_path");
            });

            modelBuilder.Entity<Category>(e =>
            {
                e.ToTable("categories");
                e.HasKey(x => x.Id);
                e.Property(x => x.Id).HasColumnName("id_category");
                e.Property(x => x.Name).HasColumnName("name");
                e.Property(x => x.Description).HasColumnName("description");
                e.HasMany(x => x.Products).WithOne().HasForeignKey(p => p.CategoryId);
            });

            modelBuilder.Entity<Order>(e =>
            {
                e.ToTable("orders");
                e.HasKey(x => x.Id);
                e.Property(x => x.Id).HasColumnName("id_order");
                e.Property(x => x.UserId).HasColumnName("id_user");
                e.Property(x => x.SalePointId).HasColumnName("id_sale_point");
                e.Property(x => x.TotalCost).HasColumnName("total_cost");
                e.Property(x => x.DeliveryAddress).HasColumnName("delivery_address");
                e.Property(x => x.OrderStatus).HasColumnName("order_status");
                e.Property(x => x.CreatedAt).HasColumnName("created_at");
                e.Property(x => x.DeliveryType).HasColumnName("delivery_type");
                e.HasMany(x => x.OrderItems).WithOne().HasForeignKey(i => i.OrderId);
            });

            modelBuilder.Entity<OrderItem>(e =>
            {
                e.ToTable("order_items");
                e.HasKey(x => x.Id);
                e.Property(x => x.Id).HasColumnName("id_order_item");
                e.Property(x => x.OrderId).HasColumnName("id_order");
                e.Property(x => x.ProductId).HasColumnName("id_product");
                e.Property(x => x.Quantity).HasColumnName("quantity");
                e.Property(x => x.Price).HasColumnName("price");
                e.HasOne(x => x.Product).WithMany().HasForeignKey(x => x.ProductId);
                e.HasOne(x => x.Order).WithMany(o => o.OrderItems).HasForeignKey(x => x.OrderId);
            });

            modelBuilder.Entity<SalePoint>(e =>
            {
                e.ToTable("sale_points");
                e.HasKey(x => x.Id);
                e.Property(x => x.Id).HasColumnName("id_sale_point");
                e.Property(x => x.Name).HasColumnName("name");
                e.Property(x => x.Address).HasColumnName("address");
                e.Property(x => x.IsActive).HasColumnName("is_active");
                e.HasMany(x => x.Orders).WithOne().HasForeignKey(o => o.SalePointId);
                e.HasMany(x => x.CeremonySchedules).WithOne(s => s.SalePoint).HasForeignKey(s => s.SalePointId);
            });

            modelBuilder.Entity<Master>(e =>
            {
                e.ToTable("masters");
                e.HasKey(x => x.Id);
                e.Property(x => x.Id).HasColumnName("id_master");
                e.Property(x => x.FullName).HasColumnName("full_name");
                e.Property(x => x.Phone).HasColumnName("phone");
                e.Property(x => x.IsActive).HasColumnName("is_active");
                e.Property(x => x.HireDate).HasColumnName("hire_date");
                e.HasMany(x => x.CeremonySchedules).WithOne(s => s.Master).HasForeignKey(s => s.MasterId);
            });

            modelBuilder.Entity<Ceremony>(e =>
            {
                e.ToTable("ceremonies");
                e.HasKey(x => x.Id);
                e.Property(x => x.Id).HasColumnName("id_ceremony");
                e.Property(x => x.Name).HasColumnName("name");
                e.Property(x => x.Description).HasColumnName("description");
                e.Property(x => x.Duration).HasColumnName("duration");
                e.Property(x => x.Price).HasColumnName("price");
                e.Property(x => x.Status).HasColumnName("status");
                e.HasMany(x => x.CeremonySchedules).WithOne(s => s.Ceremony).HasForeignKey(s => s.CeremonyId);
            });

            modelBuilder.Entity<CeremonySchedule>(e =>
            {
                e.ToTable("ceremony_schedules");
                e.HasKey(x => x.Id);
                e.Property(x => x.Id).HasColumnName("id_schedule");
                e.Property(x => x.CeremonyId).HasColumnName("id_ceremony");
                e.Property(x => x.SalePointId).HasColumnName("id_sale_point");
                e.Property(x => x.MasterId).HasColumnName("id_master");
                e.Property(x => x.StartDatetime).HasColumnName("start_datetime");
                e.Property(x => x.MaxParticipants).HasColumnName("max_participants");
                e.Property(x => x.CurrentParticipants).HasColumnName("current_participants");
                e.Property(x => x.Status).HasColumnName("status");
                e.HasMany(x => x.Bookings).WithOne(b => b.Schedule).HasForeignKey(b => b.ScheduleId);
            });

            modelBuilder.Entity<Subscription>(e =>
            {
                e.ToTable("subscriptions");
                e.HasKey(x => x.Id);
                e.Property(x => x.Id).HasColumnName("id_subscription");
                e.Property(x => x.UserId).HasColumnName("id_user");
                e.Property(x => x.StartDate).HasColumnName("start_date");
                e.Property(x => x.EndDate).HasColumnName("end_date");
                e.Property(x => x.TotalVisits).HasColumnName("total_visits");
                e.Property(x => x.RemainingVisits).HasColumnName("remaining_visits");
                e.Property(x => x.Status).HasColumnName("status");
                e.HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId);
                e.HasMany(x => x.Bookings).WithOne(b => b.Subscription).HasForeignKey(b => b.SubscriptionId);
            });

            modelBuilder.Entity<Booking>(e =>
            {
                e.ToTable("bookings");
                e.HasKey(x => x.Id);
                e.Property(x => x.Id).HasColumnName("id_booking");
                e.Property(x => x.UserId).HasColumnName("id_user");
                e.Property(x => x.ScheduleId).HasColumnName("id_schedule");
                e.Property(x => x.SubscriptionId).HasColumnName("id_subscription");
                e.Property(x => x.BookingType).HasColumnName("booking_type");
                e.Property(x => x.Status).HasColumnName("status");
                e.Property(x => x.CreatedAt).HasColumnName("created_at");
                e.HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId);
                e.HasOne(x => x.Schedule).WithMany(s => s.Bookings).HasForeignKey(x => x.ScheduleId);
                e.HasOne(x => x.Subscription).WithMany(s => s.Bookings).HasForeignKey(x => x.SubscriptionId);
            });
        }
    }
}