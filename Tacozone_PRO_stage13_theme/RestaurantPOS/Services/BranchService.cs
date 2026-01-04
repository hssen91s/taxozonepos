using RestaurantPOS.Data;
using RestaurantPOS.Models;

namespace RestaurantPOS.Services;

public static class BranchService
{
    public static List<Branch> GetBranches()
    {
        var list = new List<Branch>();
        using var con = Db.GetConnection();
        con.Open();
        using var cmd = con.CreateCommand();
        cmd.CommandText = "SELECT id, name FROM branches ORDER BY name;";
        using var rd = cmd.ExecuteReader();
        while (rd.Read())
            list.Add(new Branch { Id = rd.GetInt64(0), Name = rd.GetString(1) });
        return list;
    }

    public static long CurrentBranchId()
    {
        var v = SettingsService.Get("current_branch_id", "1");
        return long.TryParse(v, out var id) ? id : 1;
    }

    public static void SetCurrentBranch(long id) => SettingsService.Set("current_branch_id", id.ToString());
}
