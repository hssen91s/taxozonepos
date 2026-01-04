namespace RestaurantPOS.Models;

public class CartItem
{
    public long ProductId { get; set; }
    public string Name { get; set; } = "";
    public decimal UnitPrice { get; set; }
    public int Qty { get; set; }
    public string? Note { get; set; }

    public decimal LineTotal => UnitPrice * Qty;
}
