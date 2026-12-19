using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Data;

public class SupermarketDbContext(DbContextOptions<SupermarketDbContext> options)
    : DbContext(options)
{
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderDetail> OrderDetails => Set<OrderDetail>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Category>().HasData(
            new Category { CategoryId = 1, CategoryName = "Đồ khô", Description = "Mì gói, gạo, các loại đậu" },
            new Category { CategoryId = 2, CategoryName = "Nước giải khát", Description = "Nước suối, nước ngọt, trà" },
            new Category { CategoryId = 3, CategoryName = "Gia vị", Description = "Nước mắm, dầu ăn, hạt nêm" },
            new Category { CategoryId = 4, CategoryName = "Bánh kẹo", Description = "Bánh, kẹo và đồ ăn vặt" },
            new Category { CategoryId = 5, CategoryName = "Sữa và thực phẩm lạnh", Description = "Sữa, yaourt và thực phẩm bảo quản lạnh" }
        );

        modelBuilder.Entity<Product>().HasData(
            new Product { ProductId = 1, Barcode = "8938501000011", ProductName = "Mì gói Thanh Bình", Price = 5000m, StockQuantity = 50, CategoryId = 1 },
            new Product { ProductId = 2, Barcode = "8938501000028", ProductName = "Nước suối 500ml", Price = 7000m, StockQuantity = 40, CategoryId = 2 },
            new Product { ProductId = 3, Barcode = "8938501000035", ProductName = "Nước mắm chai 500ml", Price = 32000m, StockQuantity = 20, CategoryId = 3 }
        );

        modelBuilder.Entity<Customer>().HasIndex(customer => customer.PhoneNumber).IsUnique();
        modelBuilder.Entity<Customer>().HasData(
            new Customer { CustomerId = 1, CustomerName = "Nguyễn Văn A", PhoneNumber = "0901122334", Address = "Tân Bình, TP. HCM", RewardPoints = 150, MembershipRank = "Vàng" },
            new Customer { CustomerId = 2, CustomerName = "Trần Thị B", PhoneNumber = "0918877665", Address = "Tân Bình, TP. HCM", RewardPoints = 50, MembershipRank = "Bạc" },
            new Customer { CustomerId = 3, CustomerName = "Lê Văn C", PhoneNumber = "0983344556", Address = "Gò Vấp, TP. HCM", RewardPoints = 10, MembershipRank = "Chuẩn" }
        );

        modelBuilder.Entity<User>().HasIndex(user => user.Username).IsUnique();
        modelBuilder.Entity<User>().HasData(
            new User { UserId = 1, Username = "admin01", Password = "123456", FullName = "Nguyễn Quản Trị", Role = "Admin", FunctionScope = "Toàn quyền toàn bộ hệ thống", Email = "admin01@minisupermarket.vn", IsActive = true },
            new User { UserId = 2, Username = "admin02", Password = "123456", FullName = "Trần Giám Đốc", Role = "Admin", FunctionScope = "Toàn quyền toàn bộ hệ thống", Email = "admin02@minisupermarket.vn", IsActive = true },
            new User { UserId = 3, Username = "cashier01", Password = "123456", FullName = "Lê Thu Ngân", Role = "Cashier", FunctionScope = "Màn hình POS, Khách hàng thành viên", Email = "cashier01@minisupermarket.vn", IsActive = true },
            new User { UserId = 4, Username = "cashier02", Password = "123456", FullName = "Phạm Bán Hàng", Role = "Cashier", FunctionScope = "Màn hình POS, Khách hàng thành viên", Email = "cashier02@minisupermarket.vn", IsActive = true },
            new User { UserId = 5, Username = "cashier03", Password = "123456", FullName = "Hoàng Thu Ngân", Role = "Cashier", FunctionScope = "Màn hình POS, Khách hàng thành viên", Email = "cashier03@minisupermarket.vn", IsActive = true },
            new User { UserId = 6, Username = "cashier04", Password = "123456", FullName = "Vũ Thị Quầy", Role = "Cashier", FunctionScope = "Màn hình POS, Khách hàng thành viên", Email = "cashier04@minisupermarket.vn", IsActive = true },
            new User { UserId = 7, Username = "cashier05", Password = "123456", FullName = "Đỗ Bán Lẻ", Role = "Cashier", FunctionScope = "Màn hình POS, Khách hàng thành viên", Email = "cashier05@minisupermarket.vn", IsActive = true },
            new User { UserId = 8, Username = "ware01", Password = "123456", FullName = "Ngô Quản Kho", Role = "Warehouse", FunctionScope = "Sản phẩm, Nhóm hàng, Nhập xuất kho", Email = "ware01@minisupermarket.vn", IsActive = true },
            new User { UserId = 9, Username = "ware02", Password = "123456", FullName = "Bùi Kiểm Kê", Role = "Warehouse", FunctionScope = "Sản phẩm, Nhóm hàng, Nhập xuất kho", Email = "ware02@minisupermarket.vn", IsActive = true },
            new User { UserId = 10, Username = "ware03", Password = "123456", FullName = "Dương Thủ Kho", Role = "Warehouse", FunctionScope = "Sản phẩm, Nhóm hàng, Nhập xuất kho", Email = "ware03@minisupermarket.vn", IsActive = true },
            new User { UserId = 11, Username = "ware04", Password = "123456", FullName = "Lý Nhập Hàng", Role = "Warehouse", FunctionScope = "Sản phẩm, Nhóm hàng, Nhập xuất kho", Email = "ware04@minisupermarket.vn", IsActive = true },
            new User { UserId = 12, Username = "admin_backup", Password = "123456", FullName = "Đặng Hỗ Trợ", Role = "Admin", FunctionScope = "Toàn quyền toàn bộ hệ thống", Email = "admin_backup@minisupermarket.vn", IsActive = true },
            new User { UserId = 13, Username = "cashier06", Password = "123456", FullName = "Hồ Ca Chiều", Role = "Cashier", FunctionScope = "Màn hình POS, Khách hàng thành viên", Email = "cashier06@minisupermarket.vn", IsActive = true },
            new User { UserId = 14, Username = "ware05", Password = "123456", FullName = "Trương Vận Chuyển", Role = "Warehouse", FunctionScope = "Sản phẩm, Nhóm hàng, Nhập xuất kho", Email = "ware05@minisupermarket.vn", IsActive = true },
            new User { UserId = 15, Username = "supervisor", Password = "123456", FullName = "Mai Giám Sát", Role = "Admin", FunctionScope = "Toàn quyền toàn bộ hệ thống", Email = "supervisor@minisupermarket.vn", IsActive = true }
        );

        modelBuilder.Entity<Category>()
            .HasMany(category => category.Products)
            .WithOne(product => product.Category)
            .HasForeignKey(product => product.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Order>()
            .HasOne(order => order.Customer)
            .WithMany()
            .HasForeignKey(order => order.CustomerId)
            .OnDelete(DeleteBehavior.SetNull);
        modelBuilder.Entity<OrderDetail>()
            .HasOne(detail => detail.Order)
            .WithMany(order => order.Details)
            .HasForeignKey(detail => detail.OrderId)
            .OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<OrderDetail>()
            .HasOne(detail => detail.Product)
            .WithMany()
            .HasForeignKey(detail => detail.ProductId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
