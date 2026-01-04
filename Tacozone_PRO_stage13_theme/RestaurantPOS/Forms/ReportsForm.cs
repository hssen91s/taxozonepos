using RestaurantPOS.Models;
using RestaurantPOS.Services;

namespace RestaurantPOS.Forms;

public class ReportsForm : Form
{
    private readonly DateTimePicker _from = new() { Format = DateTimePickerFormat.Custom, CustomFormat = "yyyy-MM-dd HH:mm" };
    private readonly DateTimePicker _to = new() { Format = DateTimePickerFormat.Custom, CustomFormat = "yyyy-MM-dd HH:mm" };

    private readonly Button _run = new() { Text = "Run" };
    private readonly Button _export = new() { Text = "Export CSV" };
    private readonly Button _zSave = new() { Text = "Z-Report (Save)" };
    private readonly Button _zPrint = new() { Text = "Z-Report (Print)" };

    private readonly Label _sum = new() { AutoSize = true, Font = new Font("Segoe UI", 12, FontStyle.Bold) };

    private readonly TabControl _tabs = new() { Dock = DockStyle.Fill };
    private readonly DataGridView _gridItems = new() { ReadOnly = true, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, Dock = DockStyle.Fill };
    private readonly DataGridView _gridPay = new() { ReadOnly = true, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, Dock = DockStyle.Fill };
    private readonly DataGridView _gridProfit = new() { ReadOnly = true, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, Dock = DockStyle.Fill };

    private readonly BindingSource _itemsBS = new();
    private readonly BindingSource _payBS = new();
    private readonly BindingSource _profitBS = new();

    private readonly User _user;

    private decimal _lastTotal = 0;
    private int _lastCount = 0;
    private List<SalesByItemRow> _lastItems = [];
    private List<SalesByPaymentRow> _lastPay = [];
    private List<ProfitByItemRow> _lastProfit = [];

    public ReportsForm(User user)
    {
        _user = user;

        Text = "Reports";
        StartPosition = FormStartPosition.CenterParent;
        Width = 1100;
        Height = 760;

        ThemeService.Apply(this);

        var top = new Panel { Dock = DockStyle.Top, Height = 85 };

        Controls.Add(_tabs);
        Controls.Add(top);

        var lblFrom = new Label { Text = "From:", AutoSize = true };
        var lblTo = new Label { Text = "To:", AutoSize = true };

        lblFrom.SetBounds(10, 12, 50, 25);
        _from.SetBounds(60, 10, 180, 30);

        lblTo.SetBounds(260, 12, 30, 25);
        _to.SetBounds(295, 10, 180, 30);

        _run.SetBounds(500, 10, 90, 35);
        _export.SetBounds(595, 10, 110, 35);
        _zSave.SetBounds(710, 10, 130, 35);
        _zPrint.SetBounds(845, 10, 130, 35);

        _sum.SetBounds(10, 48, 1000, 25);

        top.Controls.AddRange([lblFrom, _from, lblTo, _to, _run, _export, _zSave, _zPrint, _sum]);

        _tabs.TabPages.Add(new TabPage("Sales By Item") { Controls = { _gridItems } });
        _tabs.TabPages.Add(new TabPage("Sales By Payment") { Controls = { _gridPay } });
        _tabs.TabPages.Add(new TabPage("Profit") { Controls = { _gridProfit } });

        _itemsBS.DataSource = new List<SalesByItemRow>();
        _gridItems.DataSource = _itemsBS;

        _payBS.DataSource = new List<SalesByPaymentRow>();
        _gridPay.DataSource = _payBS;

        _profitBS.DataSource = new List<ProfitByItemRow>();
        _gridProfit.DataSource = _profitBS;

        Load += (_, _) => InitDefaults();
        _run.Click += (_, _) => Run();
        _export.Click += (_, _) => ExportCsv();
        _zSave.Click += (_, _) => CloseDayZReport();
        _zPrint.Click += (_, _) => PrintZ();
    }

    private void InitDefaults()
    {
        var now = DateTime.Now;
        _from.Value = new DateTime(now.Year, now.Month, now.Day, 0, 0, 0);
        _to.Value = _from.Value.AddDays(1);
        Run();
    }

    private void Run()
    {
        var from = _from.Value;
        var to = _to.Value;

        if (to <= from)
        {
            MessageBox.Show("To must be after From.");
            return;
        }

        _lastTotal = ReportsService.TotalSales(from, to);
        _lastCount = ReportsService.OrdersCount(from, to);

        _sum.Text = $"Orders: {_lastCount}    Total Sales: {_lastTotal:0.00} DA";

        _lastItems = ReportsService.SalesByItem(from, to);
        _itemsBS.DataSource = _lastItems;
        _itemsBS.ResetBindings(false);

        _lastPay = ReportsService.SalesByPayment(from, to);
        _payBS.DataSource = _lastPay;
        _payBS.ResetBindings(false);

        _lastProfit = ProfitService.ProfitByItem(from, to);
        _profitBS.DataSource = _lastProfit;
        _profitBS.ResetBindings(false);
    }

    private void ExportCsv()
    {
        try
        {
            using var dlg = new SaveFileDialog();
            dlg.Filter = "CSV (*.csv)|*.csv";
            dlg.FileName = $"report_{_from.Value:yyyyMMdd_HHmm}_{_to.Value:yyyyMMdd_HHmm}.csv";
            if (dlg.ShowDialog(this) != DialogResult.OK) return;

            ReportExportService.ExportCsv(dlg.FileName, _from.Value, _to.Value, _lastTotal, _lastCount, _lastItems, _lastPay);
            MessageBox.Show("Exported ✅\n" + dlg.FileName);
        }
        catch (Exception ex) { MessageBox.Show(ex.Message); }
    }

    private void CloseDayZReport()
    {
        var day = _from.Value.Date;
        if (MessageBox.Show($"Save Z-Report for {day:yyyy-MM-dd}?", "Confirm", MessageBoxButtons.YesNo) != DialogResult.Yes)
            return;

        try
        {
            ReportsService.ZReportCloseDay(_user.Id, day);
            MessageBox.Show("Z-Report saved ✅");
        }
        catch (Exception ex) { MessageBox.Show(ex.Message); }
    }

    private void PrintZ()
    {
        try
        {
            var day = _from.Value.Date;
            var total = ReportsService.TotalSales(day, day.AddDays(1));
            var count = ReportsService.OrdersCount(day, day.AddDays(1));
            var pay = ReportsService.SalesByPayment(day, day.AddDays(1));
            ReportExportService.PrintZReport(day, total, count, pay);
            MessageBox.Show("Printed ✅");
        }
        catch (Exception ex) { MessageBox.Show(ex.Message); }
    }
}
