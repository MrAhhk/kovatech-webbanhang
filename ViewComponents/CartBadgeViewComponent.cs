using Microsoft.AspNetCore.Mvc;
using WebBanHang.Helpers;
using WebBanHang.Models;

namespace WebBanHang.ViewComponents;

public class CartBadgeViewComponent : ViewComponent
{
    public IViewComponentResult Invoke()
    {
        var cart = HttpContext.Session.GetObjectFromJson<ShoppingCart>(SD.CartSessionKey);
        return View(cart?.TotalQuantity ?? 0);
    }
}
