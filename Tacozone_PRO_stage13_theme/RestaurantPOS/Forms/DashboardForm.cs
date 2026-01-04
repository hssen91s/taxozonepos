using RestaurantPOS.Services;

namespace RestaurantPOS.Forms;

public class DashboardForm : Form
{
    private readonly Label _todaySales = new() { AutoSize = true, Font = new Font("Segoe UI", 16, FontStyle.Bold) };
    private readonly Label _todayOrders = new() { AutoSize = true, Font = new Font("Segoe UI", 12, FontStyle.Bold) };
    private readonly Label _cashCard = new() { AutoSize = true, Font = new Font("Segoe UI", 12, FontStyle.Bold) };

    private readonly Button _printLow = new() { Text = "Print Low Stock" };
    private readonly Button _exportTop = new() { Text = "Export Top Items CSV" };

    private readonly DataGridView _topItems = new() { ReadOnly = true, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, Dock = DockStyle.Fill };
    private readonly DataGridView _lowStock = new() { ReadOnly = true, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, Dock = DockStyle.Fill };

    private readonly BindingSource _topBS = new();
    private readonly BindingSource _lowBS = new();

    private readonly System.Windows.Forms.Timer _timer = new() { Interval = 5000 };

    public DashboardForm()
    {
        Text = "Dashboard";
        WindowState = FormWindowState.Maximized;

        ThemeService.Apply(this);

        var top = new Panel { Dock = DockStyle.Top, Height = 100 };
        var split = new SplitContainer { Dock = DockStyle.Fill, Orientation = Orientation.Vertical, SplitterDistance = 650 };

        Controls.Add(split);
        Controls.Add(top);

        _todaySales.SetBounds(12, 10, 600, 30);
        _todayOrders.SetBounds(12, 45, 400, 25);
        _cashCard.SetBounds(320, 45, 600, 25);

        _exportTop.SetBounds(12, 72, 190, 26);
        _printLow.SetBounds(210, 72, 190, 26);

        top.Controls.AddRange([_todaySales, _todayOrders, _cashCard, _exportTop, _printLow]);

        split.Panel1.Controls.Add(_topItems);
        split.Panel2.Controls.Add(_lowStock);

        Load += (_, _) => { Reload(); _timer.Start(); };
        FormClosed += (_, _) => _timer.Stop();
        _timer.Tick += (_, _) => Reload();

        _exportTop.Click += (_, _) => ExportTop();
        _printLow.Click += (_, _) => PrintLow();
    }

    private void Reload()
    {
        var day = DateTime.Now.Date;
        var total = ReportsService.TotalSales(day, day.AddDays(1));
        var count = ReportsService.OrdersCount(day, day.AddDays(1));
        var pay = ReportsService.SalesByPayment(day, day.AddDays(1));
        var cash = pay.FirstOrDefault(x => x.Method == "CASH")?.Amount ?? 0;
        var card = pay.FirstOrDefault(x => x.Method == "CARD")?.Amount ?? 0;

        _todaySales.Text = $"Today Sales: {total:0.00} DA";
        _todayOrders.Text = $"Orders: {count}";
        _cashCard.Text = $"CASH: {cash:0.00} DA   |   CARD: {card:0.00} DA";

        var top = ReportsService.SalesByItem(day, day.AddDays(1)).Take(20).ToList();
        _topBS.DataSource = top;
        _topItems.DataSource = _topBS;

        var low = InventoryService.GetLowStock();
        _lowBS.DataSource = low;
        _lowStock.DataSource = _lowBS;
    }

    private void ExportTop()
    {
        try
        {
            using var dlg = new SaveFileDialog();
            dlg.Filter = "CSV (*.csv)|*.csv";
            dlg.FileName = $"top_items_{DateTime.Now:yyyyMMdd}.csv";
            if (dlg.ShowDialog(this) != DialogResult.OK) return;

            var day = DateTime.Now.Date;
            var top = ReportsService.SalesByItem(day, day.AddDays(1)).Take(50).ToList();
            var lines = new List<string> { "Category,Item,Qty,Revenue" };
            foreach (var r in top)
                lines.Add($"{Esc(r.Category)},{Esc(r.Item)},{r.Qty},{r.Revenue:0.00}");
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
