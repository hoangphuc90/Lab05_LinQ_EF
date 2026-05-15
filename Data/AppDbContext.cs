using Microsoft.EntityFrameworkCore;
using Lab05_LinQ_EF.Models;

namespace Lab05_LinQ_EF.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options) { }

        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Seed Categories
            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Điện thoại" },
                new Category { Id = 2, Name = "Laptop" },
                new Category { Id = 3, Name = "Phụ kiện" }
            );

            // Seed Products
            modelBuilder.Entity<Product>().HasData(
                new Product { Id = 1, Name = "iPhone 15 Pro", Price = 29990000, CategoryId = 1 },
                new Product { Id = 2, Name = "Samsung Galaxy S24", Price = 22990000, CategoryId = 1 },
                new Product { Id = 3, Name = "MacBook Air M3", Price = 32990000, CategoryId = 2 },
                new Product { Id = 4, Name = "Dell XPS 15", Price = 28990000, CategoryId = 2 },
                new Product { Id = 5, Name = "Tai nghe AirPods Pro", Price = 6490000, CategoryId = 3 },
                new Product { Id = 6, Name = "Xiaomi Redmi Note 13", Price = 5490000, CategoryId = 1 },
                new Product { Id = 7, Name = "Asus VivoBook 15", Price = 15990000, CategoryId = 2 },
                new Product { Id = 8, Name = "Ốp lưng MagSafe", Price = 490000, CategoryId = 3 },
                new Product { Id = 9, Name = "Cáp USB-C 2m", Price = 250000, CategoryId = 3 },
                new Product { Id = 10, Name = "OPPO Reno 11", Price = 8990000, CategoryId = 1 },
                new Product { Id = 11, Name = "MSI Gaming GF63", Price = 19990000, CategoryId = 2 },
                new Product { Id = 12, Name = "Sạc không dây 15W", Price = 390000, CategoryId = 3 }
            );
        }
    }
}
