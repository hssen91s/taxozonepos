using System.Globalization;
using RestaurantPOS.Data;

namespace RestaurantPOS.Forms;

public class ImportMenuForm : Form
{
    private readonly TextBox _txt = new() { Multiline = true, ScrollBars = ScrollBars.Both, WordWrap = false };
    private readonly Button _btn = new() { Text = "Import" };
    private readonly Label _lbl = new()
    {
        AutoSize = true,
        Text = "Format لكل سطر: CATEGORY|NAME|PRICE   مثال: TACOS|Tacos Poulet (M)|500"
    };

    public ImportMenuForm()
    {
        Text = "Import Menu";
        ThemeService.Apply(this);
        StartPosition = FormStartPosition.CenterParent;
        Width = 900;
        Height = 600;

        _lbl.SetBounds(10, 10, 860, 25);
        _txt.SetBounds(10, 40, 860, 470);
        _btn.SetBounds(10, 520, 120, 35);

        Controls.AddRange([_lbl, _txt, _btn]);

        _btn.Click += (_, _) => Import();
    }

    private void Import()
    {
        var lines = _txt.Text
            .Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries)
            .Select(x => x.Trim())
            .Where(x => !x.StartsWith("#"))
            .ToList();

        if (lines.Count == 0) { MessageBox.Show("ألصق البيانات أولاً."); return; }

        int added = 0, skipped = 0;

        using var con = Db.GetConnection();
        con.Open();
        using var tx = con.BeginTransaction();

        foreach (var line in lines)
        {
            var parts = line.Split('|');
            if (parts.Length < 3) { skipped++; continue; }

            var category = parts[0].Trim().ToUpperInvariant();
            var name = parts[1].Trim();
            var priceText = parts[2].Trim().Replace("DA", "", StringComparison.OrdinalIgnoreCase)
                .Replace(",", ".").Trim();

            if (string.IsNullOrWhiteSpace(category) || string.IsNullOrWhiteSpace(name)) { skipped++; continue; }
            if (!decimal.TryParse(priceText, NumberStyles.Any, CultureInfo.InvariantCulture, out var price)) { skipped++; continue; }

            // Ensure category exists
            long categoryId;
            using (var ccmd = con.CreateCommand())
            {
                ccmd.Transaction = tx;
                ccmd.CommandText = "INSERT OR IGNORE INTO categories(name) VALUES ($n);";
                ccmd.Parameters.AddWithValue("$n", category);
                ccmd.ExecuteNonQuery();
            }

            using (var ccmd = con.CreateCommand())
            {
                ccmd.Transaction = tx;
                ccmd.CommandText = "SELECT id FROM categories WHERE name=$n;";
                ccmd.Parameters.AddWithValue("$n", category);
                categoryId = (long)(ccmd.ExecuteScalar() ?? 0L);
                if (categoryId == 0) { skipped++; continue; }
            }

            using (var pcmd = con.CreateCommand())
            {
                pcmd.Transaction = tx;
                pcmd.CommandText = @"
INSERT INTO products(category_id, name, price, is_active)
SELECT $cid, $name, $price, 1
WHERE NOT EXISTS (
  SELECT 1 FROM products WHERE category_id=$cid AND name=$name
);";
                pcmd.Parameters.AddWithValue("$cid", categoryId);
                pcmd.Parameters.AddWithValue("$name", name);
                pcmd.Parameters.AddWithValue("$price", (double)price);

                var before = con.TotalChanges;
                pcmd.ExecuteNonQuery();
                var after = con.TotalChanges;

                if (after > before) added++; else skipped++;
            }
        }

        tx.Commit();
        MessageBox.Show($"Done ✅  Added: {added}  Skipped: {skipped}");
    }
}
