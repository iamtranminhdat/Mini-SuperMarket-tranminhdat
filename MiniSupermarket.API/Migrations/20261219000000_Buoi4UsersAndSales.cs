using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using MiniSupermarket.API.Data;

#nullable disable

namespace MiniSupermarket.API.Migrations;

[DbContext(typeof(SupermarketDbContext))]
[Migration("20261219000000_Buoi4UsersAndSales")]
public partial class Buoi4UsersAndSales : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Users",
            columns: table => new
            {
                UserId = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                Username = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                Password = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                FullName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Role = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                FunctionScope = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                Email = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                IsActive = table.Column<bool>(type: "bit", nullable: false)
            },
            constraints: table => table.PrimaryKey("PK_Users", x => x.UserId));

        migrationBuilder.CreateTable(
            name: "Orders",
            columns: table => new
            {
                OrderId = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                OrderDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CashierUsername = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                CustomerId = table.Column<int>(type: "int", nullable: true),
                TotalAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Orders", x => x.OrderId);
                table.ForeignKey("FK_Orders_Customers_CustomerId", x => x.CustomerId, "Customers", "CustomerId", onDelete: ReferentialAction.SetNull);
            });

        migrationBuilder.CreateTable(
            name: "OrderDetails",
            columns: table => new
            {
                OrderDetailId = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                OrderId = table.Column<int>(type: "int", nullable: false),
                ProductId = table.Column<int>(type: "int", nullable: false),
                Quantity = table.Column<int>(type: "int", nullable: false),
                UnitPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                LineTotal = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_OrderDetails", x => x.OrderDetailId);
                table.ForeignKey("FK_OrderDetails_Orders_OrderId", x => x.OrderId, "Orders", "OrderId", onDelete: ReferentialAction.Cascade);
                table.ForeignKey("FK_OrderDetails_Products_ProductId", x => x.ProductId, "Products", "ProductId", onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex("IX_Users_Username", "Users", "Username", unique: true);
        migrationBuilder.CreateIndex("IX_Orders_CustomerId", "Orders", "CustomerId");
        migrationBuilder.CreateIndex("IX_OrderDetails_OrderId", "OrderDetails", "OrderId");
        migrationBuilder.CreateIndex("IX_OrderDetails_ProductId", "OrderDetails", "ProductId");

        migrationBuilder.Sql("""
            SET IDENTITY_INSERT [Users] ON;
            INSERT INTO [Users] ([UserId], [Username], [Password], [FullName], [Role], [FunctionScope], [Email], [IsActive]) VALUES
            (1, N'admin01', N'123456', N'Nguyễn Quản Trị', N'Admin', N'Toàn quyền toàn bộ hệ thống', N'admin01@minisupermarket.vn', 1),
            (2, N'admin02', N'123456', N'Trần Giám Đốc', N'Admin', N'Toàn quyền toàn bộ hệ thống', N'admin02@minisupermarket.vn', 1),
            (3, N'cashier01', N'123456', N'Lê Thu Ngân', N'Cashier', N'Màn hình POS, Khách hàng thành viên', N'cashier01@minisupermarket.vn', 1),
            (4, N'cashier02', N'123456', N'Phạm Bán Hàng', N'Cashier', N'Màn hình POS, Khách hàng thành viên', N'cashier02@minisupermarket.vn', 1),
            (5, N'cashier03', N'123456', N'Hoàng Thu Ngân', N'Cashier', N'Màn hình POS, Khách hàng thành viên', N'cashier03@minisupermarket.vn', 1),
            (6, N'cashier04', N'123456', N'Vũ Thị Quầy', N'Cashier', N'Màn hình POS, Khách hàng thành viên', N'cashier04@minisupermarket.vn', 1),
            (7, N'cashier05', N'123456', N'Đỗ Bán Lẻ', N'Cashier', N'Màn hình POS, Khách hàng thành viên', N'cashier05@minisupermarket.vn', 1),
            (8, N'ware01', N'123456', N'Ngô Quản Kho', N'Warehouse', N'Sản phẩm, Nhóm hàng, Nhập xuất kho', N'ware01@minisupermarket.vn', 1),
            (9, N'ware02', N'123456', N'Bùi Kiểm Kê', N'Warehouse', N'Sản phẩm, Nhóm hàng, Nhập xuất kho', N'ware02@minisupermarket.vn', 1),
            (10, N'ware03', N'123456', N'Dương Thủ Kho', N'Warehouse', N'Sản phẩm, Nhóm hàng, Nhập xuất kho', N'ware03@minisupermarket.vn', 1),
            (11, N'ware04', N'123456', N'Lý Nhập Hàng', N'Warehouse', N'Sản phẩm, Nhóm hàng, Nhập xuất kho', N'ware04@minisupermarket.vn', 1),
            (12, N'admin_backup', N'123456', N'Đặng Hỗ Trợ', N'Admin', N'Toàn quyền toàn bộ hệ thống', N'admin_backup@minisupermarket.vn', 1),
            (13, N'cashier06', N'123456', N'Hồ Ca Chiều', N'Cashier', N'Màn hình POS, Khách hàng thành viên', N'cashier06@minisupermarket.vn', 1),
            (14, N'ware05', N'123456', N'Trương Vận Chuyển', N'Warehouse', N'Sản phẩm, Nhóm hàng, Nhập xuất kho', N'ware05@minisupermarket.vn', 1),
            (15, N'supervisor', N'123456', N'Mai Giám Sát', N'Admin', N'Toàn quyền toàn bộ hệ thống', N'supervisor@minisupermarket.vn', 1);
            SET IDENTITY_INSERT [Users] OFF;
            """);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable("OrderDetails");
        migrationBuilder.DropTable("Orders");
        migrationBuilder.DropTable("Users");
    }
}
