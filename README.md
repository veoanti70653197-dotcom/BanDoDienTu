# Hệ thống bán hàng thiết bị điện tử đơn giản

Project đồ án Công nghệ phần mềm sử dụng ASP.NET Core MVC, Entity Framework Core, SQL Server, Bootstrap 5 và Razor View.

## Chức năng chính

- Hiển thị danh sách sản phẩm thiết bị điện tử.
- Tìm kiếm sản phẩm theo tên và lọc theo danh mục.
- Xem chi tiết sản phẩm, cấu hình kỹ thuật và tồn kho.
- Thêm, cập nhật, xóa sản phẩm trong giỏ hàng bằng Session.
- Đặt hàng với thông tin giao hàng và validation dữ liệu.
- Tạo Order, OrderDetail và trừ tồn kho sau khi đặt hàng.
- Admin xem danh sách đơn hàng, xem chi tiết và cập nhật trạng thái.

## Công nghệ

- .NET SDK 8.0 trở lên
- ASP.NET Core MVC
- Entity Framework Core
- SQL Server hoặc SQL Server LocalDB
- Bootstrap 5

## Cài đặt .NET SDK

Tải và cài .NET SDK tại:

https://dotnet.microsoft.com/download

Kiểm tra sau khi cài:

```bash
dotnet --version
```

## Cấu hình database

Connection string mặc định nằm trong `appsettings.json`:

```json
"DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=HeThongBanDienTuDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
```

Nếu dùng SQL Server khác, sửa `Server`, `Database`, `User Id`, `Password` cho phù hợp.

## Chạy migration

Trong thư mục project, chạy:

```bash
dotnet ef database update
```

Nếu máy chưa có công cụ EF CLI:

```bash
dotnet tool install --global dotnet-ef
```

Project đã có migration `InitialCreate` và seed sẵn dữ liệu mẫu.

## Chạy project

```bash
dotnet run
```

Mở trình duyệt theo URL hiển thị trong terminal, thường là:

```text
https://localhost:xxxx
```

## Admin

Project dùng khu vực Admin đơn giản, không yêu cầu đăng nhập.

Truy cập:

```text
/AdminOrders
```

Các trang quản trị:

- `/AdminOrders`: xem đơn hàng, xem chi tiết, cập nhật trạng thái.
- `/AdminProducts`: thêm, xem, sửa, xóa sản phẩm.
- `/AdminCategories`: thêm, xem, sửa, xóa danh mục.

## Dữ liệu mẫu

Danh mục:

- Laptop
- Điện thoại
- Phụ kiện

Sản phẩm:

- Laptop Gaming ROG Strix G15
- MacBook Pro 16 M3 Pro
- Dell XPS 15 Plus
- iPhone 15 Pro Max
- Samsung Galaxy S24 Ultra
- Tai nghe Sony WH-1000XM5
- Màn hình Dell 27 inch
- Bàn phím cơ Logitech

## Github

https://github.com/your-username/your-repository
