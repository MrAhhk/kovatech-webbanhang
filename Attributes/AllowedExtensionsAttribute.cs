using System.ComponentModel.DataAnnotations;

namespace WebBanHang.Attributes;

[AttributeUsage(AttributeTargets.Property)]
public class AllowedExtensionsAttribute(params string[] extensions) : ValidationAttribute
{
    private readonly string[] _extensions = extensions.Select(e => e.ToLowerInvariant()).ToArray();

    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is IFormFile file)
        {
            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!_extensions.Contains(ext))
            {
                return new ValidationResult($"Chỉ chấp nhận định dạng: {string.Join(", ", _extensions)}");
            }
        }
        return ValidationResult.Success;
    }
}
