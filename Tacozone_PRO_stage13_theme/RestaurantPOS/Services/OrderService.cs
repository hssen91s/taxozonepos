using RestaurantPOS.Data;
using RestaurantPOS.Models;

namespace RestaurantPOS.Services;

public static class OrderService
{
    private static void InsertItems(Microsoft.Data.Sqlite.SqliteConnection con, Microsoft.Data.Sqlite.SqliteTransaction tx, long orderId, List<CartItem> cart)
    {
        foreach (var it in cart)
        {
            using var cmd = con.CreateCommand();
            cmd.Transaction = tx;
            cmd.CommandText = @"
INSERT INTO order_items(order_id, product_id, qty, unit_price, line_total, note)
VALUES ($oid, $pid, $qty, $up, $lt, $note);";
            cmd.Parameters.AddWithValue("$oid", orderId);
            cmd.Parameters.AddWithValue("$pid", it.ProductId);
            cmd.Parameters.AddWithValue("$qty", it.Qty);
            cmd.Parameters.AddWithValue("$up", (double)it.UnitPrice);
            cmd.Parameters.AddWithValue("$lt", (double)it.LineTotal);
            cmd.Parameters.AddWithValue("$note", it.Note ?? "");
            cmd.ExecuteNonQuery();
        }
    }

    private static void InsertPayment(Microsoft.Data.Sqlite.SqliteConnection con, Microsoft.Data.Sqlite.SqliteTransaction tx, long orderId, string method, decimal amount)
    {
        using var cmd = con.CreateCommand();
        cmd.Transaction = tx;
        cmd.CommandText = @"
INSERT INTO payments(order_id, method, amount, paid_at)
VALUES ($oid, $m, $a, $at);";
        cmd.Parameters.AddWithValue("$oid", orderId);
        cmd.Parameters.AddWithValue("$m", method);
        cmd.Parameters.AddWithValue("$a", (double)amount);
        cmd.Parameters.AddWithValue("$at", DateTime.UtcNow.ToString("s"));
        cmd.ExecuteNonQuery();
    }


    private static void DecreaseStockForOrder(Microsoft.Data.Sqlite.SqliteConnection con, Microsoft.Data.Sqlite.SqliteTransaction tx, long userId, long orderId)
    {
        // For each order item: stock_qty -= qty
        using var rdCmd = con.CreateCommand();
        rdCmd.Transaction = tx;
        rdCmd.CommandText = "SELECT product_id, qty FROM order_items WHERE order_id=$id;";
        rdCmd.Parameters.AddWithValue("$id", orderId);
        using var rd = rdCmd.ExecuteReader();
        var items = new List<(long pid, int qty)>();
        while (rd.Read()) items.Add((rd.GetInt64(0), rd.GetInt32(1)));

        foreach (var (pid, qty) in items)
        {
            string pname = "Product";
            double current;

            using (var q = con.CreateCommand())
            {
                q.Transaction = tx;
                q.CommandText = "SELECT name, stock_qty FROM products WHERE id=$id;";
                q.Parameters.AddWithValue("$id", pid);
                using var r = q.ExecuteReader();
                if (!r.Read()) continue;
                pname = r.GetString(0);
                current = r.GetDouble(1);
            }

            var next = current - qty;

            if (StockPolicyService.StrictStock() && next < 0)
                throw new Exception($"Stock not enough for: {pname} (need {qty}, have {current:0.##})");

            if (next < 0) next = 0; // non-strict: يسمح بالبيع ويصفر المخزون

            using (var u = con.CreateCommand())
            {
                u.Transaction = tx;
                u.CommandText = "UPDATE products SET stock_qty=$q WHERE id=$id;";
                u.Parameters.AddWithValue("$q", next);
                u.Parameters.AddWithValue("$id", pid);
                u.ExecuteNonQuery();
            }

            using (var mv = con.CreateCommand())
            {
                mv.Transaction = tx;
                mv.CommandText = @"
INSERT INTO stock_movements(at,user_id,product_id,qty_change,reason,ref_order_id)
VALUES($at,$uid,$pid,$chg,'SALE',$oid);";
                mv.Parameters.AddWithValue("$at", DateTime.UtcNow.ToString("s"));
                mv.Parameters.AddWithValue("$uid", userId);
                mv.Parameters.AddWithValue("$pid", pid);
                mv.Parameters.AddWithValue("$chg", -qty);
                mv.Parameters.AddWithValue("$oid", orderId);
                mv.ExecuteNonQuery();
            }
        }
    }

