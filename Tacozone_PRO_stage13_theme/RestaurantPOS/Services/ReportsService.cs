using RestaurantPOS.Data;
using RestaurantPOS.Models;

namespace RestaurantPOS.Services;

public static class ReportsService
{
    private static (string FromUtc, string ToUtc) ToUtcRange(DateTime fromLocal, DateTime toLocal)
        => (fromLocal.ToUniversalTime().ToString("s"), toLocal.ToUniversalTime().ToString("s"));

    private static long CurrentBranch() => BranchService.CurrentBranchId();

    public static decimal TotalSales(DateTime fromLocal, DateTime toLocal, long? branchId = null)
    {
        var (f, t) = ToUtcRange(fromLocal, toLocal);
        var b = branchId ?? CurrentBranch();
        using var con = Db.GetConnection();
        con.Open();
        using var cmd = con.CreateCommand();
        cmd.CommandText = @"
SELECT IFNULL(SUM(total),0)
FROM orders
WHERE status='PAID'
AND branch_id=$b
AND datetime(created_at) >= datetime($from)
AND datetime(created_at) <  datetime($to);";
        cmd.Parameters.AddWithValue("$from", f);
        cmd.Parameters.AddWithValue("$to", t);
        cmd.Parameters.AddWithValue("$b", b);
        var val = (double)cmd.ExecuteScalar()!;
        return (decimal)val;
    }

    public static int OrdersCount(DateTime fromLocal, DateTime toLocal, long? branchId = null)
    {
        var (f, t) = ToUtcRange(fromLocal, toLocal);
        var b = branchId ?? CurrentBranch();
        using var con = Db.GetConnection();
        con.Open();
        using var cmd = con.CreateCommand();
        cmd.CommandText = @"
SELECT COUNT(*)
FROM orders
WHERE status='PAID'
AND branch_id=$b
AND datetime(created_at) >= datetime($from)
AND datetime(created_at) <  datetime($to);";
        cmd.Parameters.AddWithValue("$from", f);
        cmd.Parameters.AddWithValue("$to", t);
        cmd.Parameters.AddWithValue("$b", b);
        return Convert.ToInt32((long)cmd.ExecuteScalar()!);
    }

    public static List<SalesByItemRow> SalesByItem(DateTime fromLocal, DateTime toLocal, long? branchId = null)
    {
        var (f, t) = ToUtcRange(fromLocal, toLocal);
        var b = branchId ?? CurrentBranch();
        var list = new List<SalesByItemRow>();
        using var con = Db.GetConnection();
        con.Open();
        using var cmd = con.CreateCommand();
        cmd.CommandText = @"
SELECT c.name as category, p.name as item, SUM(oi.qty) as qty, SUM(oi.line_total) as revenue
FROM order_items oi
JOIN orders o ON o.id=oi.order_id
JOIN products p ON p.id=oi.product_id
JOIN categories c ON c.id=p.category_id
WHERE o.status='PAID'
AND o.branch_id=$b
AND datetime(o.created_at) >= datetime($from)
AND datetime(o.created_at) <  datetime($to)
GROUP BY c.name, p.name
ORDER BY revenue DESC;";
        cmd.Parameters.AddWithValue("$from", f);
        cmd.Parameters.AddWithValue("$to", t);
        cmd.Parameters.AddWithValue("$b", b);
        using var rd = cmd.ExecuteReader();
        while (rd.Read())
        {
            list.Add(new SalesByItemRow
            {
                Category = rd.GetString(0),
                Item = rd.GetString(1),
                Qty = Convert.ToInt32(rd.GetInt64(2)),
                Revenue = (decimal)rd.GetDouble(3)
            });
        }
        return list;
    }

