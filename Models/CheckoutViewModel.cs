using System.ComponentModel.DataAnnotations;

namespace WebBanHang.Models;

public class CheckoutViewModel
{
    [Required(ErrorMessage = "Vui lòng nhập địa chỉ giao hàng")]
    [StringLength(250)]
    [Display(Name = "Địa chỉ giao hàng")]
    public string ShippingAddress { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập số điện thoại")]
    [StringLength(20)]
    [Display(Name = "Số điện thoại")]
    public string PhoneNumber { get; set; } = string.Empty;

    [StringLength(500)]
    [Display(Name = "Ghi chú")]
    public string? Notes { get; set; }

    [StringLength(30)]
    [Display(Name = "Mã giảm giá")]
    public string? CouponCode { get; set; }

    [StringLength(30)]
    [Display(Name = "Phương thức thanh toán")]
    public string PaymentMethod { get; set; } = "Card";

    public ShoppingCart Cart { get; set; } = new();

    public decimal DiscountAmount { get; set; }

    public decimal FinalTotal => Math.Max(0, Cart.TotalPrice - DiscountAmount);
}
