\# 🛒 HỆ THỐNG QUẢN LÝ SIÊU THỊ MINI (MINISUPERMARKET SYSTEM)





> \*\*Môn học:\*\* Lập trình Ứng dụng .NET Core (Mã môn: 229162)  

> \*\*Bài thực hành:\*\* Buổi 1 – Xây dựng RESTful Web API (In-Memory) \& Kết nối WinForms Client (CRUD)





\---





\## 🏗️ 1. Mô hình Kiến trúc Hệ thống (Client - Server)

Dự án được tổ chức theo mô hình phân tầng chuẩn mực gồm 2 project độc lập trong cùng một Solution:

\* \*\*`MiniSupermarket.API` (Backend):\*\* Dự án ASP.NET Core Web API (.NET 8.0) chịu trách nhiệm quản lý dữ liệu, xử lý nghiệp vụ và cung cấp các RESTful API chuẩn hóa (GET, POST, PUT, DELETE, Search).

\* \*\*`MiniSupermarket.WinForms` (Frontend Client):\*\* Ứng dụng Windows Forms (.NET 8.0) đóng vai trò giao diện quản lý tại quầy, sử dụng `HttpClient` và `System.Net.Http.Json` để giao tiếp với Web API và hiển thị dữ liệu trực quan lên `DataGridView`.





\---





\## 🛠️ 2. Công nghệ \& Công cụ Sử dụng

\* \*\*Ngôn ngữ lập trình:\*\* C# (.NET 8.0)

\* \*\*Backend:\*\* ASP.NET Core Web API, Controllers, In-Memory Data, LINQ

\* \*\*Frontend:\*\* Windows Forms App (.NET 8.0), `System.Net.Http.Json`

\* \*\*Kiểm thử API:\*\* Swagger UI (`Swashbuckle.AspNetCore`)

\* \*\*Môi trường phát triển:\*\* Visual Studio 2022 / 2026





\---





\## 📂 3. Cấu trúc Solution \& Các phân hệ đã hoàn thành

