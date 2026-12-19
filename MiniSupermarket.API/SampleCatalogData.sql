SET XACT_ABORT ON;
BEGIN TRANSACTION;

IF NOT EXISTS (SELECT 1 FROM dbo.Categories WHERE CategoryName = N'Thực phẩm đóng hộp')
    INSERT INTO dbo.Categories (CategoryName, Description)
    VALUES (N'Thực phẩm đóng hộp', N'Cá hộp, thịt hộp và thực phẩm bảo quản');

IF NOT EXISTS (SELECT 1 FROM dbo.Categories WHERE CategoryName = N'Hóa mỹ phẩm')
    INSERT INTO dbo.Categories (CategoryName, Description)
    VALUES (N'Hóa mỹ phẩm', N'Nước giặt, dầu gội và sản phẩm vệ sinh');

IF NOT EXISTS (SELECT 1 FROM dbo.Categories WHERE CategoryName = N'Đồ dùng gia đình')
    INSERT INTO dbo.Categories (CategoryName, Description)
    VALUES (N'Đồ dùng gia đình', N'Giấy ăn, túi rác và vật dụng thiết yếu');

DECLARE @Catalog TABLE
(
    Barcode nvarchar(50) NOT NULL,
    ProductName nvarchar(150) NOT NULL,
    Price decimal(18,2) NOT NULL,
    StockQuantity int NOT NULL,
    CategoryName nvarchar(100) NOT NULL
);

INSERT INTO @Catalog (Barcode, ProductName, Price, StockQuantity, CategoryName)
VALUES
    (N'8938501000042', N'Gạo ST25 túi 5kg', 145000, 25, N'Đồ khô'),
    (N'8938501000059', N'Trà xanh không độ 455ml', 10000, 60, N'Nước giải khát'),
    (N'8938501000066', N'Dầu ăn Tường An 1L', 48000, 30, N'Gia vị'),
    (N'8938501000073', N'Bánh quy bơ hộp 300g', 42000, 25, N'Bánh kẹo'),
    (N'8938501000080', N'Sữa tươi Vinamilk 1L', 35000, 35, N'Sữa và thực phẩm lạnh'),
    (N'8938501000097', N'Cá hộp sốt cà 155g', 22000, 40, N'Thực phẩm đóng hộp'),
    (N'8938501000103', N'Thịt hộp 170g', 29000, 32, N'Thực phẩm đóng hộp'),
    (N'8938501000110', N'Nước giặt OMO túi 2.4kg', 132000, 18, N'Hóa mỹ phẩm'),
    (N'8938501000127', N'Nước rửa chén Sunlight 750g', 28000, 27, N'Hóa mỹ phẩm'),
    (N'8938501000134', N'Giấy ăn Pulppy 180 tờ', 18000, 50, N'Đồ dùng gia đình'),
    (N'8938501000141', N'Túi rác tự hủy cuộn lớn', 25000, 40, N'Đồ dùng gia đình'),
    (N'8938501000158', N'Dầu gội X-Men 650g', 89000, 20, N'Hóa mỹ phẩm');

INSERT INTO dbo.Products (Barcode, ProductName, Price, StockQuantity, CategoryId)
SELECT item.Barcode, item.ProductName, item.Price, item.StockQuantity, category.CategoryId
FROM @Catalog AS item
JOIN dbo.Categories AS category ON category.CategoryName = item.CategoryName
WHERE NOT EXISTS (SELECT 1 FROM dbo.Products AS existing WHERE existing.Barcode = item.Barcode);

COMMIT TRANSACTION;
