using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using WebBanHang.Helpers;
using WebBanHang.Models;

namespace WebBanHang.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider services, IConfiguration config, IHostEnvironment env)
    {
        using var scope = services.CreateScope();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        foreach (var role in new[] { SD.Role_Admin, SD.Role_Employee, SD.Role_Customer })
        {
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));
        }

        if (env.IsDevelopment() || config.GetValue<bool?>("Seed:EnableDemoAccounts") != false)
        {
            var adminEmail = config["Seed:AdminEmail"] ?? "admin@webbanhang.com";
            var adminPassword = config["Seed:AdminPassword"] ?? "Admin@123";

            if (await userManager.FindByEmailAsync(adminEmail) is null)
            {
                var admin = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true,
                    FullName = "Quản trị viên",
                    Address = "475A Điện Biên Phủ, Bình Thạnh, TP.HCM"
                };
                var res = await userManager.CreateAsync(admin, adminPassword);
                if (res.Succeeded)
                    await userManager.AddToRoleAsync(admin, SD.Role_Admin);
            }

            const string employeeEmail = "employee@webbanhang.com";
            if (await userManager.FindByEmailAsync(employeeEmail) is null)
            {
                var employee = new ApplicationUser
                {
                    UserName = employeeEmail,
                    Email = employeeEmail,
                    EmailConfirmed = true,
                    FullName = "Nhân viên đơn hàng",
                    Address = "475A Điện Biên Phủ, Bình Thạnh, TP.HCM"
                };
                var res = await userManager.CreateAsync(employee, "Employee@123");
                if (res.Succeeded)
                    await userManager.AddToRoleAsync(employee, SD.Role_Employee);
            }

            const string customerEmail = "customer@webbanhang.com";
            if (await userManager.FindByEmailAsync(customerEmail) is null)
            {
                var customer = new ApplicationUser
                {
                    UserName = customerEmail,
                    Email = customerEmail,
                    EmailConfirmed = true,
                    FullName = "Nguyễn Minh Anh",
                    Address = "120 Nguyễn Thị Minh Khai, Quận 1, TP.HCM"
                };
                var res = await userManager.CreateAsync(customer, "Customer@123");
                if (res.Succeeded)
                    await userManager.AddToRoleAsync(customer, SD.Role_Customer);
            }
        }

        if (!await context.Products.IgnoreQueryFilters().AnyAsync())
        {
            context.Products.AddRange(
                new Product
                {
                    Name = "Laptop Dell Inspiron 14",
                    Price = 15_990_000m,
                    Description = "Vỏ nhôm nguyên khối 14 inch, Intel Core i5-1340P, RAM 16GB LPDDR5, SSD 512GB NVMe.",
                    ImageUrl = "/images/sp1.webp",
                    CategoryId = 1,
                    StockQuantity = 18
                },
                new Product
                {
                    Name = "Điện thoại Titan Pro 16",
                    Price = 22_490_000m,
                    Description = "Khung titan 6.1 inch OLED 120Hz, chip xử lý 3nm, camera 48MP, kháng nước IP68.",
                    ImageUrl = "/images/sp2.webp",
                    CategoryId = 2,
                    StockQuantity = 15
                },
                new Product
                {
                    Name = "Tai nghe không dây Studio ANC",
                    Price = 2_190_000m,
                    Description = "Chống ồn chủ động Hybrid ANC -40dB, Bluetooth 5.3, pin 45 giờ liên tục.",
                    ImageUrl = "/images/sp3.webp",
                    CategoryId = 3,
                    StockQuantity = 30
                },
                new Product
                {
                    Name = "Bàn phím cơ Alu75",
                    Price = 1_450_000m,
                    Description = "Layout 75% CNC nhôm, switch linear pre-lubed, 3 chế độ kết nối USB-C/2.4G/BT.",
                    ImageUrl = "/images/sp4.webp",
                    CategoryId = 3,
                    StockQuantity = 25
                },
                new Product
                {
                    Name = "Chuột không dây Ergo S2",
                    Price = 690_000m,
                    Description = "Thiết kế công thái học, cảm biến 4000 DPI, con lăn hợp kim nhôm, pin 60 ngày.",
                    ImageUrl = "/images/sp5.webp",
                    CategoryId = 3,
                    StockQuantity = 40
                },
                new Product
                {
                    Name = "Màn hình 27 inch 2K IPS",
                    Price = 6_780_000m,
                    Description = "Độ phân giải QHD 2560x1440, 144Hz, chuẩn màu 99% sRGB, hỗ trợ USB-C 65W.",
                    ImageUrl = "/images/sp6.webp",
                    CategoryId = 3,
                    StockQuantity = 12
                }
            );
            await context.SaveChangesAsync();
        }
    }
}
