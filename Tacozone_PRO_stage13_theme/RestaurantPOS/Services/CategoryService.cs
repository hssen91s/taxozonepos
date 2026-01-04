using RestaurantPOS.Data;
using RestaurantPOS.Models;

namespace RestaurantPOS.Services;

public static class CategoryService
{
    public static List<Category> GetCategories()
    {
        var list = new List<Category>();
        using var con = Db.GetConnection();
        con.Open();
        using var cmd = con.CreateCommand();
        cmd.CommandText = "SELECT id, name, sort_order FROM categories ORDER BY sort_order, name;";
        using var rd = cmd.ExecuteReader();
        while (rd.Read())
        {
            list.Add(new Category
            {
                Id = rd.GetInt64(0),
                Name = rd.GetString(1),
                SortOrder = rd.GetInt32(2)
            });
        }
        return list;
    }

    public static long Create(string name, int sortOrder = 999)
    {
        using var con = Db.GetConnection();
        con.Open();
        using var cmd = con.CreateCommand();
        cmd.CommandText = "INSERT INTO categories(name,sort_order) VALUES($n,$s); SELECT last_insert_rowid();";
        cmd.Parameters.AddWithValue("$n", name.Trim());
        cmd.Parameters.AddWithValue("$s", sortOrder);
        return (long)cmd.ExecuteScalar()!;
    }
}
