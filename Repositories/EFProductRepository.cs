using Microsoft.EntityFrameworkCore;
using WebBanHang.Data;
using WebBanHang.Models;

namespace WebBanHang.Repositories;

public class EFProductRepository(ApplicationDbContext context) : IProductRepository
{
    public async Task<IEnumerable<Product>> GetAllAsync() =>
        await context.Products
            .Include(p => p.Category)
            .Include(p => p.Images)
            .AsNoTracking()
            .OrderByDescending(p => p.Id)
            .ToListAsync();

    public async Task<Product?> GetByIdAsync(int id, bool includeDeleted = false)
    {
        IQueryable<Product> query = context.Products
            .Include(p => p.Category)
            .Include(p => p.Images);

        if (includeDeleted)
            query = query.IgnoreQueryFilters();

        return await query.FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<IEnumerable<Product>> SearchAsync(string? keyword, int? categoryId)
    {
        IQueryable<Product> query = context.Products.Include(p => p.Category);

        if (!string.IsNullOrWhiteSpace(keyword))
            query = query.Where(p => p.Name.Contains(keyword));

        if (categoryId is not null)
            query = query.Where(p => p.CategoryId == categoryId);

        return await query.AsNoTracking().OrderBy(p => p.Name).ToListAsync();
    }

    public async Task<(IEnumerable<Product> Items, int TotalItems)> SearchPagedAsync(
        string? keyword, int? categoryId, string? sortOrder, int page, int pageSize)
    {
        IQueryable<Product> query = context.Products
            .Include(p => p.Category)
            .Include(p => p.Images);

        if (!string.IsNullOrWhiteSpace(keyword))
            query = query.Where(p => p.Name.Contains(keyword));

        if (categoryId is not null)
            query = query.Where(p => p.CategoryId == categoryId);

        var total = await query.CountAsync();

        query = sortOrder switch
        {
            "price-asc" => query.OrderBy(p => p.Price),
            "price-desc" => query.OrderByDescending(p => p.Price),
            "newest" => query.OrderByDescending(p => p.Id),
            _ => query.OrderBy(p => p.Name)
        };

        var items = await query.AsNoTracking()
            .Skip((Math.Max(1, page) - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (items, total);
    }

    public async Task AddAsync(Product product)
    {
        context.Products.Add(product);
        await context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Product product, byte[]? originalRowVersion = null)
    {
        if (originalRowVersion is { Length: > 0 })
        {
            context.Entry(product).Property(p => p.RowVersion).OriginalValue = originalRowVersion;
        }
        else if (context.Entry(product).State == EntityState.Detached)
        {
            context.Products.Update(product);
        }

        await context.SaveChangesAsync();
    }

    public async Task SoftDeleteAsync(int id)
    {
        var product = await context.Products.FindAsync(id);
        if (product is null) return;
        product.IsDeleted = true;
        await context.SaveChangesAsync();
    }

    public async Task<IEnumerable<Product>> GetDeletedAsync() =>
        await context.Products
            .IgnoreQueryFilters()
            .Include(p => p.Category)
            .Where(p => p.IsDeleted)
            .AsNoTracking()
            .OrderByDescending(p => p.UpdatedAt)
            .ToListAsync();

    public async Task RestoreAsync(int id)
    {
        var product = await context.Products
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(p => p.Id == id && p.IsDeleted);
        if (product is null) return;
        product.IsDeleted = false;
        await context.SaveChangesAsync();
    }

    public async Task PermanentDeleteAsync(int id)
    {
        var product = await context.Products
            .IgnoreQueryFilters()
            .Include(p => p.Images)
            .FirstOrDefaultAsync(p => p.Id == id);
        if (product is null) return;
        context.Products.Remove(product);
        await context.SaveChangesAsync();
    }
}
