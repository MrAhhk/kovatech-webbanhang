using System.ComponentModel.DataAnnotations;

namespace WebBanHang.Attributes;

[AttributeUsage(AttributeTargets.Property)]
public class MaxFileSizeAttribute(long maxBytes) : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is IFormFile file && (file.Length == 0 || file.Length > maxBytes))
        {
            var maxMb = maxBytes / (1024.0 * 1024.0);
            return new ValidationResult($"Dung lượng file phải lớn hơn 0 và tối đa {maxMb:0.#} MB");
        }
        return ValidationResult.Success;
    }
}
