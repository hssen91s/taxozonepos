using RestaurantPOS.Models;

namespace RestaurantPOS.Forms;

public class UserEditDialog : Form
{
    public string Username => _username.Text.Trim();
    public string Pin => _pin.Text.Trim();
    public string Role => _role.SelectedItem?.ToString() ?? "CASHIER";
    public bool ChangePin => _changePin.Checked;

    private readonly TextBox _username = new();
    private readonly TextBox _pin = new() { UseSystemPasswordChar = true };
    private readonly CheckBox _changePin = new() { Text = "Change PIN (for edit)" };
    private readonly ComboBox _role = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly Button _ok = new() { Text = "OK" };
    private readonly Button _cancel = new() { Text = "Cancel" };

    public UserEditDialog(string title, User? existing)
    {
        Text = title;
        StartPosition = FormStartPosition.CenterParent;
        Width = 420;
        Height = 260;

        var l1 = new Label { Text = "Username:", AutoSize = true };
        var l2 = new Label { Text = "PIN:", AutoSize = true };
        var l3 = new Label { Text = "Role:", AutoSize = true };

        l1.SetBounds(20, 20, 100, 25);
        _username.SetBounds(140, 18, 240, 30);

        l2.SetBounds(20, 60, 100, 25);
        _pin.SetBounds(140, 58, 240, 30);

        _changePin.SetBounds(140, 90, 240, 25);

        l3.SetBounds(20, 120, 100, 25);
        _role.SetBounds(140, 118, 240, 30);

        _role.Items.AddRange(["MANAGER", "CASHIER", "KITCHEN"]);
        _role.SelectedIndex = 1;

        _ok.SetBounds(140, 165, 110, 35);
        _cancel.SetBounds(270, 165, 110, 35);

        Controls.AddRange([l1, _username, l2, _pin, _changePin, l3, _role, _ok, _cancel]);

        _ok.Click += (_, _) => { DialogResult = DialogResult.OK; Close(); };
        _cancel.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };

        if (existing is not null)
        {
            _username.Text = existing.Username;
            var idx = _role.Items.IndexOf(existing.Role);
            if (idx >= 0) _role.SelectedIndex = idx;
            _pin.Enabled = false;
            _changePin.Checked = false;
            _changePin.CheckedChanged += (_, _) => _pin.Enabled = _changePin.Checked;
        }
        else
        {
            _changePin.Visible = false;
            _pin.Enabled = true;
        }
    }
}
