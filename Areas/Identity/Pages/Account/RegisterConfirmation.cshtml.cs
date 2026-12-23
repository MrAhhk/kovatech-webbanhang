using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WebBanHang.Models;
using WebBanHang.Services;

namespace WebBanHang.Areas.Identity.Pages.Account;

public class RegisterConfirmationModel(
    UserManager<ApplicationUser> userManager,
    SmtpEmailSender smtpEmailSender,
    DevEmailPreviewStore devEmailPreview,
    IHostEnvironment env) : PageModel
{
    public string Email { get; set; } = string.Empty;
    public string? DevConfirmUrl { get; set; }

    public async Task<IActionResult> OnGetAsync(string? email, string? returnUrl = null)
    {
        if (string.IsNullOrWhiteSpace(email))
            return RedirectToPage("/Index");

        var user = await userManager.FindByEmailAsync(email);
        if (user is null)
            return NotFound($"Không tìm thấy tài khoản với email '{email}'.");

        Email = email;
        if (env.IsDevelopment() && !smtpEmailSender.IsConfigured)
        {
            DevConfirmUrl = devEmailPreview.GetLink(email);
        }

        return Page();
    }
}
