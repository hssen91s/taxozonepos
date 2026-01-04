namespace RestaurantPOS.Models;

public class LowStockRow
{
    public string Category { get; set; } = "";
    public string Item { get; set; } = "";
    public decimal StockQty { get; set; }
    public decimal StockMin { get; set; }
}
