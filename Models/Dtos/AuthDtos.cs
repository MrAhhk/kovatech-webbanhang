using System.ComponentModel.DataAnnotations;

namespace WebBanHang.Models.Dtos;

public class LoginRequestDto
{
    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string Password { get; set; } = string.Empty;
}

public record LoginResponseDto(
    string Token,
    DateTime ExpiresAt,
    string Email,
    IList<string> Roles);
