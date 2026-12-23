# KovaTech — ASP.NET Core MVC E-Commerce & RESTful API (.NET 10)

Website bán thiết bị công nghệ xây dựng bằng **ASP.NET Core MVC (.NET 10 LTS)**, **Entity Framework Core**, **ASP.NET Core Identity**, **Giỏ hàng & Thanh toán (Thẻ quốc tế / VietQR / COD)**, **Khu vực quản trị (Area Admin)** và **RESTful API + OpenAPI/Scalar**.

- **Web Live (Vercel — ASP.NET Core .NET 10 + PostgreSQL thật):** https://kovatech-webbanhang.vercel.app/
- **Backend Live (Render Docker + PostgreSQL):** https://kovatech-webbanhang.onrender.com/
- **Bản demo giao diện tĩnh (Netlify):** https://kovatech-store.netlify.app/
- **Trang tải bản chạy 1-click (GitHub Releases):** https://github.com/MrAhhk/kovatech-webbanhang/releases/tag/v1.0.0

---

## Tải và mở đúng 1 lần là chạy (Windows 10/11 64-bit)

**Không cần giải nén · Không cần gõ lệnh · Không cần cài .NET SDK, SQL Server hay Docker.**

1. Bấm tải duy nhất 1 file: **[KovaTech-Store.exe](https://github.com/MrAhhk/kovatech-webbanhang/releases/latest/download/KovaTech-Store.exe)** (`~58 MB`, đã nhúng sẵn `.NET 10 Runtime`, `SQLite` và toàn bộ giao diện/ảnh).
2. Bấm đúp mở **`KovaTech-Store.exe`** (nếu Windows SmartScreen hiện cảnh báo, chọn **More info → Run anyway**).
3. Ứng dụng tự động chọn cổng trống (`5050`–`5099`), tự tạo database + dữ liệu mẫu và **tự mở trình duyệt** sau 1–2 giây.

> *Dự phòng:* Nếu muốn bản thư mục kèm file `.bat`, tải **[KovaTech-Portable-Win64.zip](https://github.com/MrAhhk/kovatech-webbanhang/releases/latest/download/KovaTech-Portable-Win64.zip)**, giải nén và bấm đúp `Run-KovaTech.bat`.

---

## Tài khoản mẫu & Đường dẫn chính

| Vai trò | Email | Mật khẩu |
|---|---|---|
| **Quản trị (Admin)** | `admin@webbanhang.com` | `Admin@123` |
| **Nhân viên (Employee)** | `employee@webbanhang.com` | `Employee@123` |
| **Khách hàng (Customer)** | `customer@webbanhang.com` | `Customer@123` |

- **Trang bán hàng:** `http://localhost:5050/`
- **Quản trị (Area Admin):** `http://localhost:5050/Admin/Product` (đăng nhập tài khoản Admin → bấm **Quản trị**)
- **Giỏ hàng & Thanh toán:** `http://localhost:5050/ShoppingCart` (hỗ trợ mã giảm giá `GIAM10` -10%, `TECH20` -20%)
- **RESTful API:** `GET /api/products`, `GET /api/categories`, `POST /api/auth/login`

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

> **Chuyển sang PostgreSQL thật (Neon / Supabase / Render / Railway):**
> Đặt biến môi trường `DATABASE_URL=postgres://user:pass@host:5432/dbname` (hoặc đặt `"DatabaseProvider": "Postgres"` và `ConnectionStrings:PostgresConnection` trong `appsettings.json` / User Secrets).
>
> **Cấu hình Google Login (4.5.6) & Gửi Email SMTP (4.5.7):**
> ```powershell
> dotnet user-secrets set "Authentication:Google:ClientId" "<YOUR_GOOGLE_CLIENT_ID>"
> dotnet user-secrets set "Authentication:Google:ClientSecret" "<YOUR_GOOGLE_CLIENT_SECRET>"
> dotnet user-secrets set "Smtp:Username" "<YOUR_GMAIL>"
> dotnet user-secrets set "Smtp:Password" "<YOUR_GMAIL_APP_PASSWORD>"
> ```
> Authorized redirect URI trên Google Cloud Console: `<BASE_URL>/signin-google`.
>
> **Deploy miễn phí kèm PostgreSQL thật (Render Blueprint):**
> Repo có sẵn [`render.yaml`](render.yaml) và [`Dockerfile`](Dockerfile). Trên [Render.com](https://render.com) chọn **New → Blueprint**, kết nối repo GitHub này để tự tạo Web Service (.NET 10) + PostgreSQL database, sau đó dán 4 biến môi trường Google OAuth & SMTP.