    public static long CreateOpenOrder(
        User user,
        string orderType,
        string? tableNo,
        List<CartItem> cart,
        decimal discount,
        string? note)
    {
        if (cart.Count == 0) throw new Exception("السلة فارغة!");

        using var con = Db.GetConnection();
        con.Open();
        using var tx = con.BeginTransaction();

        var subtotal = cart.Sum(x => x.LineTotal);
        var total = Math.Max(0, subtotal - discount);
        var branchId = BranchService.GetCurrentBranchId();

        long orderId;
        using (var cmd = con.CreateCommand())
        {
            cmd.Transaction = tx;
            cmd.CommandText = @"
INSERT INTO orders(created_at, order_type, status, total, created_by, table_no, discount, note, branch_id)
VALUES ($at, $type, 'OPEN', $total, $uid, $table, $discount, $note, $bid);
SELECT last_insert_rowid();";
            cmd.Parameters.AddWithValue("$at", DateTime.UtcNow.ToString("s"));
            cmd.Parameters.AddWithValue("$type", orderType);
            cmd.Parameters.AddWithValue("$total", (double)total);
            cmd.Parameters.AddWithValue("$uid", user.Id);
            cmd.Parameters.AddWithValue("$table", (object?)tableNo ?? DBNull.Value);
            cmd.Parameters.AddWithValue("$discount", (double)discount);
            cmd.Parameters.AddWithValue("$note", (object?)note ?? DBNull.Value);
            cmd.Parameters.AddWithValue("$bid", branchId);
            orderId = (long)cmd.ExecuteScalar()!;
        }

        InsertItems(con, tx, orderId, cart);

        tx.Commit();
        return orderId;
    }

    public static void UpdateOpenOrder(
        User user,
        long orderId,
        string orderType,
        string? tableNo,
        List<CartItem> cart,
        decimal discount,
        string? note)
    {
        using var con = Db.GetConnection();
        con.Open();
        using var tx = con.BeginTransaction();

        using (var chk = con.CreateCommand())
        {
            chk.Transaction = tx;
            chk.CommandText = "SELECT status FROM orders WHERE id=$id;";
            chk.Parameters.AddWithValue("$id", orderId);
            var st = chk.ExecuteScalar()?.ToString();
            if (st != "OPEN") throw new Exception("لا يمكن تعديل طلب ليس OPEN.");
        }

        var subtotal = cart.Sum(x => x.LineTotal);
        var total = Math.Max(0, subtotal - discount);

        using (var cmd = con.CreateCommand())
        {
            cmd.Transaction = tx;
            cmd.CommandText = @"
UPDATE orders
SET order_type=$type, total=$total, table_no=$table, discount=$discount, note=$note
WHERE id=$id;";
            cmd.Parameters.AddWithValue("$type", orderType);
            cmd.Parameters.AddWithValue("$total", (double)total);
            cmd.Parameters.AddWithValue("$table", (object?)tableNo ?? DBNull.Value);
            cmd.Parameters.AddWithValue("$discount", (double)discount);
            cmd.Parameters.AddWithValue("$note", (object?)note ?? DBNull.Value);
            cmd.Parameters.AddWithValue("$id", orderId);
            cmd.ExecuteNonQuery();
        }

        using (var del = con.CreateCommand())
        {
            del.Transaction = tx;
            del.CommandText = "DELETE FROM order_items WHERE order_id=$id;";
            del.Parameters.AddWithValue("$id", orderId);
            del.ExecuteNonQuery();
        }

        InsertItems(con, tx, orderId, cart);

        tx.Commit();
    }

    public static void CancelOrder(User user, long orderId)
    {
        using var con = Db.GetConnection();
        con.Open();

        using var cmd = con.CreateCommand();
        cmd.CommandText = "UPDATE orders SET status='CANCELED' WHERE id=$id AND status='OPEN';";
        cmd.Parameters.AddWithValue("$id", orderId);
        var n = cmd.ExecuteNonQuery();
        if (n == 0) throw new Exception("لم يتم إلغاء الطلب (ربما ليس OPEN).");
    }

    public static long PayOpenOrder(User user, long orderId, string paymentMethod)
    {
        using var con = Db.GetConnection();
        con.Open();
        using var tx = con.BeginTransaction();

        decimal total;
        using (var cmd = con.CreateCommand())
        {
            cmd.Transaction = tx;
            cmd.CommandText = "SELECT total FROM orders WHERE id=$id AND status='OPEN';";
            cmd.Parameters.AddWithValue("$id", orderId);
            var val = cmd.ExecuteScalar();
            if (val is null) throw new Exception("الطلب غير موجود أو ليس OPEN.");
            total = (decimal)(double)val;
        }

        using (var cmd = con.CreateCommand())
        {
            cmd.Transaction = tx;
            cmd.CommandText = "UPDATE orders SET status='PAID' WHERE id=$id AND status='OPEN';";
            cmd.Parameters.AddWithValue("$id", orderId);
            var n = cmd.ExecuteNonQuery();
            if (n == 0) throw new Exception("فشل الدفع.");
        }

        InsertPayment(con, tx, orderId, paymentMethod, total);
        DecreaseStockForOrder(con, tx, user.Id, orderId);

        tx.Commit();
        return orderId;
    }

