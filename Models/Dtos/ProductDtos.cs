using System.ComponentModel.DataAnnotations;

namespace WebBanHang.Models.Dtos;

public record ProductDto(
    int Id,
    string Name,
    decimal Price,
    string? Description,
    string? ImageUrl,
    int StockQuantity,
    int CategoryId,
    string? CategoryName,
    List<string> GalleryUrls);

public class CreateProductDto
{
    [Required(ErrorMessage = "Vui lòng nhập tên sản phẩm")]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Range(1000, 1_000_000_000)]
    public decimal Price { get; set; }

    public string? Description { get; set; }

    [Range(0, 100_000)]
    public int StockQuantity { get; set; } = 20;

    [Required]
    public int CategoryId { get; set; }
}

public class UpdateProductDto : CreateProductDto
{
}

public record PagedResultDto<T>(
    IEnumerable<T> Items,
    int Page,
    int PageSize,
    int TotalItems,
    int TotalPages);
