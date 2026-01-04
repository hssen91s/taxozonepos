using RestaurantPOS.Models;
using RestaurantPOS.Services;

namespace RestaurantPOS.Forms;

public class StockForm : Form
{
    private readonly DataGridView _gridProducts = new() { ReadOnly = true, MultiSelect = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect, Dock = DockStyle.Fill };
    private readonly DataGridView _gridMoves = new() { ReadOnly = true, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, Dock = DockStyle.Fill };

    private readonly Button _add = new() { Text = "+ Add Stock" };
    private readonly Button _remove = new() { Text = "- Remove Stock" };
    private readonly Button _refresh = new() { Text = "Refresh" };
    private readonly Button _export = new() { Text = "Export Movements CSV" };
    private readonly Button _printLow = new() { Text = "Print Low Stock" };

    private readonly BindingSource _prodBS = new();
    private readonly BindingSource _movBS = new();

    private List<ProductAdminRow> _products = [];
    private List<StockMovementRow> _moves = [];

    private readonly User _user;

    public StockForm(User user)
    {
        _user = user;
        Text = "Stock / Inventory";
        WindowState = FormWindowState.Maximized;

        ThemeService.Apply(this);

        var top = new Panel { Dock = DockStyle.Top, Height = 60 };
        _add.SetBounds(10, 10, 140, 40);
        _remove.SetBounds(160, 10, 140, 40);
        _refresh.SetBounds(310, 10, 120, 40);
        _export.SetBounds(440, 10, 190, 40);
        _printLow.SetBounds(640, 10, 160, 40);
        top.Controls.AddRange([_add, _remove, _refresh, _export, _printLow]);

        var split = new SplitContainer { Dock = DockStyle.Fill, Orientation = Orientation.Vertical, SplitterDistance = 750 };
        split.Panel1.Controls.Add(_gridProducts);
        split.Panel2.Controls.Add(_gridMoves);

        Controls.Add(split);
        Controls.Add(top);

        Load += (_, _) => Reload();
        _refresh.Click += (_, _) => Reload();
        _add.Click += (_, _) => Adjust(+1);
        _remove.Click += (_, _) => Adjust(-1);
        _export.Click += (_, _) => ExportCsv();
        _printLow.Click += (_, _) => PrintLow();
    }

    private ProductAdminRow? Selected() => _gridProducts.CurrentRow?.DataBoundItem as ProductAdminRow;

    private void Reload()
    {
        _products = ProductAdminService.GetAllProducts();
        _prodBS.DataSource = _products;
        _gridProducts.DataSource = _prodBS;
        _gridProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

        _moves = InventoryService.GetRecentMovements();
        _movBS.DataSource = _moves;
        _gridMoves.DataSource = _movBS;
    }

    private void Adjust(int sign)
    {
        var p = Selected();
        if (p is null) return;

        var input = Microsoft.VisualBasic.Interaction.InputBox("Quantity change (مثال: 5 أو 2.5)", "Stock", "1");
        if (string.IsNullOrWhiteSpace(input)) return;

        var txt = input.Trim().Replace(",", ".");
        if (!decimal.TryParse(txt, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out var qty))
        {
            MessageBox.Show("Invalid number.");
            return;
        }

        qty = Math.Abs(qty) * sign;

        var reason = Microsoft.VisualBasic.Interaction.InputBox("Reason (سبب التعديل)", "Stock", sign > 0 ? "RESTOCK" : "WASTE");
        if (string.IsNullOrWhiteSpace(reason)) reason = sign > 0 ? "RESTOCK" : "WASTE";

        try
        {
            InventoryService.AdjustStock(_user.Id, p.Id, qty, reason);
            Reload();
        }
        catch (Exception ex) { MessageBox.Show(ex.Message); }
    }

    private void ExportCsv()
    {
        try
        {
            using var dlg = new SaveFileDialog();
            dlg.Filter = "CSV (*.csv)|*.csv";
            dlg.FileName = $"stock_movements_{DateTime.Now:yyyyMMdd_HHmm}.csv";
            if (dlg.ShowDialog(this) != DialogResult.OK) return;

            var lines = new List<string> { "At,User,Item,QtyChange,Reason,OrderId" };
            foreach (var r in _moves)
                lines.Add($"{r.At},{Esc(r.User)},{Esc(r.Item)},{r.QtyChange},{Esc(r.Reason)},{r.OrderId}");
            File.WriteAllLines(dlg.FileName, lines, System.Text.Encoding.UTF8);

            MessageBox.Show("Exported ✅\n" + dlg.FileName);
        }
        catch (Exception ex) { MessageBox.Show(ex.Message); }
    }

    private void PrintLow()
    {
        try
        {
            var low = InventoryService.GetLowStock();
            PrintExtraService.PrintLowStock(low);
            MessageBox.Show("Printed ✅");
        }
        catch (Exception ex) { MessageBox.Show(ex.Message); }
    }

    private static string Esc(string s)
    {
        if (s.Contains(',') or s.Contains('"') or s.Contains('\n'))
            return "\"" + s.Replace("\"", "\"\"") + "\"";
        return s;
    }
}
