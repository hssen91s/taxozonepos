using System.Text;
using RestaurantPOS.Models;

namespace RestaurantPOS.Services;

public static class PrintExtraService
{
    public static void PrintLowStock(List<LowStockRow> low)
    {
        var printerName = SettingsService.Get("printer_name", "");
        if (string.IsNullOrWhiteSpace(printerName))
            throw new Exception("اسم الطابعة غير مضبوط.");

        const int W = 32;
        var sb = new StringBuilder();
        sb.AppendLine(Center("LOW STOCK", W));
        sb.AppendLine(Center(DateTime.Now.ToString("yyyy-MM-dd HH:mm"), W));
        sb.AppendLine(new string('-', W));
        foreach (var r in low.Take(40))
        {
            sb.AppendLine(Trim($"{r.Item}", W));
            sb.AppendLine(Trim($"QTY:{r.StockQty:0.##}  MIN:{r.StockMin:0.##}", W));
            sb.AppendLine(new string('-', W));
        }
        sb.AppendLine();
        sb.AppendLine();

        RawPrinterHelper.SendBytesToPrinter(printerName, Encoding.UTF8.GetBytes(sb.ToString()));
        RawPrinterHelper.SendBytesToPrinter(printerName, new byte[] { 0x1D, 0x56, 0x41, 0x10 });
    }

    private static string Center(string s, int w)
    {
        if (s.Length >= w) return s[..w];
        var left = (w - s.Length) / 2;
        return new string(' ', left) + s;
    }

    private static string Trim(string s, int w) => s.Length <= w ? s : s[..w];
}
