using System.ComponentModel.DataAnnotations;

namespace WebBanHang.Models.Dtos;

public record CategoryDto(int Id, string Name, int ProductCount);

public class CreateCategoryDto
{
    [Required(ErrorMessage = "Vui lòng nhập tên danh mục")]
    [StringLength(50)]
    public string Name { get; set; } = string.Empty;
}
