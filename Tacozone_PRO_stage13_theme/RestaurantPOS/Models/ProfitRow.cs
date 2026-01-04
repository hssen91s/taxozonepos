namespace RestaurantPOS.Models;

public class ProfitRow
{
    public string Category { get; set; } = "";
    public string Item { get; set; } = "";
    public int Qty { get; set; }
    public decimal Revenue { get; set; }
    public decimal Cost { get; set; }
    public decimal Profit => Revenue - Cost;
}
