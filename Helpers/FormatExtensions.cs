using System.Globalization;

namespace WebBanHang.Helpers;

public static class FormatExtensions
{
    private static readonly CultureInfo Vi = new("vi-VN");

    public static string ToVnd(this decimal value) => value.ToString("N0", Vi) + " đ";
}
