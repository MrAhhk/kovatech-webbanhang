using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebBanHang.Data;
using WebBanHang.Helpers;

namespace WebBanHang.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Policy = SD.Policy_ManageOrders)]
public class OrderController(ApplicationDbContext context) : Controller
{
    public async Task<IActionResult> Index()
    {
        var orders = await context.Orders
            .Include(o => o.ApplicationUser)
            .Include(o => o.OrderDetails)
            .OrderByDescending(o => o.OrderDate)
            .AsNoTracking()
            .ToListAsync();

        return View(orders);
    }

    public async Task<IActionResult> Details(int id)
    {
        var order = await context.Orders
            .Include(o => o.ApplicationUser)
            .Include(o => o.OrderDetails)
            .ThenInclude(d => d.Product)
            .AsNoTracking()
            .FirstOrDefaultAsync(o => o.Id == id);

        if (order is null) return NotFound();
        return View(order);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateStatus(int id, string status)
    {
        var order = await context.Orders.FindAsync(id);
        if (order is null) return NotFound();

        if (SD.AllOrderStatuses.Contains(status))
        {
            order.Status = status;
            await context.SaveChangesAsync();
            TempData["Message"] = $"Đã cập nhật trạng thái đơn #{id} thành '{status}'";
        }
        return RedirectToAction(nameof(Details), new { id });
    }
}
