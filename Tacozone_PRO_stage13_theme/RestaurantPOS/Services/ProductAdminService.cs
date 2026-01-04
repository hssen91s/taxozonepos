using RestaurantPOS.Data;
using RestaurantPOS.Models;

namespace RestaurantPOS.Services;

public static class ProductAdminService
{
    public static List<ProductAdminRow> GetAllProducts()
    {
        var list = new List<ProductAdminRow>();
        using var con = Db.GetConnection();
        con.Open();
        using var cmd = con.CreateCommand();
        cmd.CommandText = @"
SELECT p.id, p.category_id, c.name, p.name, p.price, p.cost_price, p.stock_qty, p.stock_min, p.is_active, p.sort_order
FROM products p
JOIN categories c ON c.id=p.category_id
ORDER BY c.sort_order, p.sort_order, p.name;";
        using var rd = cmd.ExecuteReader();
        while (rd.Read())
        {
            list.Add(new ProductAdminRow
            {
                Id = rd.GetInt64(0),
                CategoryId = rd.GetInt64(1),
                Category = rd.GetString(2),
                Name = rd.GetString(3),
                Price = (decimal)rd.GetDouble(4),
                CostPrice = (decimal)rd.GetDouble(5),
                StockQty = (decimal)rd.GetDouble(6),
                StockMin = (decimal)rd.GetDouble(7),
                IsActive = rd.GetInt64(8) == 1,
                SortOrder = rd.GetInt32(9)
            });
        }
        return list;
    }

    public static void Create(long categoryId, string name, decimal price, decimal costPrice, decimal stockQty, decimal stockMin, bool isActive, int sortOrder)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new Exception("Name required.");
        using var con = Db.GetConnection();
        con.Open();
        using var cmd = con.CreateCommand();
        cmd.CommandText = @"INSERT INTO products(category_id,name,price,cost_price,stock_qty,stock_min,is_active,sort_order)
                            VALUES($cid,$n,$p,$c,$sq,$sm,$a,$s);";
        cmd.Parameters.AddWithValue("$cid", categoryId);
        cmd.Parameters.AddWithValue("$n", name.Trim());
        cmd.Parameters.AddWithValue("$p", (double)price);
        cmd.Parameters.AddWithValue("$c", (double)costPrice);
        cmd.Parameters.AddWithValue("$sq", (double)stockQty);
        cmd.Parameters.AddWithValue("$sm", (double)stockMin);
        cmd.Parameters.AddWithValue("$a", isActive ? 1 : 0);
        cmd.Parameters.AddWithValue("$s", sortOrder);
        cmd.ExecuteNonQuery();
    }

    public static void Update(long id, long categoryId, string name, decimal price, decimal costPrice, decimal stockQty, decimal stockMin, bool isActive, int sortOrder)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new Exception("Name required.");
        using var con = Db.GetConnection();
        con.Open();
        using var cmd = con.CreateCommand();
        cmd.CommandText = @"UPDATE products
                            SET category_id=$cid, name=$n, price=$p, cost_price=$c, stock_qty=$sq, stock_min=$sm, is_active=$a, sort_order=$s
                            WHERE id=$id;";
        cmd.Parameters.AddWithValue("$cid", categoryId);
        cmd.Parameters.AddWithValue("$n", name.Trim());
        cmd.Parameters.AddWithValue("$p", (double)price);
        cmd.Parameters.AddWithValue("$c", (double)costPrice);
        cmd.Parameters.AddWithValue("$sq", (double)stockQty);
        cmd.Parameters.AddWithValue("$sm", (double)stockMin);
        cmd.Parameters.AddWithValue("$a", isActive ? 1 : 0);
        cmd.Parameters.AddWithValue("$s", sortOrder);
        cmd.Parameters.AddWithValue("$id", id);
        cmd.ExecuteNonQuery();
    }

    public static void Delete(long id)
    {
        using var con = Db.GetConnection();
        con.Open();
        using var cmd = con.CreateCommand();
        cmd.CommandText = "DELETE FROM products WHERE id=$id;";
        cmd.Parameters.AddWithValue("$id", id);
        cmd.ExecuteNonQuery();
    }
}
