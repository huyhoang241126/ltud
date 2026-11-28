# Hệ Thống Quản Lý Siêu Thị Mini (Mini-SuperMarket)

Bài thực hành Buổi 1: Xây dựng Hệ thống Quản lý Siêu thị Mini (Backend Web API & WinForms Client) trên nền tảng **.NET 8.0**:
- **MiniSupermarket.API**: ASP.NET Core Web API (.NET 8.0), quản lý Nhóm hàng (`Category`) và Khách hàng (`Customer`) lưu tạm trên RAM (`In-Memory List`), tích hợp Swagger UI (`Swashbuckle.AspNetCore`).
- **MiniSupermarket.WinForms**: Windows Forms App (.NET 8.0), kết nối tới Web API bằng `HttpClient` và `System.Net.Http.Json`.

---

## 1. Cấu trúc Solution

```text
Mini-SuperMarket-trandinhhuyhoang/
├── Mini-SuperMarket-trandinhhuyhoang.sln
├── .gitignore
├── README.md
├── MiniSupermarket.API/
│   ├── Controllers/
│   │   ├── CategoriesController.cs
│   │   └── CustomersController.cs
│   ├── Models/
│   │   ├── Category.cs
│   │   └── Customer.cs
│   ├── Properties/
│   │   └── launchSettings.json
│   ├── MiniSupermarket.API.csproj
│   └── Program.cs
└── MiniSupermarket.WinForms/
    ├── FormMain.cs / FormMain.Designer.cs
    ├── FormCategoryManagement.cs / FormCategoryManagement.Designer.cs
    ├── FormCustomerManagement.cs / FormCustomerManagement.Designer.cs
    ├── MiniSupermarket.WinForms.csproj
    └── Program.cs
```

---

## 2. Danh sách API Endpoints (`https://localhost:7123`)

### Phân hệ Nhóm hàng (`/api/categories`)
- `GET /api/categories`: Lấy toàn bộ danh sách nhóm hàng
- `GET /api/categories/{id}`: Lấy chi tiết nhóm hàng theo ID
- `GET /api/categories/search?keyword=...`: Tìm kiếm nhóm hàng theo tên
- `POST /api/categories`: Thêm mới nhóm hàng
- `PUT /api/categories/{id}`: Cập nhật nhóm hàng
- `DELETE /api/categories/{id}`: Xóa nhóm hàng

### Phân hệ Khách hàng (`/api/customers`)
- `GET /api/customers`: Lấy toàn bộ danh sách khách hàng
- `GET /api/customers/{id}`: Lấy chi tiết khách hàng theo ID
- `GET /api/customers/search?keyword=...`: Tìm kiếm theo Tên hoặc Số điện thoại
- `POST /api/customers`: Thêm mới khách hàng (trả về `409 Conflict` nếu trùng số điện thoại)
- `PUT /api/customers/{id}`: Cập nhật khách hàng
- `DELETE /api/customers/{id}`: Xóa khách hàng

---

## 3. Cách chạy chương trình

1. **Chạy Web API (Terminal 1):**
   ```bash
   dotnet run --project MiniSupermarket.API --launch-profile https
   ```
   Mở Swagger UI tại: `https://localhost:7123/swagger`

2. **Chạy WinForms Client (Terminal 2 - trên Windows):**
   ```bash
   dotnet run --project MiniSupermarket.WinForms
   ```
