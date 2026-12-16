# KovaTech — ASP.NET Core MVC E-Commerce & RESTful API (.NET 10)

Website bán thiết bị công nghệ xây dựng với **ASP.NET Core MVC (.NET 10 LTS)**, **Entity Framework Core**, **ASP.NET Core Identity**, **Giỏ hàng & Thanh toán**, **Khu vực quản trị (Area Admin)** và **RESTful API + OpenAPI/Scalar**.

- **Bản demo giao diện tĩnh (Netlify):** https://kovatech-store.netlify.app/

---

## Tải và mở đúng 1 lần là chạy (Windows 10/11 64-bit)

**Không cần giải nén · Không cần gõ lệnh · Không cần cài .NET, SQL Server hay Docker.**

1. Bấm tải duy nhất 1 file: **[KovaTech-Store.exe](https://github.com/MrAhhk/kovatech-webbanhang/releases/latest/download/KovaTech-Store.exe)**
2. Bấm đúp mở **`KovaTech-Store.exe`** (nếu Windows SmartScreen hiện cảnh báo, chọn *More info → Run anyway*).
3. Trình duyệt tự động mở **http://localhost:5050** sau 1–2 giây.

---

## Tài khoản mẫu & Đường dẫn chính

| Vai trò | Email | Mật khẩu |
|---|---|---|
| **Quản trị (Admin)** | `admin@webbanhang.com` | `Admin@123` |
| **Khách hàng** | `customer@webbanhang.com` | `Customer@123` |

- **Trang bán hàng:** `http://localhost:5050/`
- **Quản trị (Area Admin):** `http://localhost:5050/Admin/Product`
- **Giỏ hàng & Thanh toán (Thẻ quốc tế / VietQR / COD):** `http://localhost:5050/ShoppingCart`
- **RESTful API:** `GET /api/products`, `GET /api/categories`, `POST /api/auth/login`
- **Mã giảm giá:** `GIAM10` (giảm 10%) · `TECH20` (giảm 20%)

---

## Dành cho lập trình viên (Docker / Mã nguồn)

```powershell
# Chạy bằng Docker
git clone https://github.com/MrAhhk/kovatech-webbanhang.git
cd kovatech-webbanhang
docker compose up --build -d

# Hoặc chạy từ mã nguồn (.NET 10 SDK)
dotnet run --launch-profile http
```
