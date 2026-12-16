using WebBanHang.Models;

namespace WebBanHang.Repositories;

public interface IProductRepository
{
    Task<IEnumerable<Product>> GetAllAsync();
    Task<Product?> GetByIdAsync(int id, bool includeDeleted = false);
    Task<IEnumerable<Product>> SearchAsync(string? keyword, int? categoryId);
    Task<(IEnumerable<Product> Items, int TotalItems)> SearchPagedAsync(
        string? keyword, int? categoryId, string? sortOrder, int page, int pageSize);
    Task AddAsync(Product product);
    Task UpdateAsync(Product product, byte[]? originalRowVersion = null);
    Task SoftDeleteAsync(int id);
    Task<IEnumerable<Product>> GetDeletedAsync();
    Task RestoreAsync(int id);
    Task PermanentDeleteAsync(int id);
}
