namespace WebBanHang.Models;

public class ProductListViewModel
{
    public IEnumerable<Product> Items { get; set; } = [];
    public int CurrentPage { get; set; } = 1;
    public int TotalPages { get; set; } = 1;
    public int TotalItems { get; set; }
    public string? Keyword { get; set; }
    public int? CategoryId { get; set; }
    public string? SortOrder { get; set; }
}