    public static long CreatePaidOrder(
        User user,
        string orderType,
        string? tableNo,
        List<CartItem> cart,
        decimal discount,
        string? note,
        string paymentMethod)
    {
        if (cart.Count == 0) throw new Exception("السلة فارغة!");

        using var con = Db.GetConnection();
        con.Open();
        using var tx = con.BeginTransaction();

        var subtotal = cart.Sum(x => x.LineTotal);
        var total = Math.Max(0, subtotal - discount);
        var branchId = BranchService.GetCurrentBranchId();

        long orderId;
        using (var cmd = con.CreateCommand())
        {
            cmd.Transaction = tx;
            cmd.CommandText = @"
INSERT INTO orders(created_at, order_type, status, total, created_by, table_no, discount, note, branch_id)
VALUES ($at, $type, 'PAID', $total, $uid, $table, $discount, $note, $bid);
SELECT last_insert_rowid();";
            cmd.Parameters.AddWithValue("$at", DateTime.UtcNow.ToString("s"));
            cmd.Parameters.AddWithValue("$type", orderType);
            cmd.Parameters.AddWithValue("$total", (double)total);
            cmd.Parameters.AddWithValue("$uid", user.Id);
            cmd.Parameters.AddWithValue("$table", (object?)tableNo ?? DBNull.Value);
            cmd.Parameters.AddWithValue("$discount", (double)discount);
            cmd.Parameters.AddWithValue("$note", (object?)note ?? DBNull.Value);
            cmd.Parameters.AddWithValue("$bid", branchId);
            orderId = (long)cmd.ExecuteScalar()!;
        }

        InsertItems(con, tx, orderId, cart);
        InsertPayment(con, tx, orderId, paymentMethod, total);
        DecreaseStockForOrder(con, tx, user.Id, orderId);

        tx.Commit();
        return orderId;
    }

    public static List<OrderSummary> GetOpenOrders()
    {
        var list = new List<OrderSummary>();
        using var con = Db.GetConnection();
        con.Open();
        using var cmd = con.CreateCommand();
        cmd.CommandText = @"
SELECT id, created_at, order_type, status, table_no, total
FROM orders
WHERE status='OPEN'
ORDER BY created_at DESC;";
        using var rd = cmd.ExecuteReader();
        while (rd.Read())
        {
            list.Add(new OrderSummary
            {
                Id = rd.GetInt64(0),
                CreatedAt = rd.GetString(1),
                OrderType = rd.GetString(2),
                Status = rd.GetString(3),
                TableNo = rd.IsDBNull(4) ? null : rd.GetString(4),
                Total = (decimal)rd.GetDouble(5)
            });
        }
        return list;
    }

    public static (string OrderType, string? TableNo, decimal Discount, string? Note, List<CartItem> Items) LoadOrder(long orderId)
    {
        using var con = Db.GetConnection();
        con.Open();

        string orderType;
        string? tableNo;
        decimal discount;
        string? note;

        using (var cmd = con.CreateCommand())
        {
            cmd.CommandText = "SELECT order_type, table_no, discount, note FROM orders WHERE id=$id;";
            cmd.Parameters.AddWithValue("$id", orderId);
            using var rd = cmd.ExecuteReader();
            if (!rd.Read()) throw new Exception("Order not found.");
            orderType = rd.GetString(0);
            tableNo = rd.IsDBNull(1) ? null : rd.GetString(1);
            discount = rd.IsDBNull(2) ? 0 : (decimal)rd.GetDouble(2);
            note = rd.IsDBNull(3) ? null : rd.GetString(3);
        }

        var items = new List<CartItem>();
        using (var cmd = con.CreateCommand())
        {
            cmd.CommandText = @"
SELECT oi.product_id, p.name, c.name as cat, oi.qty, oi.unit_price, oi.note
FROM order_items oi
JOIN products p ON p.id=oi.product_id
JOIN categories c ON c.id=p.category_id
WHERE oi.order_id=$id
ORDER BY oi.id;";
            cmd.Parameters.AddWithValue("$id", orderId);
            using var rd = cmd.ExecuteReader();
            while (rd.Read())
            {
                var pid = rd.GetInt64(0);
                var pname = rd.GetString(1);
                var cat = rd.GetString(2);
                var qty = rd.GetInt32(3);
                var up = (decimal)rd.GetDouble(4);
                var inote = rd.IsDBNull(5) ? null : rd.GetString(5);

                items.Add(new CartItem
                {
                    ProductId = pid,
                    Name = $"{cat} - {pname}",
                    Qty = qty,
                    UnitPrice = up,
                    Note = inote
                });
            }
        }

        return (orderType, tableNo, discount, note, items);
    }

    public static decimal GetTodaySales()
    {
        using var con = Db.GetConnection();
        con.Open();
        using var cmd = con.CreateCommand();
        cmd.CommandText = @"
SELECT IFNULL(SUM(total),0)
FROM orders
WHERE status='PAID'
AND substr(created_at,1,10) = substr(datetime('now'),1,10);";
        var val = (double)cmd.ExecuteScalar()!;
        return (decimal)val;
    }
}
