using Microsoft.AspNetCore.Mvc.RazorPages;
using WebBanHang.Services;

namespace WebBanHang.Areas.Identity.Pages.Account;

public class ForgotPasswordConfirmationModel(
    SmtpEmailSender smtpEmailSender,
    DevEmailPreviewStore devEmailPreview,
    IHostEnvironment env) : PageModel
{
    public string? DevResetUrl { get; set; }

    public void OnGet(string? email = null)
    {
        if (env.IsDevelopment() && !smtpEmailSender.IsConfigured && !string.IsNullOrWhiteSpace(email))
        {
            DevResetUrl = devEmailPreview.GetLink(email);
        }
    }
}
