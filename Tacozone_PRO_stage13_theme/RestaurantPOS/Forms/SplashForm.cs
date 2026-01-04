using RestaurantPOS.Services;

namespace RestaurantPOS.Forms;

public class SplashForm : Form
{
    private readonly PictureBox _logo = new() { SizeMode = PictureBoxSizeMode.Zoom };
    private readonly Label _txt = new() { AutoSize = true, TextAlign = ContentAlignment.MiddleCenter };
    private readonly System.Windows.Forms.Timer _t = new() { Interval = 50 };
    private int _ticks = 0;

    public SplashForm()
    {
        Text = "Starting...";
        FormBorderStyle = FormBorderStyle.None;
        StartPosition = FormStartPosition.CenterScreen;
        Width = 760;
        Height = 360;

        ThemeService.Apply(this);

        _logo.Dock = DockStyle.Fill;
        _txt.Dock = DockStyle.Bottom;
        _txt.Height = 48;
        _txt.Font = new Font("Segoe UI", 12, FontStyle.Bold);
        _txt.Text = "Loading Tacozone POS ...";

        Controls.Add(_logo);
        Controls.Add(_txt);

        Load += (_, _) =>
        {
            try
            {
                var p = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets", "logo.png");
                if (File.Exists(p)) _logo.Image = Image.FromFile(p);
            }
            catch { }

            Opacity = 0.0;
            _t.Start();
        };

        _t.Tick += (_, _) =>
        {
            _ticks++;
            // fade in
            if (_ticks <= 20) Opacity = _ticks / 20.0;
            // hold
            if (_ticks == 60)
            {
                _t.Stop();
                OpenLogin();
            }
        };
    }

    private void OpenLogin()
    {
        Hide();
        var f = new LoginForm();
        f.FormClosed += (_, _) => Close();
        f.Show();
    }
}
