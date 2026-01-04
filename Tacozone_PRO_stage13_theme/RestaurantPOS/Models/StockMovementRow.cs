namespace RestaurantPOS.Models;

public class StockMovementRow
{
    public string At { get; set; } = "";
    public string User { get; set; } = "";
    public string Item { get; set; } = "";
    public decimal QtyChange { get; set; }
    public string Reason { get; set; } = "";
    public long? OrderId { get; set; }
}
