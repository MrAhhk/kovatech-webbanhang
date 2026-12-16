using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebBanHang.Models;

public class Coupon
{
    public int Id { get; set; }

    [Required]
    [StringLength(30)]
    public string Code { get; set; } = string.Empty;

    [Range(1, 100)]
    public int DiscountPercent { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal MaxDiscountAmount { get; set; }

    public DateTime ExpiryDate { get; set; }

    public bool IsActive { get; set; } = true;
}
