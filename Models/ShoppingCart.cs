namespace WebBanHang.Models;

public class ShoppingCart
{
    public List<CartItem> Items { get; set; } = [];

    public int TotalQuantity => Items.Sum(i => i.Quantity);

    public decimal TotalPrice => Items.Sum(i => i.Subtotal);

    public void AddItem(CartItem item)
    {
        var existing = Items.FirstOrDefault(i => i.ProductId == item.ProductId);
        if (existing is null)
        {
            Items.Add(item);
        }
        else
        {
            existing.Quantity += item.Quantity;
        }
    }

    public void UpdateQuantity(int productId, int quantity)
    {
        var existing = Items.FirstOrDefault(i => i.ProductId == productId);
        if (existing is null) return;

        if (quantity <= 0)
            Items.Remove(existing);
        else
            existing.Quantity = quantity;
    }

    public void RemoveItem(int productId) =>
        Items.RemoveAll(i => i.ProductId == productId);

    public void Clear() => Items.Clear();
}
