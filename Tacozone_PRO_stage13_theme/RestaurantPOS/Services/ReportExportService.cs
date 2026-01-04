using System.Text;
using RestaurantPOS.Models;

namespace RestaurantPOS.Services;

public static class ReportExportService
{
    public static void ExportCsv(string filePath, DateTime from, DateTime to, decimal total, int ordersCount,
        List<SalesByItemRow> items, List<SalesByPaymentRow> payments)
    {
        var sb = new StringBuilder();
        sb.AppendLine($"From,{from:yyyy-MM-dd HH:mm}");
        sb.AppendLine($"To,{to:yyyy-MM-dd HH:mm}");
        sb.AppendLine($"Orders,{ordersCount}");
        sb.AppendLine($"TotalSales,{total:0.00}");
        sb.AppendLine();

        sb.AppendLine("Sales By Item");
        sb.AppendLine("Category,Item,Qty,Revenue");
        foreach (var r in items)
            sb.AppendLine($"{Esc(r.Category)},{Esc(r.Item)},{r.Qty},{r.Revenue:0.00}");
        sb.AppendLine();

        sb.AppendLine("Sales By Payment");
        sb.AppendLine("Method,Orders,Amount");
        foreach (var r in payments)
            sb.AppendLine($"{Esc(r.Method)},{r.OrdersCount},{r.Amount:0.00}");

        File.WriteAllText(filePath, sb.ToString(), Encoding.UTF8);
    }

    private static string Esc(string s)
    {
        if (s.Contains(',') or s.Contains('"') or s.Contains('\n'))
            return "\"" + s.Replace("\"", "\"\"") + "\"";
        return s;
    }

    public static void PrintZReport(DateTime dayLocal, decimal total, int ordersCount, List<SalesByPaymentRow> payments)
    {
        var printerName = SettingsService.Get("printer_name", "");
        if (string.IsNullOrWhiteSpace(printerName))
            throw new Exception("اسم الطابعة غير مضبوط.");

        const int W = 32;
        var sb = new StringBuilder();
        sb.AppendLine(center("Z-REPORT", W));
        sb.AppendLine(center(dayLocal.ToString("yyyy-MM-dd"), W));
        sb.AppendLine(new string('-', W));
        sb.AppendLine(right($"Orders: {ordersCount}", W));
        sb.AppendLine(right($"Total : {total:0.##} DA", W));
        sb.AppendLine(new string('-', W));
        foreach (var p in payments)
            sb.AppendLine(right($"{p.Method}: {p.Amount:0.##} DA", W));
        sb.AppendLine(new string('-', W));
        sb.AppendLine();
        sb.AppendLine();

        RawPrinterHelper.SendBytesToPrinter(printerName, Encoding.UTF8.GetBytes(sb.ToString()));
        RawPrinterHelper.SendBytesToPrinter(printerName, new byte[] { 0x1D, 0x56, 0x41, 0x10 });
    }

    private static string center(string s, int width)
    {
        if (s.Length >= width) return s[..width];
        var left = (width - s.Length) / 2;
        return new string(' ', left) + s;
    }
    private static string right(string s, int width)
    {
        if (s.Length >= width) return s[..width];
        return new string(' ', width - s.Length) + s;
    }
}
