using System.Text;
using RestaurantPOS.Models;

namespace RestaurantPOS.Services;

public static class KitchenPrinter
{
    public static void PrintKitchenTicket(long orderId, string orderType, string? tableNo, string? note, List<CartItem> items)
    {
        var printerName = SettingsService.Get("kitchen_printer_name", "");
        if (string.IsNullOrWhiteSpace(printerName))
            printerName = SettingsService.Get("printer_name", "");

        if (string.IsNullOrWhiteSpace(printerName))
            throw new Exception("اسم طابعة المطبخ غير مضبوط. افتح Settings.");

        const int W = 32;
        var sb = new StringBuilder();

        // Title
        sb.Append(esc('E', 1));
        sb.AppendLine(center("KITCHEN TICKET", W));
        sb.Append(esc('E', 0));

        sb.AppendLine(new string('-', W));
        sb.AppendLine($"Order: #{orderId}");
        sb.AppendLine($"Type : {orderType}");
        if (!string.IsNullOrWhiteSpace(tableNo)) sb.AppendLine($"Table: {tableNo}");
        sb.AppendLine($"Time : {DateTime.Now:HH:mm}");
        sb.AppendLine(new string('-', W));

        foreach (var it in items)
        {
            // qty + name
            var line = $"{it.Qty} x {it.Name}";
            sb.AppendLine(trim(line, W));
            if (!string.IsNullOrWhiteSpace(it.Note))
                sb.AppendLine("  * " + trim(it.Note!, W - 4));
        }

        if (!string.IsNullOrWhiteSpace(note))
        {
            sb.AppendLine(new string('-', W));
            sb.AppendLine("NOTE:");
            sb.AppendLine(trim(note!, W));
        }

        sb.AppendLine();
        sb.AppendLine();

        RawPrinterHelper.SendBytesToPrinter(printerName, Encoding.UTF8.GetBytes(sb.ToString()));
        RawPrinterHelper.SendBytesToPrinter(printerName, new byte[] { 0x1D, 0x56, 0x41, 0x10 }); // cut
    }

    private static string trim(string s, int len) => s.Length <= len ? s : s[..len];
    private static string center(string s, int width)
    {
        if (s.Length >= width) return s[..width];
        var left = (width - s.Length) / 2;
        return new string(' ', left) + s;
    }
    private static string esc(char code, byte n) => Encoding.ASCII.GetString(new byte[] { 0x1B, (byte)code, n });
}
