using RestaurantPOS.Data;
using RestaurantPOS.Models;

namespace RestaurantPOS.Services;

public static class ProfitService
{
    private static (string FromUtc, string ToUtc) ToUtcRange(DateTime fromLocal, DateTime toLocal)
        => (fromLocal.ToUniversalTime().ToString("s"), toLocal.ToUniversalTime().ToString("s"));

    public static List<ProfitByItemRow> ProfitByItem(DateTime fromLocal, DateTime toLocal)
    {
        var (f, t) = ToUtcRange(fromLocal, toLocal);
        var list = new List<ProfitByItemRow>();
        using var con = Db.GetConnection();
        con.Open();
        using var cmd = con.CreateCommand();
        cmd.CommandText = @"
SELECT c.name as category,
       p.name as item,
       SUM(oi.qty) as qty,
       SUM(oi.line_total) as revenue,
       SUM(oi.qty * p.cost_price) as cost
FROM order_items oi
JOIN orders o ON o.id=oi.order_id
JOIN products p ON p.id=oi.product_id
JOIN categories c ON c.id=p.category_id
WHERE o.status='PAID'
AND datetime(o.created_at) >= datetime($from)
AND datetime(o.created_at) <  datetime($to)
GROUP BY c.name, p.name
ORDER BY revenue DESC;";
        cmd.Parameters.AddWithValue("$from", f);
        cmd.Parameters.AddWithValue("$to", t);
        using var rd = cmd.ExecuteReader();
        while (rd.Read())
        {
            var revenue = (decimal)rd.GetDouble(3);
            var cost = (decimal)rd.GetDouble(4);
            list.Add(new ProfitByItemRow
            {
                Category = rd.GetString(0),
                Item = rd.GetString(1),
                Qty = Convert.ToInt32(rd.GetInt64(2)),
                Revenue = revenue,
                Cost = cost,
                Profit = revenue - cost
            });
        }
        return list;
    }
}
