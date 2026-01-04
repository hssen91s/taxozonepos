using RestaurantPOS.Services;

namespace RestaurantPOS.Forms;

public class LoginForm : Form
{
    private readonly TextBox _txtUser = new() { PlaceholderText = "Username" };
    private readonly TextBox _txtPin = new() { PlaceholderText = "PIN", UseSystemPasswordChar = true };
    private readonly Button _btn = new() { Text = "Login" };
    private readonly Label _hint = new() { AutoSize = true, Text = "Default: admin / 1234" };

    public LoginForm()
    {
        Text = "RestaurantPOS - Login";
        StartPosition = FormStartPosition.CenterScreen;
        Width = 360;
        Height = 230;

        ThemeService.Apply(this);

        _txtUser.SetBounds(30, 25, 280, 30);
        _txtPin.SetBounds(30, 65, 280, 30);
        _btn.SetBounds(30, 110, 280, 35);
        _hint.SetBounds(30, 150, 280, 30);

        Controls.AddRange([_txtUser, _txtPin, _btn, _hint]);

        _btn.Click += (_, _) => DoLogin();
        _txtPin.KeyDown += (_, e) => { if (e.KeyCode == Keys.Enter) DoLogin(); };
    }

    private void DoLogin()
    {
        var u = AuthService.Login(_txtUser.Text.Trim(), _txtPin.Text.Trim());
        if (u is null)
        {
            MessageBox.Show("بيانات الدخول غير صحيحة");
            return;
        }

        Hide();

        Form next = u.Role == "KITCHEN"
            ? new KdsForm()
            : new PosForm(u);

        next.FormClosed += (_, _) => Close();
        next.Show();
    }
}
