using RestaurantPOS.Services;

namespace RestaurantPOS.Forms;

public class AboutForm : Form
{
    public AboutForm()
    {
        Text = "About";
        StartPosition = FormStartPosition.CenterParent;
        Width = 520;
        Height = 320;

        ThemeService.Apply(this);

        var pic = new PictureBox { SizeMode = PictureBoxSizeMode.Zoom, Dock = DockStyle.Top, Height = 140 };
        try
        {
            var p = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets", "logo.png");
            if (File.Exists(p)) pic.Image = Image.FromFile(p);
        }
        catch { }

        var lbl = new Label
        {
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleCenter,
            Font = new Font("Segoe UI", 11, FontStyle.Regular),
            Text = "RestaurantPOS • Professional Edition\n\nPOS + KDS + Reports + Inventory + Multi-Branch + WebKDS\n\n© 2026"
        };

        var ok = new Button { Text = "OK", Dock = DockStyle.Bottom, Height = 40 };
        ok.Click += (_, _) => Close();

        Controls.Add(lbl);
        Controls.Add(ok);
        Controls.Add(pic);
    }
}
