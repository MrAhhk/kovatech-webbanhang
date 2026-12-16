using System.ComponentModel.DataAnnotations;

namespace WebBanHang.Models;

public class Category
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập tên danh mục")]
    [StringLength(50, ErrorMessage = "Tên danh mục tối đa 50 ký tự")]
    [Display(Name = "Tên danh mục")]
    public string Name { get; set; } = string.Empty;

    public List<Product> Products { get; set; } = [];
}
