using WebBanHang.Models;

namespace WebBanHang.Services;

public interface IOrderService
{
    Task<(bool Success, string? Error, Order? Order)> PlaceOrderAsync(string userId, CheckoutViewModel model);
    Task<(bool Valid, decimal DiscountAmount, string? Error)> ValidateCouponAsync(string? code, decimal subtotal);
}
