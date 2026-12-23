using System.Text;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;
using WebBanHang.Data;
using WebBanHang.Helpers;
using WebBanHang.Middleware;
using WebBanHang.Models;
using WebBanHang.Repositories;
using WebBanHang.Services;

var defaultWebRoot = Path.Combine(AppContext.BaseDirectory, "wwwroot");
if (!File.Exists(Path.Combine(defaultWebRoot, "css", "site-theme.css")))
{
    var asm = typeof(Program).Assembly;
    foreach (var resName in asm.GetManifestResourceNames().Where(n => n.StartsWith("wwwroot/", StringComparison.OrdinalIgnoreCase)))
    {
        var relPath = resName["wwwroot/".Length..].Replace('/', Path.DirectorySeparatorChar);
        var targetPath = Path.Combine(defaultWebRoot, relPath);
        Directory.CreateDirectory(Path.GetDirectoryName(targetPath)!);
        if (!File.Exists(targetPath))
        {
            using var src = asm.GetManifestResourceStream(resName);
            using var dst = File.Create(targetPath);
            src?.CopyTo(dst);
        }
    }
}

var builder = WebApplication.CreateBuilder(new WebApplicationOptions
{
    Args = args,
    ContentRootPath = AppContext.BaseDirectory,
    WebRootPath = defaultWebRoot
});

var inContainer = string.Equals(Environment.GetEnvironmentVariable("DOTNET_RUNNING_IN_CONTAINER"), "true", StringComparison.OrdinalIgnoreCase);
if (!inContainer && string.IsNullOrEmpty(Environment.GetEnvironmentVariable("ASPNETCORE_URLS")) && !args.Any(a => a.StartsWith("--urls", StringComparison.OrdinalIgnoreCase)))
{
    int chosenPort = 5050;
    for (int port = 5050; port <= 5099; port++)
    {
        try
        {
            using var listener = new System.Net.Sockets.TcpListener(System.Net.IPAddress.Loopback, port);
            listener.Start();
            listener.Stop();
            chosenPort = port;
            break;
        }
        catch { }
    }
    builder.WebHost.UseUrls($"http://localhost:{chosenPort}");
}

var dbProvider = builder.Configuration["DatabaseProvider"] ?? "Sqlite";
var sqliteConn = builder.Configuration.GetConnectionString("SqliteConnection") ?? "Data Source=WebBanHang.db";
builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    if (string.Equals(dbProvider, "Sqlite", StringComparison.OrdinalIgnoreCase))
        options.UseSqlite(sqliteConn);
    else
        options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});

builder.Services.AddDefaultIdentity<ApplicationUser>(options =>
    {
        options.SignIn.RequireConfirmedAccount = false;
        options.Password.RequiredLength = 6;
        options.Password.RequireNonAlphanumeric = false;
    })
    .AddRoles<IdentityRole>()
    .AddErrorDescriber<VietnameseIdentityErrorDescriber>()
    .AddEntityFrameworkStores<ApplicationDbContext>();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Identity/Account/Login";
    options.AccessDeniedPath = "/Identity/Account/AccessDenied";
});

var jwtKey = builder.Configuration["Jwt:Key"] ?? "WebBanHang_SuperSecret_JWT_Key_2026_Min32Chars!";
builder.Services.AddAuthentication()
    .AddJwtBearer(JwtBearerDefaults.AuthenticationScheme, options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"] ?? "WebBanHang",
            ValidAudience = builder.Configuration["Jwt:Audience"] ?? "WebBanHangClient",
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
        };
    });

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy(SD.Policy_AdminOnly, policy => policy.RequireRole(SD.Role_Admin));
    options.AddPolicy(SD.Policy_ManageOrders, policy => policy.RequireRole(SD.Role_Admin, SD.Role_Employee));
    options.AddPolicy(SD.Policy_DeleteProducts, policy => policy.RequireRole(SD.Role_Admin));
});

builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();

builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

builder.Services.AddScoped<IProductRepository, EFProductRepository>();
builder.Services.AddScoped<ICategoryRepository, EFCategoryRepository>();
builder.Services.AddScoped<IImageStorage, LocalImageStorage>();
builder.Services.AddScoped<IOrderService, OrderService>();

builder.Services.AddOpenApi();
builder.Services.AddOutputCache();
builder.Services.AddRateLimiter(options =>
{
    options.AddFixedWindowLimiter("api", opt =>
    {
        opt.Window = TimeSpan.FromMinutes(1);
        opt.PermitLimit = 60;
        opt.QueueLimit = 0;
    });
});
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowClient", policy =>
        policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());
});

var app = builder.Build();

app.UseRequestLocalization("en-US");
app.UseMiddleware<RequestTimingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

var hasHttps = (Environment.GetEnvironmentVariable("ASPNETCORE_URLS") ?? string.Empty).Contains("https://", StringComparison.OrdinalIgnoreCase);
if (!inContainer && hasHttps)
{
    app.UseHttpsRedirection();
}
app.UseStaticFiles();
app.UseRouting();

app.UseCors("AllowClient");
app.UseRateLimiter();
app.UseOutputCache();
app.UseSession();

app.UseAuthentication();
app.UseAuthorization();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    if (db.Database.IsSqlite())
    {
        var connStr = app.Configuration.GetConnectionString("SqliteConnection") ?? "Data Source=WebBanHang.db";
        var dsPrefix = "Data Source=";
        var idx = connStr.IndexOf(dsPrefix, StringComparison.OrdinalIgnoreCase);
        if (idx >= 0)
        {
            var dbPath = connStr[(idx + dsPrefix.Length)..].Split(';')[0].Trim();
            var dir = Path.GetDirectoryName(dbPath);
            if (!string.IsNullOrWhiteSpace(dir)) Directory.CreateDirectory(dir);
        }
    }
    await db.Database.MigrateAsync();
}

await DbSeeder.SeedAsync(app.Services, app.Configuration, app.Environment);

var hasStaticManifest = File.Exists(Path.Combine(AppContext.BaseDirectory, "WebBanHang.staticwebassets.endpoints.json"));
if (hasStaticManifest)
{
    app.MapStaticAssets();
}

var areasRoute = app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Product}/{action=Index}/{id?}");

var defaultRoute = app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

var razorPages = app.MapRazorPages();

if (hasStaticManifest)
{
    areasRoute.WithStaticAssets();
    defaultRoute.WithStaticAssets();
    razorPages.WithStaticAssets();
}

if (!inContainer && Environment.GetEnvironmentVariable("KOVATECH_NO_BROWSER") != "1")
{
    app.Lifetime.ApplicationStarted.Register(() =>
    {
        var url = app.Urls.FirstOrDefault(u => u.StartsWith("http://", StringComparison.OrdinalIgnoreCase)) ?? "http://localhost:5050";
        Console.WriteLine();
        Console.WriteLine("==================================================");
        Console.WriteLine($"  KovaTech Store dang chay tai: {url}");
        Console.WriteLine("  Admin: admin@webbanhang.com / Admin@123");
        Console.WriteLine("  Giu cua so nay mo khi su dung (Ctrl+C de tat).");
        Console.WriteLine("==================================================");
        try
        {
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
            {
                FileName = url,
                UseShellExecute = true
            });
        }
        catch { }
    });
}

try
{
    app.Run();
}
catch (Exception ex)
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("Loi khoi dong KovaTech: " + ex.Message);
    Console.ResetColor();
    if (!inContainer && Environment.GetEnvironmentVariable("KOVATECH_NO_BROWSER") != "1")
    {
        Console.WriteLine("Nhan phim bat ky de dong...");
        Console.ReadKey();
    }
}
