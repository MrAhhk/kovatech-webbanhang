using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.WebUtilities;
using WebBanHang.Models;

namespace WebBanHang.Areas.Identity.Pages.Account;

public class ConfirmEmailModel(UserManager<ApplicationUser> userManager) : PageModel
{
    public string StatusMessage { get; set; } = string.Empty;
    public bool IsSuccess { get; set; }

    public async Task<IActionResult> OnGetAsync(string? userId, string? code)
    {
        if (string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(code))
            return RedirectToPage("./Login");

        var user = await userManager.FindByIdAsync(userId);
        if (user is null)
        {
            StatusMessage = "Không tìm thấy tài khoản cần xác nhận.";
            return Page();
        }

        try
        {
            var decodedCode = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(code));
            var result = await userManager.ConfirmEmailAsync(user, decodedCode);
            IsSuccess = result.Succeeded;
            StatusMessage = result.Succeeded
                ? "Email của bạn đã được xác nhận thành công. Bạn có thể đăng nhập ngay bây giờ."
                : "Liên kết xác nhận không hợp lệ hoặc đã hết hạn.";
        }
        catch
        {
            IsSuccess = false;
            StatusMessage = "Mã xác nhận không đúng định dạng.";
        }

        return Page();
    }
}
