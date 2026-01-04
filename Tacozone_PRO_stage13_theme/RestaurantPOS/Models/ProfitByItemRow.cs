namespace RestaurantPOS.Models;

public class ProfitByItemRow
{
    public string Category { get; set; } = "";
    public string Item { get; set; } = "";
    public int Qty { get; set; }
    public decimal Revenue { get; set; }
    public decimal Cost { get; set; }
    public decimal Profit { get; set; }
}
