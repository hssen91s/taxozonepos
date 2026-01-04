using RestaurantPOS.Data;

namespace RestaurantPOS.Services;

public static class SettingsService
{
    public static string Get(string key, string defaultValue = "")
    {
        using var con = Db.GetConnection();
        con.Open();
        using var cmd = con.CreateCommand();
        cmd.CommandText = "SELECT value FROM settings WHERE key=$k;";
        cmd.Parameters.AddWithValue("$k", key);
        var val = cmd.ExecuteScalar()?.ToString();
        return string.IsNullOrEmpty(val) ? defaultValue : val!;
    }

    public static void Set(string key, string value)
    {
        using var con = Db.GetConnection();
        con.Open();
        using var cmd = con.CreateCommand();
        cmd.CommandText = @"INSERT INTO settings(key,value) VALUES($k,$v)
                            ON CONFLICT(key) DO UPDATE SET value=excluded.value;";
        cmd.Parameters.AddWithValue("$k", key);
        cmd.Parameters.AddWithValue("$v", value);
        cmd.ExecuteNonQuery();
    }
}
