# Hệ Thống Quản Lý Siêu Thị Mini (Mini-SuperMarket)

Bài thực hành Buổi 1: Xây dựng Hệ thống Quản lý Siêu thị Mini (Backend & WinForms Client) với **.NET 8.0**:
- **MiniSupermarket.API**: ASP.NET Core Web API (.NET 8.0), quản lý danh mục Nhóm hàng (`Category`) và Khách hàng (`Customer`) lưu tạm trên RAM (`In-Memory`), tích hợp Swagger UI (`Swashbuckle.AspNetCore`).
- **MiniSupermarket.WinForms**: Windows Forms App (.NET 8.0), sử dụng `HttpClient` và `System.Net.Http.Json` để kết nối Web API.

## 1. Cấu trúc Solution

- `MiniSupermarket.API`
  - `Models/Category.cs`
  - `Models/Customer.cs`
  - `Controllers/CategoriesController.cs`
  - `Controllers/CustomersController.cs`
  - `Program.cs`
- `MiniSupermarket.WinForms`
  - `FormCategoryManagement.cs` / `FormCategoryManagement.Designer.cs`
  - `FormCustomerManagement.cs` / `FormCustomerManagement.Designer.cs`
  - `Program.cs`

## 2. Cách chạy chương trình

1. **Chạy Backend Web API:**
   ```bash
   dotnet run --project MiniSupermarket.API --launch-profile https
   ```
   Swagger UI: `https://localhost:7123/swagger`

2. **Chạy WinForms Client (trên Windows):**
   ```bash
   dotnet run --project MiniSupermarket.WinForms
   ```
