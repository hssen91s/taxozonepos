using RestaurantPOS.Models;
using RestaurantPOS.Services;

namespace RestaurantPOS.Forms;

public class OpenOrdersForm : Form
{
    private readonly DataGridView _grid = new() { ReadOnly = true, MultiSelect = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect };
    private readonly Button _open = new() { Text = "Open" };
    private readonly Button _cancel = new() { Text = "Cancel Order" };
    private readonly BindingSource _bs = new();
    private List<OrderSummary> _orders = [];

    private readonly User _user;

    public long? SelectedOrderId { get; private set; }

    public OpenOrdersForm(User user)
    {
        _user = user;
        Text = "Open Orders";
        ThemeService.Apply(this);
        StartPosition = FormStartPosition.CenterParent;
        Width = 900;
        Height = 500;

        _grid.Dock = DockStyle.Top;
        _grid.Height = 380;

        var panel = new Panel { Dock = DockStyle.Fill };
        _open.SetBounds(10, 10, 120, 35);
        _cancel.SetBounds(150, 10, 140, 35);
        panel.Controls.AddRange([_open, _cancel]);

        Controls.AddRange([_grid, panel]);

        Load += (_, _) => Reload();
        _open.Click += (_, _) => ChooseOpen();
        _cancel.Click += (_, _) => CancelSelected();
    }

    private OrderSummary? Selected() => _grid.CurrentRow?.DataBoundItem as OrderSummary;

    private void Reload()
    {
        _orders = OrderService.GetOpenOrders();
        _bs.DataSource = _orders;
        _grid.DataSource = _bs;
        _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
    }

    private void ChooseOpen()
    {
        var o = Selected();
        if (o is null) return;
        SelectedOrderId = o.Id;
        DialogResult = DialogResult.OK;
        Close();
    }

    private void CancelSelected()
    {
        var o = Selected();
        if (o is null) return;
        if (MessageBox.Show($"Cancel order #{o.Id}?", "Confirm", MessageBoxButtons.YesNo) != DialogResult.Yes) return;

        try
        {
            OrderService.CancelOrder(_user, o.Id);
            Reload();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message);
        }
    }
}
