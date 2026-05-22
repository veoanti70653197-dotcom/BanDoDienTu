using HeThongBanDienTu.Models;
using Microsoft.EntityFrameworkCore;

namespace HeThongBanDienTu.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderDetail> OrderDetails => Set<OrderDetail>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Category>().HasData(
            new Category { CategoryId = 1, CategoryName = "Laptop" },
            new Category { CategoryId = 2, CategoryName = "Điện thoại" },
            new Category { CategoryId = 3, CategoryName = "Phụ kiện" }
        );

        // Seed dữ liệu mẫu để demo ngay sau khi chạy migration.
        modelBuilder.Entity<Product>().HasData(
            new Product { ProductId = 1, ProductName = "Laptop Gaming ROG Strix G15", Price = 32990000, ImageUrl = "/Images/Laptop.jpg", Description = "Laptop gaming hiệu năng cao, phù hợp học tập, đồ họa và chơi game.", Specifications = "Ryzen 7, RAM 16GB, SSD 512GB, RTX 4060, màn hình 15.6 inch 144Hz", StockQuantity = 8, CategoryId = 1 },
            new Product { ProductId = 2, ProductName = "MacBook Pro 16 M3 Pro", Price = 64990000, ImageUrl = "/Images/LaptopApple.jpg", Description = "MacBook Pro màn hình lớn, pin tốt, hiệu năng mạnh cho lập trình và thiết kế.", Specifications = "Apple M3 Pro, RAM 18GB, SSD 512GB, Liquid Retina XDR 16 inch", StockQuantity = 5, CategoryId = 1 },
            new Product { ProductId = 3, ProductName = "Dell XPS 15 Plus", Price = 45990000, ImageUrl = "/Images/LaptopDeBan.jpg", Description = "Laptop mỏng nhẹ cao cấp, thiết kế đẹp, phù hợp công việc văn phòng và sáng tạo.", Specifications = "Intel Core i7, RAM 16GB, SSD 1TB, màn hình OLED 15 inch", StockQuantity = 6, CategoryId = 1 },
            new Product { ProductId = 4, ProductName = "iPhone 15 Pro Max", Price = 33990000, ImageUrl = "/Images/Iphone.jpg", Description = "Điện thoại cao cấp với camera tốt, hiệu năng mạnh và thiết kế titan.", Specifications = "A17 Pro, 256GB, màn hình 6.7 inch, camera 48MP", StockQuantity = 10, CategoryId = 2 },
            new Product { ProductId = 5, ProductName = "Samsung Galaxy S24 Ultra", Price = 29990000, ImageUrl = "/Images/Samsung.jpg", Description = "Smartphone Android cao cấp, màn hình đẹp, bút S Pen và camera zoom xa.", Specifications = "Snapdragon 8 Gen 3, RAM 12GB, 256GB, camera 200MP", StockQuantity = 0, CategoryId = 2 },
            new Product { ProductId = 6, ProductName = "Tai nghe Sony WH-1000XM5", Price = 8490000, ImageUrl = "/Images/TaiNghe.jpg", Description = "Tai nghe chống ồn chủ động, âm thanh hay, pin lâu.", Specifications = "Bluetooth 5.2, chống ồn ANC, pin 30 giờ, sạc nhanh", StockQuantity = 15, CategoryId = 3 },
            new Product { ProductId = 7, ProductName = "Màn hình Dell 27 inch", Price = 5990000, ImageUrl = "/Images/ManHinh.jpg", Description = "Màn hình 27 inch sắc nét cho học tập, văn phòng và giải trí.", Specifications = "27 inch, QHD, IPS, 75Hz, cổng HDMI/DisplayPort", StockQuantity = 12, CategoryId = 3 },
            new Product { ProductId = 8, ProductName = "Bàn phím cơ Logitech", Price = 2490000, ImageUrl = "/Images/BanPhim.jpg", Description = "Bàn phím cơ gõ êm, đèn nền đẹp, phù hợp học tập và làm việc.", Specifications = "Switch tactile, LED trắng, kết nối USB-C, layout full-size", StockQuantity = 20, CategoryId = 3 }
        );
    }
}
