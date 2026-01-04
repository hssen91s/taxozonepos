using Microsoft.Data.Sqlite;

namespace RestaurantPOS.Data;

public static class Db
{
    public static readonly string DbPath =
        Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "restaurant.db");

    public static SqliteConnection GetConnection()
        => new SqliteConnection($"Data Source={DbPath}");

    public static void Init()
    {
        using var con = GetConnection();
        con.Open();

        var sql = @"
PRAGMA foreign_keys = ON;

CREATE TABLE IF NOT EXISTS users (
  id INTEGER PRIMARY KEY AUTOINCREMENT,
  username TEXT NOT NULL UNIQUE,
  pin TEXT NOT NULL,
  role TEXT NOT NULL
);

CREATE TABLE IF NOT EXISTS settings (
  key TEXT PRIMARY KEY,
  value TEXT NOT NULL
);

CREATE TABLE IF NOT EXISTS branches (
  id INTEGER PRIMARY KEY AUTOINCREMENT,
  name TEXT NOT NULL UNIQUE
);

CREATE TABLE IF NOT EXISTS categories (
  id INTEGER PRIMARY KEY AUTOINCREMENT,
  name TEXT NOT NULL UNIQUE,
  sort_order INTEGER NOT NULL DEFAULT 999
);

CREATE TABLE IF NOT EXISTS products (
  id INTEGER PRIMARY KEY AUTOINCREMENT,
  category_id INTEGER NOT NULL,
  name TEXT NOT NULL,
  price REAL NOT NULL,
  cost_price REAL NOT NULL DEFAULT 0,
  stock_qty REAL NOT NULL DEFAULT 0,
  stock_min REAL NOT NULL DEFAULT 0,
  is_active INTEGER NOT NULL DEFAULT 1,
  sort_order INTEGER NOT NULL DEFAULT 999,
  FOREIGN KEY(category_id) REFERENCES categories(id)
);

CREATE TABLE IF NOT EXISTS orders (
  id INTEGER PRIMARY KEY AUTOINCREMENT,
  created_at TEXT NOT NULL,
  order_type TEXT NOT NULL,
  status TEXT NOT NULL,
  total REAL NOT NULL DEFAULT 0,
  created_by INTEGER NOT NULL,
  table_no TEXT,
  discount REAL NOT NULL DEFAULT 0,
  note TEXT,
  kitchen_status TEXT NOT NULL DEFAULT 'NEW',
  kitchen_updated_at TEXT,
  branch_id INTEGER NOT NULL DEFAULT 1,
  FOREIGN KEY(created_by) REFERENCES users(id),
  FOREIGN KEY(branch_id) REFERENCES branches(id)
);

CREATE TABLE IF NOT EXISTS order_items (
  id INTEGER PRIMARY KEY AUTOINCREMENT,
  order_id INTEGER NOT NULL,
  product_id INTEGER NOT NULL,
  qty INTEGER NOT NULL,
  unit_price REAL NOT NULL,
  line_total REAL NOT NULL,
  note TEXT,
  FOREIGN KEY(order_id) REFERENCES orders(id) ON DELETE CASCADE,
  FOREIGN KEY(product_id) REFERENCES products(id)
);

CREATE TABLE IF NOT EXISTS payments (
  id INTEGER PRIMARY KEY AUTOINCREMENT,
  order_id INTEGER NOT NULL,
  method TEXT NOT NULL,
  amount REAL NOT NULL,
  paid_at TEXT NOT NULL,
  FOREIGN KEY(order_id) REFERENCES orders(id) ON DELETE CASCADE
);

CREATE TABLE IF NOT EXISTS inventory_movements (
  id INTEGER PRIMARY KEY AUTOINCREMENT,
  at TEXT NOT NULL,
  product_id INTEGER NOT NULL,
  delta REAL NOT NULL,
  reason TEXT NOT NULL,
  user_id INTEGER NOT NULL,
  FOREIGN KEY(product_id) REFERENCES products(id),
  FOREIGN KEY(user_id) REFERENCES users(id)
);

CREATE TABLE IF NOT EXISTS audit_logs (
  id INTEGER PRIMARY KEY AUTOINCREMENT,
  at TEXT NOT NULL,
  user_id INTEGER NOT NULL,
  action TEXT NOT NULL,
  details TEXT,
  FOREIGN KEY(user_id) REFERENCES users(id)
);
";
        using var cmd = con.CreateCommand();
        cmd.CommandText = sql;
        cmd.ExecuteNonQuery();

        Migrate(con);
        Seed(con);
    }

    private static void Migrate(SqliteConnection con)
    {
        EnsureColumn(con, "orders", "table_no", "TEXT");
        EnsureColumn(con, "orders", "discount", "REAL NOT NULL DEFAULT 0");
        EnsureColumn(con, "orders", "note", "TEXT");
        EnsureColumn(con, "orders", "kitchen_status", "TEXT NOT NULL DEFAULT 'NEW'");
        EnsureColumn(con, "orders", "kitchen_updated_at", "TEXT");
        EnsureColumn(con, "orders", "branch_id", "INTEGER NOT NULL DEFAULT 1");

        EnsureColumn(con, "products", "cost_price", "REAL NOT NULL DEFAULT 0");
        EnsureColumn(con, "products", "stock_qty", "REAL NOT NULL DEFAULT 0");
        EnsureColumn(con, "products", "stock_min", "REAL NOT NULL DEFAULT 0");

        using var cmd = con.CreateCommand();
        cmd.CommandText = @"
CREATE TABLE IF NOT EXISTS branches (id INTEGER PRIMARY KEY AUTOINCREMENT, name TEXT NOT NULL UNIQUE);
CREATE TABLE IF NOT EXISTS inventory_movements (
  id INTEGER PRIMARY KEY AUTOINCREMENT,
  at TEXT NOT NULL,
  product_id INTEGER NOT NULL,
  delta REAL NOT NULL,
  reason TEXT NOT NULL,
  user_id INTEGER NOT NULL,
  FOREIGN KEY(product_id) REFERENCES products(id),
  FOREIGN KEY(user_id) REFERENCES users(id)
);
";
        cmd.ExecuteNonQuery();
    }

    private static void EnsureColumn(SqliteConnection con, string table, string column, string decl)
    {
        using var info = con.CreateCommand();
        info.CommandText = $"PRAGMA table_info({table});";
        using var rd = info.ExecuteReader();
        while (rd.Read())
        {
            var name = rd.GetString(1);
            if (string.Equals(name, column, StringComparison.OrdinalIgnoreCase))
                return;
        }

        using var alter = con.CreateCommand();
        alter.CommandText = $"ALTER TABLE {table} ADD COLUMN {column} {decl};";
        alter.ExecuteNonQuery();
    }

    private static void Seed(SqliteConnection con)
    {
        using var cmd = con.CreateCommand();

        cmd.CommandText = @"
INSERT OR IGNORE INTO users(username,pin,role) VALUES ('admin','1234','MANAGER');

INSERT OR IGNORE INTO branches(id,name) VALUES (1,'MAIN');

INSERT OR IGNORE INTO categories(name,sort_order) VALUES ('TACOS',10);
INSERT OR IGNORE INTO categories(name,sort_order) VALUES ('BURRITO',20);
INSERT OR IGNORE INTO categories(name,sort_order) VALUES ('FAJITAS',30);
INSERT OR IGNORE INTO categories(name,sort_order) VALUES ('SANDWICH',40);
INSERT OR IGNORE INTO categories(name,sort_order) VALUES ('BURGER',50);
INSERT OR IGNORE INTO categories(name,sort_order) VALUES ('SUPPLEMENT',60);
INSERT OR IGNORE INTO categories(name,sort_order) VALUES ('PIZZA',70);
INSERT OR IGNORE INTO categories(name,sort_order) VALUES ('BOISSONS',80);

INSERT OR IGNORE INTO settings(key,value) VALUES ('restaurant_name','TACO ZONE');
INSERT OR IGNORE INTO settings(key,value) VALUES ('phone','0770 72 12 57');
INSERT OR IGNORE INTO settings(key,value) VALUES ('printer_name','');
INSERT OR IGNORE INTO settings(key,value) VALUES ('kitchen_printer_name','');
INSERT OR IGNORE INTO settings(key,value) VALUES ('default_tables','20');
INSERT OR IGNORE INTO settings(key,value) VALUES ('current_branch_id','1');
INSERT OR IGNORE INTO settings(key,value) VALUES ('license_key','');
INSERT OR IGNORE INTO settings(key,value) VALUES ('theme','TacozoneDark');
INSERT OR IGNORE INTO settings(key,value) VALUES ('strict_stock','1'); -- اختياري
";
        cmd.ExecuteNonQuery();

        MenuSeeder.SeedProducts(con);
    }
}
