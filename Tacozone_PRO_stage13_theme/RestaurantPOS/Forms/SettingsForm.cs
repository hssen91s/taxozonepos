using RestaurantPOS.Services;
using RestaurantPOS.Models;

namespace RestaurantPOS.Forms;

public class SettingsForm : Form
{
    private readonly TextBox _restaurant = new();
    private readonly TextBox _phone = new();

    private readonly ComboBox _printers = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly ComboBox _kitchenPrinters = new() { DropDownStyle = ComboBoxStyle.DropDownList };

    private readonly ComboBox _branches = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly TextBox _webPort = new() { PlaceholderText = "WebKDS Port (e.g. 8088)" };
    private readonly TextBox _license = new() { PlaceholderText = "License Key" };

    private readonly ComboBox _theme = new() { DropDownStyle = ComboBoxStyle.DropDownList };

    private readonly CheckBox _strict = new() { Text = "Strict Stock (منع البيع إذا المخزون غير كاف)", AutoSize = true };

    private readonly Button _save = new() { Text = "Save" };
    private readonly Button _addBranch = new() { Text = "Add Branch" };

    private List<Branch> _branchList = [];

    private readonly User _user;

    public SettingsForm(User user)
    {
        _user = user;
        Text = "Settings";
        StartPosition = FormStartPosition.CenterParent;
        Width = 650;
        Height = 470;

        ThemeService.Apply(this);

        var lbl1 = new Label { Text = "Restaurant name:", AutoSize = true };
        var lbl2 = new Label { Text = "Phone:", AutoSize = true };
        var lbl3 = new Label { Text = "Receipt printer:", AutoSize = true };
        var lbl4 = new Label { Text = "Kitchen printer:", AutoSize = true };
        var lbl5 = new Label { Text = "Branch:", AutoSize = true };
        var lbl6 = new Label { Text = "WebKDS Port:", AutoSize = true };
        var lbl7 = new Label { Text = "License Key:", AutoSize = true };
        var lbl8 = new Label { Text = "Theme:", AutoSize = true };

        lbl1.SetBounds(20, 20, 160, 25);
        _restaurant.SetBounds(190, 18, 420, 30);

        lbl2.SetBounds(20, 60, 160, 25);
        _phone.SetBounds(190, 58, 420, 30);

        lbl3.SetBounds(20, 100, 160, 25);
        _printers.SetBounds(190, 98, 420, 30);

        lbl4.SetBounds(20, 140, 160, 25);
        _kitchenPrinters.SetBounds(190, 138, 420, 30);

        lbl5.SetBounds(20, 180, 160, 25);
        _branches.SetBounds(190, 178, 290, 30);
        _addBranch.SetBounds(490, 178, 120, 30);

        lbl6.SetBounds(20, 220, 160, 25);
        _webPort.SetBounds(190, 218, 160, 30);

        lbl8.SetBounds(20, 260, 160, 25);
        _theme.SetBounds(190, 258, 160, 30);

        lbl7.SetBounds(20, 330, 160, 25);
        _license.SetBounds(190, 328, 290, 30);

        _strict.SetBounds(190, 298, 420, 25);

        _save.SetBounds(190, 390, 120, 35);

        _theme.Items.AddRange(["TacozoneDark", "Dark", "Light"]);
        _theme.SelectedIndex = 0;

        Controls.AddRange([
            lbl1, _restaurant,
            lbl2, _phone,
            lbl3, _printers,
            lbl4, _kitchenPrinters,
            lbl5, _branches, _addBranch,
            lbl6, _webPort,
            lbl8, _theme,
            lbl7, _license,
            _strict,
            _save
        ]);

        Load += (_, _) => LoadData();
        _save.Click += (_, _) => SaveData();
        _addBranch.Click += (_, _) => AddBranch();

        if (_user.Role != "MANAGER")
        {
            _branches.Enabled = false;
            _addBranch.Enabled = false;
            _license.Enabled = false;
        }
    }

    private void LoadData()
    {
        _restaurant.Text = SettingsService.Get("restaurant_name", "TACO ZONE");
        _phone.Text = SettingsService.Get("phone", "");
        _webPort.Text = SettingsService.Get("webkds_port", "8088");
        _license.Text = SettingsService.Get("license_key", "");
        var theme = ThemeService.GetTheme();
        _strict.Checked = StockPolicyService.StrictStock();
        var idx = _theme.Items.IndexOf(theme);
        if (idx >= 0) _theme.SelectedIndex = idx;

        _printers.Items.Clear();
        _kitchenPrinters.Items.Clear();

        foreach (string p in System.Drawing.Printing.PrinterSettings.InstalledPrinters)
        {
            _printers.Items.Add(p);
            _kitchenPrinters.Items.Add(p);
        }

        var currentReceipt = SettingsService.Get("printer_name", "");
        var currentKitchen = SettingsService.Get("kitchen_printer_name", "");

        if (!string.IsNullOrWhiteSpace(currentReceipt))
        {
            var i = _printers.Items.IndexOf(currentReceipt);
            if (i >= 0) _printers.SelectedIndex = i;
        }
        if (_printers.SelectedIndex < 0 && _printers.Items.Count > 0) _printers.SelectedIndex = 0;

        if (!string.IsNullOrWhiteSpace(currentKitchen))
        {
            var i = _kitchenPrinters.Items.IndexOf(currentKitchen);
            if (i >= 0) _kitchenPrinters.SelectedIndex = i;
        }
        if (_kitchenPrinters.SelectedIndex < 0 && _kitchenPrinters.Items.Count > 0) _kitchenPrinters.SelectedIndex = 0;

        _branchList = BranchService.GetBranches();
        _branches.DataSource = _branchList;
        _branches.DisplayMember = "Name";
        _branches.ValueMember = "Id";
        _branches.SelectedValue = BranchService.GetCurrentBranchId();
    }

    private void AddBranch()
    {
        if (_user.Role != "MANAGER") return;
        var name = Microsoft.VisualBasic.Interaction.InputBox("Branch name", "Add Branch", "Branch 2");
        if (string.IsNullOrWhiteSpace(name)) return;

        try
        {
            var id = BranchService.Create(name);
            BranchService.SetCurrentBranchId(id);
            LoadData();
        }
        catch (Exception ex) { MessageBox.Show(ex.Message); }
    }

    private void SaveData()
    {
        SettingsService.Set("restaurant_name", _restaurant.Text.Trim());
        SettingsService.Set("phone", _phone.Text.Trim());
        SettingsService.Set("printer_name", _printers.SelectedItem?.ToString() ?? "");
        SettingsService.Set("kitchen_printer_name", _kitchenPrinters.SelectedItem?.ToString() ?? "");
        SettingsService.Set("webkds_port", _webPort.Text.Trim());

        ThemeService.SetTheme(_theme.SelectedItem?.ToString() ?? "Light");
        StockPolicyService.SetStrict(_strict.Checked);

        if (_user.Role == "MANAGER")
        {
            if (_branches.SelectedValue is long bid) BranchService.SetCurrentBranchId(bid);
            LicenseService.SetKey(_license.Text);
        }

        MessageBox.Show("Saved ✅\n(أعد فتح النوافذ لتطبيق الثيم بالكامل)");
        DialogResult = DialogResult.OK;
        Close();
    }
}
