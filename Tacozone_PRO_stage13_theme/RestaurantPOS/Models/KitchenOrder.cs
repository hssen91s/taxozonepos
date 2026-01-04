namespace RestaurantPOS.Models;

public class KitchenOrder
{
    public long Id { get; set; }
    public string CreatedAt { get; set; } = "";
    public string OrderType { get; set; } = "";
    public string? TableNo { get; set; }
    public string KitchenStatus { get; set; } = "";
    public string? Note { get; set; }
    public decimal Total { get; set; }
}
