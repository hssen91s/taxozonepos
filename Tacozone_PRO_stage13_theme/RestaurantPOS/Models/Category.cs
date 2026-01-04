namespace RestaurantPOS.Models;

public class Category
{
    public long Id { get; set; }
    public string Name { get; set; } = "";
    public int SortOrder { get; set; }
}
