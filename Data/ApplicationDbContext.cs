using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using WebBanHang.Models;

namespace WebBanHang.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<ProductImage> ProductImages => Set<ProductImage>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderDetail> OrderDetails => Set<OrderDetail>();
    public DbSet<Coupon> Coupons => Set<Coupon>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Product>()
            .HasOne(p => p.Category)
            .WithMany(c => c.Products)
            .HasForeignKey(p => p.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Product>()
            .HasQueryFilter(p => !p.IsDeleted);

        if (Database.IsSqlite() || Database.IsNpgsql())
        {
            modelBuilder.Entity<Product>()
                .Property(p => p.RowVersion)
                .ValueGeneratedNever();
        }

        modelBuilder.Entity<ProductImage>()
            .HasOne(pi => pi.Product)
            .WithMany(p => p.Images)
            .HasForeignKey(pi => pi.ProductId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Category>().HasData(
            new Category { Id = 1, Name = "Laptop" },
            new Category { Id = 2, Name = "Điện thoại" },
            new Category { Id = 3, Name = "Phụ kiện" }
        );

        modelBuilder.Entity<Coupon>().HasData(
            new Coupon
            {
                Id = 1,
                Code = "GIAM10",
                DiscountPercent = 10,
                MaxDiscountAmount = 1_000_000m,
                ExpiryDate = new DateTime(2028, 12, 31),
                IsActive = true
            },
            new Coupon
            {
                Id = 2,
                Code = "TECH20",
                DiscountPercent = 20,
                MaxDiscountAmount = 2_000_000m,
                ExpiryDate = new DateTime(2028, 12, 31),
                IsActive = true
            }
        );
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var now = DateTime.Now;
        foreach (var entry in ChangeTracker.Entries<IAuditable>())
        {
            if (entry.State == EntityState.Added)
                entry.Entity.CreatedAt = now;

            if (entry.State is EntityState.Added or EntityState.Modified)
                entry.Entity.UpdatedAt = now;
        }

        if (Database.IsSqlite() || Database.IsNpgsql())
        {
            foreach (var entry in ChangeTracker.Entries<Product>())
            {
                if (entry.State is EntityState.Added or EntityState.Modified)
                    entry.Entity.RowVersion = Guid.NewGuid().ToByteArray();
            }
        }

        return await base.SaveChangesAsync(cancellationToken);
    }
}
