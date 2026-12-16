using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebBanHang.Models;

public class Product : IAuditable
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập tên sản phẩm")]
    [StringLength(100, ErrorMessage = "Tên tối đa 100 ký tự")]
    [Display(Name = "Tên sản phẩm")]
    public string Name { get; set; } = string.Empty;

    [Range(1000, 1_000_000_000, ErrorMessage = "Giá từ 1.000 đến 1.000.000.000")]
    [Column(TypeName = "decimal(18,2)")]
    [Display(Name = "Giá")]
    public decimal Price { get; set; }

    [Display(Name = "Mô tả")]
    public string? Description { get; set; }

    [Display(Name = "Ảnh đại diện")]
    public string? ImageUrl { get; set; }

    [Range(0, 100_000, ErrorMessage = "Tồn kho từ 0 đến 100.000")]
    [Display(Name = "Tồn kho")]
    public int StockQuantity { get; set; } = 20;

    [Display(Name = "Danh mục")]
    public int CategoryId { get; set; }

    public Category? Category { get; set; }

    public List<ProductImage> Images { get; set; } = [];

    public bool IsDeleted { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    [Timestamp]
    public byte[] RowVersion { get; set; } = [1, 0, 0, 0, 0, 0, 0, 1];
}
