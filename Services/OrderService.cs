using Microsoft.EntityFrameworkCore;
using WebBanHang.Data;
using WebBanHang.Helpers;
using WebBanHang.Models;

namespace WebBanHang.Services;

public class OrderService(ApplicationDbContext context) : IOrderService
{
    public async Task<(bool Valid, decimal DiscountAmount, string? Error)> ValidateCouponAsync(string? code, decimal subtotal)
    {
        if (string.IsNullOrWhiteSpace(code))
            return (true, 0m, null);

        var normalized = code.Trim().ToUpperInvariant();
        var coupon = await context.Coupons.AsNoTracking()
            .FirstOrDefaultAsync(c => c.Code == normalized && c.IsActive);

        if (coupon is null)
            return (false, 0m, "Mã giảm giá không tồn tại hoặc đã ngừng áp dụng");

        if (coupon.ExpiryDate < DateTime.Now)
            return (false, 0m, "Mã giảm giá đã hết hạn");

        var rawDiscount = Math.Round(subtotal * coupon.DiscountPercent / 100m, 0);
        var discount = Math.Min(rawDiscount, coupon.MaxDiscountAmount);
        return (true, discount, null);
    }

    public async Task<(bool Success, string? Error, Order? Order)> PlaceOrderAsync(string userId, CheckoutViewModel model)
    {
        if (model.Cart.Items.Count == 0)
            return (false, "Giỏ hàng đang trống", null);

        await using var tx = await context.Database.BeginTransactionAsync();
        try
        {
            var productIds = model.Cart.Items.Select(i => i.ProductId).Distinct().ToList();
            var dbProducts = await context.Products
                .Where(p => productIds.Contains(p.Id))
                .ToDictionaryAsync(p => p.Id);

            decimal subtotal = 0m;
            var details = new List<OrderDetail>();

            foreach (var item in model.Cart.Items)
            {
                if (!dbProducts.TryGetValue(item.ProductId, out var product))
                    return (false, $"Sản phẩm #{item.ProductId} không còn tồn tại", null);

                if (item.Quantity <= 0)
                    return (false, $"Số lượng sản phẩm {product.Name} không hợp lệ", null);

                if (product.StockQuantity < item.Quantity)
                    return (false, $"Sản phẩm {product.Name} chỉ còn {product.StockQuantity} chiếc trong kho", null);

                product.StockQuantity -= item.Quantity;
                subtotal += product.Price * item.Quantity;

                details.Add(new OrderDetail
                {
                    ProductId = product.Id,
                    Quantity = item.Quantity,
                    Price = product.Price
                });
            }

            var (couponOk, discount, couponError) = await ValidateCouponAsync(model.CouponCode, subtotal);
            if (!couponOk)
                return (false, couponError, null);

            var order = new Order
            {
                UserId = userId,
                OrderDate = DateTime.Now,
                ShippingAddress = model.ShippingAddress.Trim(),
                PhoneNumber = model.PhoneNumber.Trim(),
                Notes = string.IsNullOrWhiteSpace(model.Notes)
                    ? $"Thanh toán: {model.PaymentMethod}"
                    : $"Thanh toán: {model.PaymentMethod} | {model.Notes.Trim()}",
                CouponCode = string.IsNullOrWhiteSpace(model.CouponCode) ? null : model.CouponCode.Trim().ToUpperInvariant(),
                DiscountAmount = discount,
                TotalPrice = Math.Max(0m, subtotal - discount),
                Status = SD.OrderStatus_Pending,
                OrderDetails = details
            };

            context.Orders.Add(order);
            await context.SaveChangesAsync();
            await tx.CommitAsync();

            return (true, null, order);
        }
        catch (Exception ex)
        {
            await tx.RollbackAsync();
            return (false, $"Không thể tạo đơn hàng: {ex.Message}", null);
        }
    }
}
