namespace RestaurantPOS.Services;

public static class UiTheme
{
    public static void Apply(Form form)
    {
        form.Font = new Font("Segoe UI", 10, FontStyle.Regular);
        form.BackColor = Color.White;

        foreach (Control c in form.Controls)
            ApplyToControl(c);
    }

    private static void ApplyToControl(Control c)
    {
        if (c is Button b)
        {
            b.BackColor = Color.FromArgb(30, 144, 255);
            b.ForeColor = Color.White;
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 0;
        }

        foreach (Control child in c.Controls)
            ApplyToControl(child);
    }
}