    public static List<SalesByPaymentRow> SalesByPayment(DateTime fromLocal, DateTime toLocal, long? branchId = null)
    {
        var (f, t) = ToUtcRange(fromLocal, toLocal);
        var b = branchId ?? CurrentBranch();
        var list = new List<SalesByPaymentRow>();
        using var con = Db.GetConnection();
        con.Open();
        using var cmd = con.CreateCommand();
        cmd.CommandText = @"
SELECT p.method, IFNULL(SUM(p.amount),0) as amount, COUNT(DISTINCT o.id) as orders_count
FROM payments p
JOIN orders o ON o.id=p.order_id
WHERE o.status='PAID'
AND o.branch_id=$b
AND datetime(o.created_at) >= datetime($from)
AND datetime(o.created_at) <  datetime($to)
GROUP BY p.method
ORDER BY amount DESC;";
        cmd.Parameters.AddWithValue("$from", f);
        cmd.Parameters.AddWithValue("$to", t);
        cmd.Parameters.AddWithValue("$b", b);
        using var rd = cmd.ExecuteReader();
        while (rd.Read())
        {
            list.Add(new SalesByPaymentRow
            {
                Method = rd.GetString(0),
                Amount = (decimal)rd.GetDouble(1),
                OrdersCount = Convert.ToInt32(rd.GetInt64(2))
            });
        }
        return list;
    }

    public static List<ProfitRow> ProfitByItem(DateTime fromLocal, DateTime toLocal, long? branchId = null)
    {
        var (f, t) = ToUtcRange(fromLocal, toLocal);
        var b = branchId ?? CurrentBranch();
        var list = new List<ProfitRow>();
        using var con = Db.GetConnection();
        con.Open();
        using var cmd = con.CreateCommand();
        cmd.CommandText = @"
SELECT c.name, p.name, SUM(oi.qty) as qty, SUM(oi.line_total) as revenue, SUM(oi.qty * p.cost_price) as cost
FROM order_items oi
JOIN orders o ON o.id=oi.order_id
JOIN products p ON p.id=oi.product_id
JOIN categories c ON c.id=p.category_id
WHERE o.status='PAID'
AND o.branch_id=$b
AND datetime(o.created_at) >= datetime($from)
AND datetime(o.created_at) <  datetime($to)
GROUP BY c.name, p.name
ORDER BY (revenue - cost) DESC;";
        cmd.Parameters.AddWithValue("$from", f);
        cmd.Parameters.AddWithValue("$to", t);
        cmd.Parameters.AddWithValue("$b", b);
        using var rd = cmd.ExecuteReader();
        while (rd.Read())
        {
            list.Add(new ProfitRow
            {
                Category = rd.GetString(0),
                Item = rd.GetString(1),
                Qty = Convert.ToInt32(rd.GetInt64(2)),
                Revenue = (decimal)rd.GetDouble(3),
                Cost = (decimal)rd.GetDouble(4),
            });
        }
        return list;
    }

    public static void ZReportCloseDay(long userId, DateTime dayLocal, long? branchId = null)
    {
        var b = branchId ?? CurrentBranch();
        var from = dayLocal.Date;
        var to = dayLocal.Date.AddDays(1);

        var total = TotalSales(from, to, b);
        var count = OrdersCount(from, to, b);
        var byPay = SalesByPayment(from, to, b);
        var paySummary = string.Join(", ", byPay.Select(x => $"{x.Method}:{x.Amount:0.##}({x.OrdersCount})"));

        using var con = Db.GetConnection();
        con.Open();
        using var cmd = con.CreateCommand();
        cmd.CommandText = "INSERT INTO audit_logs(at,user_id,action,details) VALUES ($at,$uid,'Z_REPORT',$d);";
        cmd.Parameters.AddWithValue("$at", DateTime.UtcNow.ToString("s"));
        cmd.Parameters.AddWithValue("$uid", userId);
        cmd.Parameters.AddWithValue("$d", $"Z-Report {from:yyyy-MM-dd} Branch={b}: Orders={count} Total={total:0.##} Pay=[{paySummary}]");
        cmd.ExecuteNonQuery();
    }
}
