# KovaTech — ASP.NET Core MVC E-Commerce & RESTful API (.NET 10)

Website bán thiết bị công nghệ xây dựng với **ASP.NET Core MVC (.NET 10 LTS)**, **Entity Framework Core**, **ASP.NET Core Identity**, **Giỏ hàng & Đặt hàng**, **Khu vực quản trị (Area Admin)** và **RESTful API + OpenAPI/Scalar**.

- **Bản demo giao diện tĩnh (Netlify):** https://kovatech-store.netlify.app/

---

## Tải và chạy trong 1 lần (Windows 10/11 64-bit — Không cần cài .NET, SQL Server hay Docker)

Mở **PowerShell** và dán duy nhất 1 dòng lệnh sau để tự động tải, giải nén và chạy luôn ứng dụng:

```powershell
Invoke-WebRequest "https://github.com/MrAhhk/kovatech-webbanhang/releases/latest/download/KovaTech-Portable-Win64.zip" -OutFile "KovaTech.zip"; Expand-Archive "KovaTech.zip" -DestinationPath "KovaTech" -Force; Start-Process ".\KovaTech\Run-KovaTech.bat"
```

Hoặc tải thủ công bằng 1 click:
1. Tải file **[KovaTech-Portable-Win64.zip](https://github.com/MrAhhk/kovatech-webbanhang/releases/latest/download/KovaTech-Portable-Win64.zip)** từ mục Releases.
2. Giải nén và bấm đúp **`Run-KovaTech.bat`**.
3. Trình duyệt tự động mở **http://localhost:5050**.

---

## Chạy bằng Docker

```powershell
git clone https://github.com/MrAhhk/kovatech-webbanhang.git
cd kovatech-webbanhang
docker compose up --build -d
```

Truy cập: **http://localhost:8080**

---

## Chạy từ mã nguồn (.NET 10 SDK)

```powershell
git clone https://github.com/MrAhhk/kovatech-webbanhang.git
cd kovatech-webbanhang
dotnet run --launch-profile http
```

Truy cập: **http://localhost:5050** (SQLite tự động chạy migration và seed dữ liệu mẫu khi khởi động).

> Muốn chuyển sang SQL Server (LocalDB / SQLEXPRESS): đổi `"DatabaseProvider": "SqlServer"` trong `appsettings.json` và cập nhật chuỗi `DefaultConnection`.

---

## Tài khoản mẫu & Đường dẫn chính

| Vai trò | Email | Mật khẩu |
|---|---|---|
| **Quản trị (Admin)** | `admin@webbanhang.com` | `Admin@123` |
| **Khách hàng** | `customer@webbanhang.com` | `Customer@123` |

- **Trang bán hàng:** `http://localhost:5050/`
- **Quản trị (Area Admin):** `http://localhost:5050/Admin/Product` (đăng nhập bằng tài khoản Admin)
- **Giỏ hàng & Thanh toán (Thẻ quốc tế / VietQR / COD):** `http://localhost:5050/ShoppingCart`
- **Tài liệu OpenAPI / Scalar UI:** `http://localhost:5050/scalar/v1`
- **RESTful API:** `GET /api/products`, `GET /api/categories`, `POST /api/auth/login`
- **Mã giảm giá khi đặt hàng:** `GIAM10` (giảm 10%) · `TECH20` (giảm 20%)
