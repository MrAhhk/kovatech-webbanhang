namespace WebBanHang.Helpers;

public static class SD
{
    public const string Role_Admin = "Admin";
    public const string Role_Employee = "Employee";
    public const string Role_Customer = "Customer";
    public const string Policy_AdminOnly = "AdminOnly";
    public const string Policy_ManageOrders = "ManageOrders";
    public const string Policy_DeleteProducts = "DeleteProducts";
    public const string CartSessionKey = "WebBanHang_Cart";
    public const string CouponSessionKey = "WebBanHang_Coupon";

    public const string OrderStatus_Pending = "Chờ xác nhận";
    public const string OrderStatus_Confirmed = "Đã xác nhận";
    public const string OrderStatus_Shipping = "Đang giao";
    public const string OrderStatus_Completed = "Hoàn thành";
    public const string OrderStatus_Cancelled = "Đã hủy";

    public static readonly string[] AllOrderStatuses =
    [
        OrderStatus_Pending,
        OrderStatus_Confirmed,
        OrderStatus_Shipping,
        OrderStatus_Completed,
        OrderStatus_Cancelled
    ];
}
