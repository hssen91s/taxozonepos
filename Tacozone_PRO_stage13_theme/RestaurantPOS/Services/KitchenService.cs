using RestaurantPOS.Data;
using RestaurantPOS.Models;

namespace RestaurantPOS.Services;

public static class KitchenService
{
    public static List<KitchenOrder> GetActiveKitchenOrders()
    {
        var list = new List<KitchenOrder>();
        using var con = Db.GetConnection();
        con.Open();

        using var cmd = con.CreateCommand();
        cmd.CommandText = @"
SELECT id, created_at, order_type, table_no, kitchen_status, note, total
FROM orders
WHERE status <> 'CANCELED'
  AND kitchen_status IN ('NEW','IN_PROGRESS','READY')
ORDER BY created_at DESC;";
        using var rd = cmd.ExecuteReader();
        while (rd.Read())
        {
            list.Add(new KitchenOrder
            {
                Id = rd.GetInt64(0),
                CreatedAt = rd.GetString(1),
                OrderType = rd.GetString(2),
                TableNo = rd.IsDBNull(3) ? null : rd.GetString(3),
                KitchenStatus = rd.GetString(4),
                Note = rd.IsDBNull(5) ? null : rd.GetString(5),
                Total = (decimal)rd.GetDouble(6)
            });
        }
        return list;
    }

    public static List<CartItem> GetOrderItems(long orderId)
    {
        using var con = Db.GetConnection();
        con.Open();
        var items = new List<CartItem>();
        using var cmd = con.CreateCommand();
        cmd.CommandText = @"
SELECT oi.product_id, c.name as cat, p.name, oi.qty, oi.unit_price, oi.note
FROM order_items oi
JOIN products p ON p.id=oi.product_id
JOIN categories c ON c.id=p.category_id
WHERE oi.order_id=$id
ORDER BY oi.id;";
        cmd.Parameters.AddWithValue("$id", orderId);
        using var rd = cmd.ExecuteReader();
        while (rd.Read())
        {
            items.Add(new CartItem
            {
                ProductId = rd.GetInt64(0),
                Name = $"{rd.GetString(1)} - {rd.GetString(2)}",
                Qty = rd.GetInt32(3),
                UnitPrice = (decimal)rd.GetDouble(4),
                Note = rd.IsDBNull(5) ? null : rd.GetString(5)
            });
        }
        return items;
    }

    public static void SetKitchenStatus(long orderId, string status)
    {
        if (!new[] { "NEW", "IN_PROGRESS", "READY", "SERVED" }.Contains(status))
            throw new Exception("Invalid kitchen status.");

        using var con = Db.GetConnection();
        con.Open();
        using var cmd = con.CreateCommand();
        cmd.CommandText = @"
UPDATE orders
SET kitchen_status=$s, kitchen_updated_at=$at
WHERE id=$id;";
        cmd.Parameters.AddWithValue("$s", status);
        cmd.Parameters.AddWithValue("$at", DateTime.UtcNow.ToString("s"));
        cmd.Parameters.AddWithValue("$id", orderId);
        cmd.ExecuteNonQuery();
    }
}
