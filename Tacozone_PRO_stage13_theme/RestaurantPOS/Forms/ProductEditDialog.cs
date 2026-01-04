using RestaurantPOS.Models;

namespace RestaurantPOS.Forms;

public class ProductEditDialog : Form
{
    public long CategoryId => (long)(_category.SelectedValue ?? 0L);
    public string ProductName => _name.Text.Trim();

    public decimal Price => ParseDec(_price.Text);
    public decimal Cost => ParseDec(_cost.Text);
    public decimal StockQty => ParseDec(_stock.Text);
    public decimal StockMin => ParseDec(_min.Text);

    public bool IsActive => _active.Checked;
    public int SortOrder => (int)_sort.Value;

    private readonly ComboBox _category = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly TextBox _name = new();
    private readonly TextBox _price = new();
    private readonly TextBox _cost = new();
    private readonly TextBox _stock = new();
    private readonly TextBox _min = new();

    private readonly NumericUpDown _sort = new() { Minimum = 0, Maximum = 10000, Value = 999 };
    private readonly CheckBox _active = new() { Text = "Active", Checked = true };

    private readonly Button _ok = new() { Text = "OK" };
    private readonly Button _cancel = new() { Text = "Cancel" };

    public ProductEditDialog(string title, List<Category> categories, ProductAdminRow? existing)
    {
        Text = title;
        StartPosition = FormStartPosition.CenterParent;
        Width = 560;
        Height = 380;

        ThemeService.Apply(this);

        var l1 = new Label { Text = "Category:", AutoSize = true };
        var l2 = new Label { Text = "Name:", AutoSize = true };
        var l3 = new Label { Text = "Price:", AutoSize = true };
        var l4 = new Label { Text = "Cost:", AutoSize = true };
        var l5 = new Label { Text = "Stock Qty:", AutoSize = true };
        var l6 = new Label { Text = "Stock Min:", AutoSize = true };
        var l7 = new Label { Text = "Sort:", AutoSize = true };

        l1.SetBounds(20, 20, 110, 25);
        _category.SetBounds(140, 18, 380, 30);

        l2.SetBounds(20, 60, 110, 25);
        _name.SetBounds(140, 58, 380, 30);

        l3.SetBounds(20, 100, 110, 25);
        _price.SetBounds(140, 98, 180, 30);

        l4.SetBounds(330, 100, 60, 25);
        _cost.SetBounds(395, 98, 125, 30);

        l5.SetBounds(20, 140, 110, 25);
        _stock.SetBounds(140, 138, 180, 30);

        l6.SetBounds(330, 140, 80, 25);
        _min.SetBounds(395, 138, 125, 30);

        l7.SetBounds(20, 180, 110, 25);
        _sort.SetBounds(140, 178, 180, 30);

        _active.SetBounds(340, 182, 120, 25);

        _ok.SetBounds(140, 240, 120, 35);
        _cancel.SetBounds(270, 240, 120, 35);

        Controls.AddRange([l1, _category, l2, _name, l3, _price, l4, _cost, l5, _stock, l6, _min, l7, _sort, _active, _ok, _cancel]);

        _category.DataSource = categories;
        _category.DisplayMember = "Name";
        _category.ValueMember = "Id";

        _ok.Click += (_, _) => { DialogResult = DialogResult.OK; Close(); };
        _cancel.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };

        if (existing is not null)
        {
            _category.SelectedValue = existing.CategoryId;
            _name.Text = existing.Name;
            _price.Text = existing.Price.ToString("0.##");
            _cost.Text = existing.CostPrice.ToString("0.##");
            _stock.Text = existing.StockQty.ToString("0.##");
            _min.Text = existing.StockMin.ToString("0.##");
            _active.Checked = existing.IsActive;
            _sort.Value = existing.SortOrder;
        }
        else
        {
            _price.Text = "0";
            _cost.Text = "0";
            _stock.Text = "0";
            _min.Text = "0";
        }
    }

    private static decimal ParseDec(string t)
    {
        var s = (t ?? "").Trim().Replace(",", ".");
        if (decimal.TryParse(s, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out var v))
            return v;
        return 0;
    }
}