```text

Mini-SuperMarket-hotensinhvien/

│

├── MiniSupermarket.API/                # Dự án Backend Web API

│   ├── Models/

│   │   ├── Category.cs                 # Thực thể Nhóm hàng hóa

│   │   └── Customer.cs                 # Thực thể Khách hàng thân thiết

│   ├── Controllers/

│   │   ├── CategoriesController.cs     # API CRUD \& Tìm kiếm Nhóm hàng

│   │   └── CustomersController.cs      # API CRUD, Tìm kiếm \& Kiểm tra trùng SĐT

│   └── Program.cs                      # Cấu hình dịch vụ \& Swagger UI

│

├── MiniSupermarket.WinForms/           # Dự án Frontend Windows Forms

│   ├── FormCategoryManagement.cs       # Giao diện Quản lý Nhóm hàng (CRUD \& Search)

│   └── FormCustomerManagement.cs       # Giao diện Quản lý Khách hàng (CRUD \& Search)

│

└── README.md                           # Tài liệu mô tả dự án

🚀 4. Hướng dẫn Chạy và Kiểm thử Dự án

Cách chạy đồng thời cả 2 Project trên Visual Studio

Mở tệp .sln bằng Visual Studio.

Nhấp chuột phải vào tên Solution (trên cùng)  chọn Properties.

Chọn mục Startup Project  tích chọn Multiple startup projects.

Thiết lập cột Action cho cả 2 project thành Start:

MiniSupermarket.API  Start

MiniSupermarket.WinForms  Start

Nhấn Apply  OK, sau đó nhấn F5 để khởi chạy đồng thời Web API (Swagger UI) và giao diện WinForms.

Lưu ý: Đảm bảo số cổng (Port) trong BaseAddress (ví dụ: https://localhost:7123/api/) tại FormCategoryManagement.cs và FormCustomerManagement.cs trùng khớp với cổng HTTPS đang chạy của MiniSupermarket.API.

👨‍💻 5. Tác giả

Họ tên sinh viên: Trần Minh Đạt

Mã sinh viên: 2124110295

Lớp học phần: CCQ2411E

## Bài thực hành Buổi 3: SQL Server và Entity Framework Core

Chủ đề của project: **Tạp hóa Thanh Bình**. Backend dùng EF Core Code-First để lưu dữ liệu lâu dài vào SQL Server database `ThanhBinhMiniSupermarketDb` thay cho các danh sách In-Memory.

### Mô hình dữ liệu

- `Categories`: nhóm hàng của tạp hóa.
- `Products`: sản phẩm, có khóa ngoại `CategoryId` liên kết với `Categories`.
- `Customers`: khách hàng thân thiết; số điện thoại không được trùng.
- DbContext: `MiniSupermarket.API/Data/SupermarketDbContext.cs`.
- Migration đầu tiên: `MiniSupermarket.API/Migrations/`.

### Cấu hình và tạo database

Project API đang dùng .NET 9 và EF Core 9. Chuỗi kết nối hiện tại trong `MiniSupermarket.API/appsettings.json` trỏ tới SQL Server instance `.\SQL2019` và database `ThanhBinhMiniSupermarketDb`. Nếu máy dùng instance khác, sửa giá trị `Server=...` cho đúng máy trước khi chạy.

Trong Visual Studio, mở **Tools → NuGet Package Manager → Package Manager Console**, chọn `MiniSupermarket.API` ở ô **Default project**, rồi chạy:

```powershell
Update-Database
```

Migration `InitialCreateDatabase` tạo Categories, Products và Customers. Migration `Buoi4UsersAndSales` bổ sung Users, Orders và OrderDetails cùng 15 tài khoản mẫu. API tự chạy các migration còn thiếu khi khởi động; có thể chạy `Update-Database` trong Package Manager Console để áp dụng thủ công.

### Chạy và kiểm tra

Khởi chạy `MiniSupermarket.API` và `MiniSupermarket.WinForms` cùng lúc. API tiếp tục dùng cổng HTTPS `7118`; WinForms gọi API tại `https://localhost:7118/api/`.

Đăng nhập rồi kiểm tra danh sách Category/Customer trên WinForms. Có thể kiểm tra GET, POST, PUT, DELETE và tìm kiếm trên Swagger; quyền xóa vẫn chỉ dành cho Admin. Tắt rồi chạy lại API, dữ liệu vẫn được giữ trong SQL Server.

Product đã có model, quan hệ với Category, dữ liệu mồi, API CRUD và form quản lý trên WinForms.

## Bài thực hành Buổi 4: WinForms Shell và phân quyền

WinForms dùng `FormMainShell` làm cửa sổ chính với sidebar, header và vùng nội dung. Các màn hình Category, Product, Customer, POS, User Management và Quick Report được nhúng vào vùng nội dung, không mở thành cửa sổ nghiệp vụ rời.

| Vai trò | Màn hình được phép mở | Màn hình mặc định |
| --- | --- | --- |
| Admin | POS, Category, Product, Customer, Báo cáo, Tài khoản | Category |
| Cashier | POS, Customer | POS |
| Warehouse | Category, Product | Product |

Database sau khi migration có các bảng `Categories`, `Products`, `Customers`, `Users`, `Orders` và `OrderDetails`. Đăng nhập dùng mật khẩu ban đầu `123456`; tài khoản kiểm tra chính là `admin01`, `cashier01`, `ware01`. Đủ 15 tài khoản kiểm thử Buổi 4 được seed vào `Users`; tài khoản mới, mật khẩu và trạng thái hoạt động cũng được lưu tại SQL Server.

Form POS tra sản phẩm theo mã vạch, tra khách hàng theo số điện thoại, tính tiền và gửi giao dịch đến API. API ghi `Orders`, `OrderDetails` và trừ tồn kho trong cùng transaction SQL. Báo cáo đọc hóa đơn đã lưu theo ngày.





