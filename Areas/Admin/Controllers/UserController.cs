using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebBanHang.Helpers;
using WebBanHang.Models;

namespace WebBanHang.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Policy = SD.Policy_AdminOnly)]
public class UserController(UserManager<ApplicationUser> userManager) : Controller
{
    public async Task<IActionResult> Index()
    {
        var users = await userManager.Users.OrderBy(u => u.Email).ToListAsync();
        var list = new List<(ApplicationUser User, IList<string> Roles)>();
        foreach (var u in users)
        {
            list.Add((u, await userManager.GetRolesAsync(u)));
        }
        return View(list);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleAdmin(string id)
    {
        var user = await userManager.FindByIdAsync(id);
        if (user is null) return NotFound();

        if (await userManager.IsInRoleAsync(user, SD.Role_Admin))
        {
            await userManager.RemoveFromRoleAsync(user, SD.Role_Admin);
            await userManager.AddToRoleAsync(user, SD.Role_Customer);
            TempData["Message"] = $"Đã chuyển {user.Email} sang vai trò Customer";
        }
        else
        {
            await userManager.AddToRoleAsync(user, SD.Role_Admin);
            TempData["Message"] = $"Đã cấp quyền Admin cho {user.Email}";
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleEmployee(string id)
    {
        var user = await userManager.FindByIdAsync(id);
        if (user is null) return NotFound();

        if (await userManager.IsInRoleAsync(user, SD.Role_Employee))
        {
            await userManager.RemoveFromRoleAsync(user, SD.Role_Employee);
            TempData["Message"] = $"Đã gỡ vai trò Employee của {user.Email}";
        }
        else
        {
            await userManager.AddToRoleAsync(user, SD.Role_Employee);
            TempData["Message"] = $"Đã cấp vai trò Employee cho {user.Email}";
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleLock(string id)
    {
        var user = await userManager.FindByIdAsync(id);
        if (user is null) return NotFound();

        if (user.LockoutEnd is not null && user.LockoutEnd > DateTimeOffset.UtcNow)
        {
            await userManager.SetLockoutEndDateAsync(user, null);
            TempData["Message"] = $"Đã mở khóa tài khoản {user.Email}";
        }
        else
        {
            await userManager.SetLockoutEndDateAsync(user, DateTimeOffset.UtcNow.AddYears(100));
            TempData["Message"] = $"Đã khóa tài khoản {user.Email}";
        }

        return RedirectToAction(nameof(Index));
    }
}
