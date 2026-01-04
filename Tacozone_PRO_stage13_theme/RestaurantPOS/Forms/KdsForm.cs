using RestaurantPOS.Models;
using RestaurantPOS.Services;

namespace RestaurantPOS.Forms;

public class KdsForm : Form
{
    private readonly DataGridView _gridOrders = new() { ReadOnly = true, MultiSelect = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect };
    private readonly DataGridView _gridItems = new() { ReadOnly = true, MultiSelect = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect };

    private readonly Button _refresh = new() { Text = "Refresh" };
    private readonly Button _start = new() { Text = "IN PROGRESS" };
    private readonly Button _ready = new() { Text = "READY" };
    private readonly Button _served = new() { Text = "SERVED (Close)" };
    private readonly Button _printKot = new() { Text = "Print KOT" };

    private readonly BindingSource _ordersBS = new();
    private readonly BindingSource _itemsBS = new();

    private List<KitchenOrder> _orders = [];
    private List<CartItem> _items = [];

    private readonly System.Windows.Forms.Timer _timer = new() { Interval = 5000 };

    \1
        UiTheme.Apply(this);
Text = "Kitchen Display (KDS)";
        WindowState = FormWindowState.Maximized;

        var left = new Panel { Dock = DockStyle.Left, Width = 700 };
        var right = new Panel { Dock = DockStyle.Fill };
        var bottom = new Panel { Dock = DockStyle.Bottom, Height = 60 };

        _gridOrders.Dock = DockStyle.Fill;
        _gridItems.Dock = DockStyle.Fill;

        left.Controls.Add(_gridOrders);
        right.Controls.Add(_gridItems);

        int x = 10;
        foreach (var b in new[] { _refresh, _start, _ready, _served, _printKot })
        {
            b.SetBounds(x, 10, 150, 40);
            x += 160;
            bottom.Controls.Add(b);
        }

        Controls.AddRange([right, left, bottom]);

        Load += (_, _) => Init();
        _timer.Tick += (_, _) => ReloadOrders();
        FormClosed += (_, _) => _timer.Stop();

        _refresh.Click += (_, _) => ReloadOrders();
        _gridOrders.SelectionChanged += (_, _) => LoadSelectedItems();

        _start.Click += (_, _) => SetStatus("IN_PROGRESS");
        _ready.Click += (_, _) => SetStatus("READY");
        _served.Click += (_, _) => SetStatus("SERVED");
        _printKot.Click += (_, _) => PrintKOT();
    }

    private void Init()
    {
        _ordersBS.DataSource = _orders;
        _gridOrders.DataSource = _ordersBS;
        _gridOrders.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

        _itemsBS.DataSource = _items;
        _gridItems.DataSource = _itemsBS;
        _gridItems.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

        ReloadOrders();
        _timer.Start();
    }

    private KitchenOrder? SelectedOrder() => _gridOrders.CurrentRow?.DataBoundItem as KitchenOrder;

    private void ReloadOrders()
    {
        var sel = SelectedOrder()?.Id;
        _orders = KitchenService.GetActiveKitchenOrders();
        _ordersBS.DataSource = _orders;
        _ordersBS.ResetBindings(false);

        // keep selection
        if (sel is not null)
        {
            foreach (DataGridViewRow r in _gridOrders.Rows)
            {
                if ((r.DataBoundItem as KitchenOrder)?.Id == sel)
                {
                    r.Selected = true;
                    _gridOrders.CurrentCell = r.Cells[0];
                    break;
                }
            }
        }
        LoadSelectedItems();
    }

    private void LoadSelectedItems()
    {
        var o = SelectedOrder();
        if (o is null)
        {
            _items = [];
            _itemsBS.DataSource = _items;
            _itemsBS.ResetBindings(false);
            return;
        }

        _items = KitchenService.GetOrderItems(o.Id);
        _itemsBS.DataSource = _items;
        _itemsBS.ResetBindings(false);
    }

    private void SetStatus(string status)
    {
        var o = SelectedOrder();
        if (o is null) return;

        try
        {
            KitchenService.SetKitchenStatus(o.Id, status);
            ReloadOrders();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message);
        }
    }

    private void PrintKOT()
    {
        var o = SelectedOrder();
        if (o is null) return;

        try
        {
            var items = KitchenService.GetOrderItems(o.Id);
            KitchenPrinter.PrintKitchenTicket(o.Id, o.OrderType, o.TableNo, o.Note, items);
            MessageBox.Show("Printed ✅");
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message);
        }
    }
}
