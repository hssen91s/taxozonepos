using RestaurantPOS.Data;
using RestaurantPOS.Models;

namespace RestaurantPOS.Services;

public static class InventoryService
{
    public static void DeductForSale(long userId, List<CartItem> items)
    {
        using var con = Db.GetConnection();
        con.Open();
        using var tx = con.BeginTransaction();

        foreach (var it in items)
        {
            using (var cmd = con.CreateCommand())
            {
                cmd.Transaction = tx;
                cmd.CommandText = "UPDATE products SET stock_qty = stock_qty - $q WHERE id=$id;";
                cmd.Parameters.AddWithValue("$q", (double)it.Qty);
                cmd.Parameters.AddWithValue("$id", it.ProductId);
                cmd.ExecuteNonQuery();
            }

            using (var mv = con.CreateCommand())
            {
                mv.Transaction = tx;
                mv.CommandText = @"INSERT INTO inventory_movements(at,product_id,delta,reason,user_id)
                                   VALUES($at,$pid,$d,'SALE',$uid);";
                mv.Parameters.AddWithValue("$at", DateTime.UtcNow.ToString("s"));
                mv.Parameters.AddWithValue("$pid", it.ProductId);
                mv.Parameters.AddWithValue("$d", -(double)it.Qty);
                mv.Parameters.AddWithValue("$uid", userId);
                mv.ExecuteNonQuery();
            }
        }

        tx.Commit();
    }

    public static void Adjust(long userId, long productId, decimal delta, string reason)
    {
        using var con = Db.GetConnection();
        con.Open();
        using var tx = con.BeginTransaction();

        using (var cmd = con.CreateCommand())
        {
            cmd.Transaction = tx;
            cmd.CommandText = "UPDATE products SET stock_qty = stock_qty + $d WHERE id=$id;";
            cmd.Parameters.AddWithValue("$d", (double)delta);
            cmd.Parameters.AddWithValue("$id", productId);
            cmd.ExecuteNonQuery();
        }

        using (var mv = con.CreateCommand())
        {
            mv.Transaction = tx;
            mv.CommandText = @"INSERT INTO inventory_movements(at,product_id,delta,reason,user_id)
                               VALUES($at,$pid,$d,$r,$uid);";
            mv.Parameters.AddWithValue("$at", DateTime.UtcNow.ToString("s"));
            mv.Parameters.AddWithValue("$pid", productId);
            mv.Parameters.AddWithValue("$d", (double)delta);
            mv.Parameters.AddWithValue("$r", reason);
            mv.Parameters.AddWithValue("$uid", userId);
            mv.ExecuteNonQuery();
        }

        tx.Commit();
    }

    public static List<LowStockRow> GetLowStock()
    {
        var list = new List<LowStockRow>();
        using var con = Db.GetConnection();
        con.Open();
        using var cmd = con.CreateCommand();
        cmd.CommandText = @"
SELECT c.name, p.name, p.stock_qty, p.stock_min
FROM products p
JOIN categories c ON c.id=p.category_id
WHERE p.stock_min > 0 AND p.stock_qty <= p.stock_min
ORDER BY (p.stock_qty - p.stock_min), c.sort_order, p.sort_order;";
        using var rd = cmd.ExecuteReader();
        while (rd.Read())
        {
            list.Add(new LowStockRow
            {
                Category = rd.GetString(0),
                Item = rd.GetString(1),
                StockQty = (decimal)rd.GetDouble(2),
                StockMin = (decimal)rd.GetDouble(3),
            });
        }
        return list;
    }

    public static List<(long Id, string Name, string Category, decimal Price, decimal Cost, decimal Stock, decimal Min, bool Active, int Sort)> ProductsForStock()
    {
        var list = new List<(long, string, string, decimal, decimal, decimal, decimal, bool, int)>();
        using var con = Db.GetConnection();
        con.Open();
        using var cmd = con.CreateCommand();
        cmd.CommandText = @"
SELECT p.id, p.name, c.name, p.price, p.cost_price, p.stock_qty, p.stock_min, p.is_active, p.sort_order
FROM products p
JOIN categories c ON c.id=p.category_id
ORDER BY c.sort_order, p.sort_order, p.name;";
        using var rd = cmd.ExecuteReader();
        while (rd.Read())
        {
            list.Add((
                rd.GetInt64(0),
                rd.GetString(1),
                rd.GetString(2),
                (decimal)rd.GetDouble(3),
                (decimal)rd.GetDouble(4),
                (decimal)rd.GetDouble(5),
                (decimal)rd.GetDouble(6),
                rd.GetInt64(7) == 1,
                rd.GetInt32(8)
            ));
        }
        return list;
    }

    public static void UpdateProductStockFields(long productId, decimal cost, decimal stock, decimal min)
    {
        using var con = Db.GetConnection();
        con.Open();
        using var cmd = con.CreateCommand();
        cmd.CommandText = "UPDATE products SET cost_price=$c, stock_qty=$q, stock_min=$m WHERE id=$id;";
        cmd.Parameters.AddWithValue("$c", (double)cost);
        cmd.Parameters.AddWithValue("$q", (double)stock);
        cmd.Parameters.AddWithValue("$m", (double)min);
        cmd.Parameters.AddWithValue("$id", productId);
        cmd.ExecuteNonQuery();
    }
}
