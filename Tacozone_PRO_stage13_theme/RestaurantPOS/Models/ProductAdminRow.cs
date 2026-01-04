namespace RestaurantPOS.Models;

public class ProductAdminRow
{
    public long Id { get; set; }
    public long CategoryId { get; set; }
    public string Category { get; set; } = "";
    public string Name { get; set; } = "";
    public decimal Price { get; set; }
    public decimal CostPrice { get; set; }
    public decimal StockQty { get; set; }
    public decimal StockMin { get; set; }
    public bool IsActive { get; set; }
    public int SortOrder { get; set; }
}
