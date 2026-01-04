using RestaurantPOS.Data;
using RestaurantPOS.Models;

namespace RestaurantPOS.Services;

public static class AuthService
{
    public static User? Login(string username, string pin)
    {
        using var con = Db.GetConnection();
        con.Open();

        using var cmd = con.CreateCommand();
        cmd.CommandText = "SELECT id, username, role FROM users WHERE username=$u AND pin=$p";
        cmd.Parameters.AddWithValue("$u", username);
        cmd.Parameters.AddWithValue("$p", pin);

        using var rd = cmd.ExecuteReader();
        if (!rd.Read()) return null;

        return new User
        {
            Id = rd.GetInt64(0),
            Username = rd.GetString(1),
            Role = rd.GetString(2)
        };
    }
}
