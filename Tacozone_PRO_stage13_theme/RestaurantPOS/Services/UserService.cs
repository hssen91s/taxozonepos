using RestaurantPOS.Data;
using RestaurantPOS.Models;

namespace RestaurantPOS.Services;

public static class UserService
{
    public static List<User> GetUsers()
    {
        var list = new List<User>();
        using var con = Db.GetConnection();
        con.Open();
        using var cmd = con.CreateCommand();
        cmd.CommandText = "SELECT id, username, role FROM users ORDER BY username;";
        using var rd = cmd.ExecuteReader();
        while (rd.Read())
        {
            list.Add(new User
            {
                Id = rd.GetInt64(0),
                Username = rd.GetString(1),
                Role = rd.GetString(2)
            });
        }
        return list;
    }

    public static void CreateUser(string username, string pin, string role)
    {
        if (string.IsNullOrWhiteSpace(username)) throw new Exception("Username required.");
        if (string.IsNullOrWhiteSpace(pin)) throw new Exception("PIN required.");

        using var con = Db.GetConnection();
        con.Open();
        using var cmd = con.CreateCommand();
        cmd.CommandText = "INSERT INTO users(username,pin,role) VALUES($u,$p,$r);";
        cmd.Parameters.AddWithValue("$u", username.Trim());
        cmd.Parameters.AddWithValue("$p", pin.Trim());
        cmd.Parameters.AddWithValue("$r", role.Trim());
        cmd.ExecuteNonQuery();
    }

    public static void UpdateUser(long id, string username, string? pin, string role)
    {
        if (string.IsNullOrWhiteSpace(username)) throw new Exception("Username required.");
        using var con = Db.GetConnection();
        con.Open();
        using var cmd = con.CreateCommand();
        if (string.IsNullOrWhiteSpace(pin))
        {
            cmd.CommandText = "UPDATE users SET username=$u, role=$r WHERE id=$id;";
            cmd.Parameters.AddWithValue("$u", username.Trim());
            cmd.Parameters.AddWithValue("$r", role.Trim());
            cmd.Parameters.AddWithValue("$id", id);
        }
        else
        {
            cmd.CommandText = "UPDATE users SET username=$u, pin=$p, role=$r WHERE id=$id;";
            cmd.Parameters.AddWithValue("$u", username.Trim());
            cmd.Parameters.AddWithValue("$p", pin.Trim());
            cmd.Parameters.AddWithValue("$r", role.Trim());
            cmd.Parameters.AddWithValue("$id", id);
        }
        cmd.ExecuteNonQuery();
    }

    public static void DeleteUser(long id)
    {
        if (id == 1) throw new Exception("Cannot delete admin default user.");
        using var con = Db.GetConnection();
        con.Open();
        using var cmd = con.CreateCommand();
        cmd.CommandText = "DELETE FROM users WHERE id=$id;";
        cmd.Parameters.AddWithValue("$id", id);
        cmd.ExecuteNonQuery();
    }
}
