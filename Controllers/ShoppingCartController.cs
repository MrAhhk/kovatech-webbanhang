using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebBanHang.Data;
using WebBanHang.Helpers;
using WebBanHang.Models;
using WebBanHang.Repositories;
using WebBanHang.Services;

namespace WebBanHang.Controllers;

public class ShoppingCartController(
    IProductRepository productRepository,
    IOrderService orderService,
    UserManager<ApplicationUser> userManager,
    ApplicationDbContext context) : Controller
{
    private ShoppingCart GetCart() =>
        HttpContext.Session.GetObjectFromJson<ShoppingCart>(SD.CartSessionKey) ?? new ShoppingCart();

    private void SaveCart(ShoppingCart cart) =>
        HttpContext.Session.SetObjectAsJson(SD.CartSessionKey, cart);

    public IActionResult Index()
    {
        var cart = GetCart();
        return View(cart);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddToCart(int productId, int quantity = 1)
    {
        var product = await productRepository.GetByIdAsync(productId);
        if (product is null) return NotFound();

        if (quantity < 1) quantity = 1;

        var cart = GetCart();
        cart.AddItem(new CartItem
        {
            ProductId = product.Id,
            ProductName = product.Name,
            ImageUrl = product.ImageUrl,
            Price = product.Price,
            Quantity = quantity
        });
        SaveCart(cart);

        TempData["Message"] = $"Đã thêm {quantity} × {product.Name} vào giỏ hàng";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult UpdateQuantity(int productId, int quantity)
    {
        var cart = GetCart();
        cart.UpdateQuantity(productId, quantity);
        SaveCart(cart);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult RemoveFromCart(int productId)
    {
        var cart = GetCart();
        cart.RemoveItem(productId);
        SaveCart(cart);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult ClearCart()
    {
        HttpContext.Session.Remove(SD.CartSessionKey);
        HttpContext.Session.Remove(SD.CouponSessionKey);
        return RedirectToAction(nameof(Index));
    }

    [Authorize]
    public async Task<IActionResult> Checkout(string? couponCode)
    {
        var cart = GetCart();
        if (cart.Items.Count == 0)
        {
            TempData["Error"] = "Giỏ hàng đang trống";
            return RedirectToAction(nameof(Index));
        }

        var user = await userManager.GetUserAsync(User);
        var activeCoupon = couponCode ?? HttpContext.Session.GetString(SD.CouponSessionKey);
        var (valid, discount, error) = await orderService.ValidateCouponAsync(activeCoupon, cart.TotalPrice);

        if (!valid && !string.IsNullOrWhiteSpace(activeCoupon))
        {
            TempData["CouponError"] = error;
            activeCoupon = null;
            discount = 0m;
        }
        else if (valid && !string.IsNullOrWhiteSpace(activeCoupon))
        {
            HttpContext.Session.SetString(SD.CouponSessionKey, activeCoupon.Trim().ToUpperInvariant());
        }

        var vm = new CheckoutViewModel
        {
            ShippingAddress = user?.Address ?? string.Empty,
            PhoneNumber = user?.PhoneNumber ?? string.Empty,
            CouponCode = activeCoupon,
            Cart = cart,
            DiscountAmount = discount
        };

        return View(vm);
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Checkout(CheckoutViewModel model)
    {
        var cart = GetCart();
        model.Cart = cart;

        if (!ModelState.IsValid)
        {
            var (_, d, _) = await orderService.ValidateCouponAsync(model.CouponCode, cart.TotalPrice);
            model.DiscountAmount = d;
            return View(model);
        }

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId)) return Challenge();

        var (success, error, order) = await orderService.PlaceOrderAsync(userId, model);
        if (!success || order is null)
        {
            ModelState.AddModelError(string.Empty, error ?? "Đặt hàng thất bại");
            var (_, d, _) = await orderService.ValidateCouponAsync(model.CouponCode, cart.TotalPrice);
            model.DiscountAmount = d;
            return View(model);
        }

        HttpContext.Session.Remove(SD.CartSessionKey);
        HttpContext.Session.Remove(SD.CouponSessionKey);

        return RedirectToAction(nameof(OrderSuccess), new { id = order.Id });
    }

    [Authorize]
    public async Task<IActionResult> OrderSuccess(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var order = await context.Orders
            .Include(o => o.OrderDetails)
            .ThenInclude(d => d.Product)
            .AsNoTracking()
            .FirstOrDefaultAsync(o => o.Id == id && o.UserId == userId);

        if (order is null) return NotFound();
        return View(order);
    }
}
