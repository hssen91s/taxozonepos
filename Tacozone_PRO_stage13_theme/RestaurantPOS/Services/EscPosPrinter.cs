using System.Text;
using RestaurantPOS.Models;

namespace RestaurantPOS.Services;

public static class EscPosPrinter
{
    public static void PrintReceipt(
        long orderId,
        string restaurantName,
        string phone,
        string orderType,
        string? tableNo,
        List<CartItem> items,
        decimal subtotal,
        decimal discount,
        decimal total,
        string paymentMethod)
    {
        var printerName = SettingsService.Get("printer_name", "");
        if (string.IsNullOrWhiteSpace(printerName))
            throw new Exception("اسم الطابعة غير مضبوط. افتح Settings > Printer.");

        const int W = 32;
        var sb = new StringBuilder();

        sb.Append(esc('E', 1));
        sb.AppendLine(center(restaurantName.ToUpperInvariant(), W));
        sb.Append(esc('E', 0));

        sb.AppendLine(new string('-', W));
        sb.AppendLine($"Order: #{orderId}");
        sb.AppendLine($"Type : {orderType}");
        if (!string.IsNullOrWhiteSpace(tableNo)) sb.AppendLine($"Table: {tableNo}");
        sb.AppendLine($"Pay  : {paymentMethod}");
        sb.AppendLine($"Date : {DateTime.Now:yyyy-MM-dd HH:mm}");
        sb.AppendLine(new string('-', W));

        foreach (var it in items)
        {
            sb.AppendLine(trim(it.Name, W));
            var line = $"{it.Qty} x {it.UnitPrice:0.##} = {it.LineTotal:0.##}";
            sb.AppendLine(right(line, W));
            if (!string.IsNullOrWhiteSpace(it.Note))
                sb.AppendLine("  * " + trim(it.Note!, W - 4));
        }

        sb.AppendLine(new string('-', W));
        sb.AppendLine(right($"SUB: {subtotal:0.##} DA", W));
        if (discount > 0) sb.AppendLine(right($"DISC: -{discount:0.##} DA", W));

        sb.Append(esc('E', 1));
        sb.AppendLine(right($"TOTAL: {total:0.##} DA", W));
        sb.Append(esc('E', 0));
        sb.AppendLine(new string('-', W));

        if (!string.IsNullOrWhiteSpace(phone))
            sb.AppendLine(center("Tel: " + phone, W));

        sb.AppendLine();
        sb.AppendLine();

        RawPrinterHelper.SendBytesToPrinter(printerName, Encoding.UTF8.GetBytes(sb.ToString()));
        RawPrinterHelper.SendBytesToPrinter(printerName, new byte[] { 0x1D, 0x56, 0x41, 0x10 });
    }

    private static string trim(string s, int len) => s.Length <= len ? s : s[..len];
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

    private static string esc(char code, byte n) => Encoding.ASCII.GetString(new byte[] { 0x1B, (byte)code, n });
}
