namespace RestaurantPOS.Services;

public static class ThemeService
{
    // Tacozone palette (Dark)
    public static readonly Color BrandBg = Color.FromArgb(0x1A, 0x1A, 0x1A);
    public static readonly Color BrandYellow = Color.FromArgb(0xF4, 0xC4, 0x30);
    public static readonly Color BrandGreen = Color.FromArgb(0x1E, 0x7F, 0x43);
    public static readonly Color BrandRed = Color.FromArgb(0xC6, 0x28, 0x28);
    public static readonly Color BrandText = Color.WhiteSmoke;

    public static string GetTheme() => SettingsService.Get("theme", "TacozoneDark");

    public static void SetTheme(string theme) => SettingsService.Set("theme", theme);

    public static void Apply(Form form)
    {
        var theme = GetTheme();
        form.Font = new Font("Segoe UI", 10);

        if (string.Equals(theme, "Light", StringComparison.OrdinalIgnoreCase))
        {
            ApplyColors(form, SystemColors.Control, SystemColors.ControlText, light: true);
        }
        else if (string.Equals(theme, "Dark", StringComparison.OrdinalIgnoreCase))
        {
            ApplyColors(form, Color.FromArgb(30, 30, 30), Color.WhiteSmoke, light: false);
        }
        else
        {
            // TacozoneDark (default)
            ApplyColors(form, BrandBg, BrandText, light: false);
        }
    }

    private static void ApplyColors(Control root, Color bg, Color fg, bool light)
    {
        root.BackColor = bg;
        root.ForeColor = fg;

        foreach (Control c in root.Controls)
        {
            if (c is DataGridView g)
            {
                g.BackgroundColor = bg;
                g.GridColor = Color.DimGray;
                g.EnableHeadersVisualStyles = false;
                g.ColumnHeadersDefaultCellStyle.BackColor = bg;
                g.ColumnHeadersDefaultCellStyle.ForeColor = fg;
                g.DefaultCellStyle.BackColor = bg;
                g.DefaultCellStyle.ForeColor = fg;
                g.DefaultCellStyle.SelectionBackColor = Color.FromArgb(60, 60, 60);
                g.DefaultCellStyle.SelectionForeColor = fg;
            }
            else if (c is Button b)
            {
                StyleButton(b, light);
            }
            else if (c is TextBox or ComboBox or NumericUpDown)
            {
                // keep inputs readable
                c.BackColor = Color.White;
                c.ForeColor = Color.Black;
            }
            else
            {
                c.BackColor = bg;
                c.ForeColor = fg;
            }

            ApplyColors(c, bg, fg, light);
        }
    }

    private static void StyleButton(Button b, bool light)
    {
        b.FlatStyle = FlatStyle.Flat;
        b.FlatAppearance.BorderSize = 0;
        b.Font = new Font("Segoe UI", 10, FontStyle.Bold);

        var t = (b.Text ?? "").ToUpperInvariant();

        // Danger
        if (t.Contains("REMOVE") || t.Contains("DELETE") || t.Contains("CANCEL") || t.Contains("RESTORE"))
        {
            b.BackColor = BrandRed;
            b.ForeColor = Color.White;
            return;
        }

        // Success / status
        if (t.Contains("READY") || t.Contains("SERVED") || t.Contains("IN PROGRESS") || t.Contains("SAVE") || t.Contains("START"))
        {
            b.BackColor = BrandGreen;
            b.ForeColor = Color.White;
            return;
        }

        // Primary payments
        if (t.Contains("PAY") || t.Contains("CASH") || t.Contains("CARD") || t.Contains("PRINT"))
        {
            b.BackColor = BrandYellow;
            b.ForeColor = Color.Black;
            return;
        }

        // Default
        b.BackColor = light ? Color.White : Color.FromArgb(45, 45, 45);
        b.ForeColor = light ? Color.Black : Color.WhiteSmoke;
        b.FlatAppearance.BorderColor = light ? Color.Silver : Color.DimGray;
        b.FlatAppearance.BorderSize = 1;
    }
}
