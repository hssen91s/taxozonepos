using RestaurantPOS.Data;
using RestaurantPOS.Models;

namespace RestaurantPOS.Services;

public static class ProductService
{
    public static List<Product> GetActiveProducts()
    {
        var list = new List<Product>();
        using var con = Db.GetConnection();
        con.Open();

        using var cmd = con.CreateCommand();
        cmd.CommandText = @"
SELECT p.id, c.name as category, p.name, p.price
FROM products p
JOIN categories c ON c.id=p.category_id
WHERE p.is_active=1
ORDER BY c.sort_order, p.sort_order, p.name;";
        using var rd = cmd.ExecuteReader();
        while (rd.Read())
        {
            list.Add(new Product
            {
                Id = rd.GetInt64(0),
                CategoryName = rd.GetString(1),
                Name = rd.GetString(2),
                Price = (decimal)rd.GetDouble(3)
            });
        }
        return list;
    }
}
