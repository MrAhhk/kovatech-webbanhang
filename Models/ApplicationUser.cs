using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace WebBanHang.Models;

public class ApplicationUser : IdentityUser
{
    [StringLength(100)]
    [Display(Name = "Họ và tên")]
    public string? FullName { get; set; }

    [StringLength(250)]
    [Display(Name = "Địa chỉ")]
    public string? Address { get; set; }
}
