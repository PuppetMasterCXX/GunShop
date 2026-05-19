using Microsoft.EntityFrameworkCore;

namespace GunShop.Models
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<Cart> Carts { get; set; }
        public DbSet<CartItem> CartItems { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // User - Role (многие ко многим)
            modelBuilder.Entity<User>()
                .HasOne(u => u.Role)
                .WithMany(r => r.Users)
                .HasForeignKey(u => u.RoleId)
                .OnDelete(DeleteBehavior.SetNull);

            // User - Order (один ко многим)
            modelBuilder.Entity<Order>()
                .HasOne(o => o.User)
                .WithMany(u => u.Orders)
                .HasForeignKey(o => o.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // Order - OrderItem (один ко многим)
            modelBuilder.Entity<OrderItem>()
                .HasOne(oi => oi.Order)
                .WithMany(o => o.OrderItems)
                .HasForeignKey(oi => oi.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            // Product - OrderItem (один ко многим)
            modelBuilder.Entity<OrderItem>()
                .HasOne(oi => oi.Product)
                .WithMany(p => p.OrderItems)
                .HasForeignKey(oi => oi.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            // Настройка таблицы Cart
            modelBuilder.Entity<Cart>()
                .HasOne(c => c.User)
                .WithMany()
                .HasForeignKey(c => c.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // Настройка таблицы CartItem
            modelBuilder.Entity<CartItem>()
                .HasOne(ci => ci.Cart)
                .WithMany(c => c.CartItems)
                .HasForeignKey(ci => ci.CartId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<CartItem>()
                .HasOne(ci => ci.Product)
                .WithMany()
                .HasForeignKey(ci => ci.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            // Добавление начальных данных
            modelBuilder.Entity<Role>().HasData(
                new Role { Id = 1, Name = "Admin", Description = "Администратор системы" },
                new Role { Id = 2, Name = "User", Description = "Обычный пользователь" }
            );

            modelBuilder.Entity<User>().HasData(
                new User
                {
                    Id = 1,
                    Name = "Администратор",
                    Email = "admin@gunshop.ru",
                    Phone = "+7 (999) 123-45-67",
                    Address = "г. Москва, ул. Тверская, д. 1",
                    Password = "admin123",
                    RoleId = 1
                }
            );

            modelBuilder.Entity<Product>().HasData(
                new Product { Id = 1, Name = "MP-446 Viking", Description = "Пистолет МР-446 «Викинг» — российский самозарядный пистолет калибра 9×19 мм.", Price = 25000, Stock = 10, Category = "Пистолеты", Caliber = "9x19mm", Country = "Россия", Year = 2015 },
                new Product { Id = 2, Name = "Glock 17", Description = "Австрийский самозарядный пистолет калибра 9×19 мм Парабеллум.", Price = 45000, Stock = 8, Category = "Пистолеты", Caliber = "9x19mm", Country = "Австрия", Year = 2020 },
                new Product { Id = 3, Name = "AK-74M", Description = "Автомат Калашникова АК-74М калибра 5.45×39 мм.", Price = 85000, Stock = 5, Category = "Автоматы", Caliber = "5.45x39mm", Country = "Россия", Year = 2018 },
                new Product { Id = 4, Name = "Remington 870", Description = "Американский помповый дробовик 12 калибра.", Price = 35000, Stock = 6, Category = "Дробовики", Caliber = "12x70mm", Country = "США", Year = 2019 }
            );
        }
    }
}