namespace RestaurantPOS.Models;

public class SalesByPaymentRow
{
    public string Method { get; set; } = "";
    public decimal Amount { get; set; }
    public int OrdersCount { get; set; }
}
