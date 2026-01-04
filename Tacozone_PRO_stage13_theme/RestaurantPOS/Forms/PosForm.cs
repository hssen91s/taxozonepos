using RestaurantPOS.Models;
using RestaurantPOS.Services;

namespace RestaurantPOS.Forms;

public class PosForm : Form
{
    private readonly User _user;

    private readonly ComboBox _orderType = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly TextBox _tableNo = new() { PlaceholderText = "Table #" };
    private readonly TextBox _discount = new() { PlaceholderText = "Discount (DA)" };
    private readonly TextBox _note = new() { PlaceholderText = "Note (optional)" };
    private readonly TextBox _search = new() { PlaceholderText = "Search..." };

    private readonly DataGridView _gridProducts = new() { ReadOnly = true, MultiSelect = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect };
    private readonly DataGridView _gridCart = new() { ReadOnly = true, MultiSelect = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect };

    private readonly Button _add = new() { Text = "Add ➜" };
    private readonly Button _remove = new() { Text = "Remove" };

    private readonly Button _saveOpen = new() { Text = "Save OPEN" };
    private readonly Button _loadOpen = new() { Text = "Load OPEN" };

    private readonly Button _payCash = new() { Text = "Pay CASH" };
    private readonly Button _payCard = new() { Text = "Pay CARD" };

    private readonly Button _today = new() { Text = "Today Sales" };
    private readonly Button _settings = new() { Text = "Settings" };
    private readonly Button _about = new() { Text = "About" };
    private readonly Button _import = new() { Text = "Import Menu" };
    private readonly Button _kds = new() { Text = "KDS (Kitchen)" };

    private readonly Button _reports = new() { Text = "Reports" };
    private readonly Button _dashboard = new() { Text = "Dashboard" };
    private readonly Button _stock = new() { Text = "Stock / Inventory" };

    private readonly Button _backup = new() { Text = "Backup DB" };
    private readonly Button _restore = new() { Text = "Restore DB" };

    private readonly Button _manageProducts = new() { Text = "Manage Products" };
    private readonly Button _manageUsers = new() { Text = "Manage Users" };

    private readonly Button _startWebKds = new() { Text = "Start WebKDS" };
    private readonly Button _stopWebKds = new() { Text = "Stop WebKDS" };
    private WebKdsServer? _web;

    private readonly Label _total = new() { AutoSize = true, Font = new Font("Segoe UI", 16, FontStyle.Bold) };
    private readonly Label _subtotalLbl = new() { AutoSize = true };
    private readonly Label _discountLbl = new() { AutoSize = true };
    private readonly Label _branchLbl = new() { AutoSize = true };

    private long? _currentOpenOrderId = null;

    private List<Product> _products = [];
    private List<Product> _filtered = [];
    private List<CartItem> _cart = [];

    private readonly BindingSource _prodBS = new();
    private readonly BindingSource _cartBS = new();

    \1
        UiTheme.Apply(this);
_user = user;
        Text = "RestaurantPOS - POS";
        ThemeService.Apply(this);
        WindowState = FormWindowState.Maximized;

        BuildLayout();
        Load += (_, _) => Init();
        FormClosed += (_, _) => { try { _web?.Stop(); } catch { } };
    }

    private void BuildLayout()
    {
        var top = new Panel { Dock = DockStyle.Top, Height = 95 };
        var left = new Panel { Dock = DockStyle.Left, Width = 560 };
        var center = new Panel { Dock = DockStyle.Fill };
        var right = new Panel { Dock = DockStyle.Right, Width = 360 };

        Controls.AddRange([center, right, left, top]);

        _orderType.Items.AddRange(["DINEIN", "TAKEAWAY", "DELIVERY"]);
        _orderType.SelectedIndex = 1;

        var lblType = new Label { Text = "Order Type:", AutoSize = true };
        lblType.SetBounds(10, 16, 90, 25);
        _orderType.SetBounds(100, 12, 140, 30);

        _tableNo.SetBounds(260, 12, 110, 30);
        _discount.SetBounds(380, 12, 120, 30);
        _search.SetBounds(510, 12, 240, 30);

        _note.SetBounds(10, 48, 490, 30);
        _branchLbl.SetBounds(510, 48, 240, 30);

        top.Controls.AddRange([lblType, _orderType, _tableNo, _discount, _search, _note, _branchLbl]);

        _gridProducts.Dock = DockStyle.Fill;
        _gridCart.Dock = DockStyle.Fill;

        left.Controls.Add(_gridProducts);
        center.Controls.Add(_gridCart);

        int y = 10;
        foreach (var b in new[] {
            _add, _remove,
            _saveOpen, _loadOpen,
            _payCash, _payCard,
            _kds, _startWebKds, _stopWebKds,
            _today, _reports, _dashboard, _stock,
            _settings, _about,
            _import,
            _manageProducts, _manageUsers,
            _backup, _restore
        })
        {
            b.SetBounds(20, y, 300, 36);
            y += 42;
            right.Controls.Add(b);
        }

        _subtotalLbl.SetBounds(20, y + 2, 320, 20);
        _discountLbl.SetBounds(20, y + 24, 320, 20);
        _total.SetBounds(20, y + 48, 320, 40);
        right.Controls.AddRange([_subtotalLbl, _discountLbl, _total]);

        _add.Click += (_, _) => AddSelectedProduct();
        _remove.Click += (_, _) => RemoveSelectedCart();

        _saveOpen.Click += (_, _) => SaveOpenOrder();
        _loadOpen.Click += (_, _) => LoadOpenOrder();

        _payCash.Click += (_, _) => Pay("CASH");
        _payCard.Click += (_, _) => Pay("CARD");

        _today.Click += (_, _) => ShowTodaySales();
        _settings.Click += (_, _) => OpenSettings();
        _about.Click += (_, _) => OpenAbout();
        _import.Click += (_, _) => OpenImport();
        _kds.Click += (_, _) => OpenKds();

        _reports.Click += (_, _) => OpenReports();
        _dashboard.Click += (_, _) => OpenDashboard();
        _stock.Click += (_, _) => OpenStock();

        _manageProducts.Click += (_, _) => OpenProducts();
        _manageUsers.Click += (_, _) => OpenUsers();

        _backup.Click += (_, _) => DoBackup();
        _restore.Click += (_, _) => DoRestore();

        _startWebKds.Click += (_, _) => StartWeb();
        _stopWebKds.Click += (_, _) => StopWeb();

        _search.TextChanged += (_, _) => ApplyFilter();
        _discount.TextChanged += (_, _) => RefreshTotals();

        _orderType.SelectedIndexChanged += (_, _) =>
        {
            var t = _orderType.SelectedItem?.ToString() ?? "TAKEAWAY";
            _tableNo.Enabled = t == "DINEIN";
            if (!_tableNo.Enabled) _tableNo.Text = "";
        };
        _tableNo.Enabled = (_orderType.SelectedItem?.ToString() == "DINEIN");
    }

    private void Init()
    {
        _products = ProductService.GetActiveProducts();
        _filtered = _products.ToList();

        _prodBS.DataSource = _filtered;
        _gridProducts.DataSource = _prodBS;

        _cartBS.DataSource = _cart;
        _gridCart.DataSource = _cartBS;

        _gridProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _gridCart.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

        // Branch label
        try
        {
            var branches = BranchService.GetBranches();
            var cur = BranchService.GetCurrentBranchId();
            var name = branches.FirstOrDefault(b => b.Id == cur)?.Name ?? "Main";
            _branchLbl.Text = $"Branch: {name}";
        }
        catch { _branchLbl.Text = "Branch: ?"; }

        // Permissions
        if (_user.Role != "MANAGER")
        {
            _manageProducts.Visible = false;
            _manageUsers.Visible = false;
            _backup.Visible = false;
            _restore.Visible = false;
            _dashboard.Visible = false;
            _stock.Visible = false;
        }

        RefreshTotals();
    }

    private Product? SelectedProduct() => _gridProducts.CurrentRow?.DataBoundItem as Product;
    private CartItem? SelectedCart() => _gridCart.CurrentRow?.DataBoundItem as CartItem;

    private void AddSelectedProduct()
    {
        var p = SelectedProduct();
        if (p is null) return;

        var existing = _cart.FirstOrDefault(x => x.ProductId == p.Id);
        if (existing is null)
            _cart.Add(new CartItem { ProductId = p.Id, Name = $"{p.CategoryName} - {p.Name}", UnitPrice = p.Price, Qty = 1 });
        else
            existing.Qty++;

        _cartBS.ResetBindings(false);
        RefreshTotals();
    }

    private void RemoveSelectedCart()
    {
        var it = SelectedCart();
        if (it is null) return;

        it.Qty--;
        if (it.Qty <= 0) _cart.Remove(it);

        _cartBS.ResetBindings(false);
        RefreshTotals();
    }

    private decimal DiscountValue()
    {
        var txt = _discount.Text.Trim().Replace(",", ".");
        if (decimal.TryParse(txt, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out var d))
            return Math.Max(0, d);
        return 0;
    }

    private void RefreshTotals()
    {
        var subtotal = _cart.Sum(x => x.LineTotal);
        var discount = DiscountValue();
        var total = Math.Max(0, subtotal - discount);

        _subtotalLbl.Text = $"SUBTOTAL: {subtotal:0.00} DA";
        _discountLbl.Text = $"DISCOUNT: -{discount:0.00} DA";
        _total.Text = $"TOTAL: {total:0.00} DA";
    }

    private (string orderType, string? tableNo) GetTypeAndTable()
    {
        var orderType = _orderType.SelectedItem?.ToString() ?? "TAKEAWAY";
        var tableNo = orderType == "DINEIN" ? _tableNo.Text.Trim() : null;
        if (orderType == "DINEIN" && string.IsNullOrWhiteSpace(tableNo))
            throw new Exception("أدخل رقم الطاولة لطلبات الصالة (DINEIN).");
        return (orderType, string.IsNullOrWhiteSpace(tableNo) ? null : tableNo);
    }

    private void SaveOpenOrder()
    {
        try
        {
            var (orderType, tableNo) = GetTypeAndTable();
            var snapshot = _cart.Select(x => new CartItem { ProductId = x.ProductId, Name = x.Name, UnitPrice = x.UnitPrice, Qty = x.Qty, Note = x.Note }).ToList();
            var discount = DiscountValue();
            var note = string.IsNullOrWhiteSpace(_note.Text) ? null : _note.Text.Trim();

            if (_currentOpenOrderId is null)
            {
                var id = OrderService.CreateOpenOrder(_user, orderType, tableNo, snapshot, discount, note);
                _currentOpenOrderId = id;
                MessageBox.Show($"تم حفظ الطلب OPEN ✅ رقم: {id}");
            }
            else
            {
                OrderService.UpdateOpenOrder(_user, _currentOpenOrderId.Value, orderType, tableNo, snapshot, discount, note);
                MessageBox.Show($"تم تحديث الطلب OPEN ✅ رقم: {_currentOpenOrderId.Value}");
            }
        }
        catch (Exception ex) { MessageBox.Show(ex.Message); }
    }

    private void LoadOpenOrder()
    {
        using var f = new OpenOrdersForm(_user);
        if (f.ShowDialog(this) != DialogResult.OK) return;
        if (f.SelectedOrderId is null) return;

        try
        {
            var data = OrderService.LoadOrder(f.SelectedOrderId.Value);
            _currentOpenOrderId = f.SelectedOrderId.Value;

            _orderType.SelectedItem = data.OrderType;
            _tableNo.Text = data.TableNo ?? "";
            _discount.Text = data.Discount.ToString("0.##");
            _note.Text = data.Note ?? "";

            _cart = data.Items;
            _cartBS.DataSource = _cart;
            _cartBS.ResetBindings(false);

            RefreshTotals();
        }
        catch (Exception ex) { MessageBox.Show(ex.Message); }
    }

    private void Pay(string method)
    {
        try
        {
            var (orderType, tableNo) = GetTypeAndTable();
            var snapshot = _cart.Select(x => new CartItem { ProductId = x.ProductId, Name = x.Name, UnitPrice = x.UnitPrice, Qty = x.Qty, Note = x.Note }).ToList();

            var subtotal = snapshot.Sum(x => x.LineTotal);
            var discount = DiscountValue();
            var total = Math.Max(0, subtotal - discount);
            var note = string.IsNullOrWhiteSpace(_note.Text) ? null : _note.Text.Trim();

            long id;

            if (_currentOpenOrderId is not null)
            {
                OrderService.UpdateOpenOrder(_user, _currentOpenOrderId.Value, orderType, tableNo, snapshot, discount, note);
                id = OrderService.PayOpenOrder(_user, _currentOpenOrderId.Value, method);
            }
            else
            {
                id = OrderService.CreatePaidOrder(_user, orderType, tableNo, snapshot, discount, note, method);
            }

            var name = SettingsService.Get("restaurant_name", "Restaurant");
            var phone = SettingsService.Get("phone", "");
            EscPosPrinter.PrintReceipt(id, name, phone, orderType, tableNo, snapshot, subtotal, discount, total, method);

            MessageBox.Show($"تم ✅ رقم الطلب: {id}");

            _currentOpenOrderId = null;
            _cart.Clear();
            _cartBS.ResetBindings(false);
            _discount.Text = "";
            _note.Text = "";
            if (_orderType.SelectedItem?.ToString() != "DINEIN") _tableNo.Text = "";
            RefreshTotals();

            // reload products for updated stock if manager watching
            _products = ProductService.GetActiveProducts();
            ApplyFilter();
        }
        catch (Exception ex) { MessageBox.Show(ex.Message); }
    }

    private void ShowTodaySales()
    {
        var s = OrderService.GetTodaySales();
        MessageBox.Show($"مبيعات اليوم: {s:0.00} DA");
    }

    private void OpenSettings()
    {
        using var f = new SettingsForm(_user);
        f.ShowDialog(this);

        // refresh branch label after settings
        try
        {
            var branches = BranchService.GetBranches();
            var cur = BranchService.GetCurrentBranchId();
            var name = branches.FirstOrDefault(b => b.Id == cur)?.Name ?? "Main";
            _branchLbl.Text = $"Branch: {name}";
        }
        catch { }
    }

    private void OpenImport()
    {
        using var f = new ImportMenuForm();
        f.ShowDialog(this);
        _products = ProductService.GetActiveProducts();
        ApplyFilter();
    }

    private void OpenKds()
    {
        using var f = new KdsForm();
        f.ShowDialog(this);
    }

    private void OpenReports()
    {
        using var f = new ReportsForm(_user);
        f.ShowDialog(this);
    }

    private void OpenDashboard()
    {
        if (_user.Role != "MANAGER") { MessageBox.Show("Not allowed"); return; }
        using var f = new DashboardForm();
        f.ShowDialog(this);
    }

    private void OpenStock()
    {
        if (_user.Role != "MANAGER") { MessageBox.Show("Not allowed"); return; }
        using var f = new StockForm(_user);
        f.ShowDialog(this);
    }

    private void OpenProducts()
    {
        if (_user.Role != "MANAGER") { MessageBox.Show("Not allowed"); return; }
        if (!LicenseService.IsActivated())
        {
            MessageBox.Show("Not Activated.\n" + LicenseService.Hint());
            return;
        }
        using var f = new ProductsForm();
        f.ShowDialog(this);
        _products = ProductService.GetActiveProducts();
        ApplyFilter();
    }

    private void OpenUsers()
    {
        if (_user.Role != "MANAGER") { MessageBox.Show("Not allowed"); return; }
        if (!LicenseService.IsActivated())
        {
            MessageBox.Show("Not Activated.\n" + LicenseService.Hint());
            return;
        }
        using var f = new UsersForm();
        f.ShowDialog(this);
    }

    private void DoBackup()
    {
        using var dlg = new FolderBrowserDialog();
        dlg.Description = "Choose folder for backup";
        if (dlg.ShowDialog(this) != DialogResult.OK) return;

        try
        {
            var path = BackupService.BackupToFolder(dlg.SelectedPath);
            MessageBox.Show("Backup created ✅\n" + path);
        }
        catch (Exception ex) { MessageBox.Show(ex.Message); }
    }

    private void DoRestore()
    {
        using var dlg = new OpenFileDialog();
        dlg.Filter = "Database (*.db)|*.db";
        if (dlg.ShowDialog(this) != DialogResult.OK) return;

        try
        {
            BackupService.RestoreFromFile(dlg.FileName);
            MessageBox.Show("Restored ✅\nPlease restart the app.");
        }
        catch (Exception ex) { MessageBox.Show(ex.Message); }
    }

    private void StartWeb()
    {
        try
        {
            var portStr = SettingsService.Get("webkds_port", "8088");
            var port = int.TryParse(portStr, out var p) ? p : 8088;
            _web ??= new WebKdsServer(port);
            _web.Start();
            MessageBox.Show($"WebKDS started ✅\nOpen on tablet: http://PC-IP:{port}/");
        }
        catch (Exception ex) { MessageBox.Show(ex.Message); }
    }

    private void StopWeb()
    {
        try { _web?.Stop(); MessageBox.Show("WebKDS stopped."); }
        catch (Exception ex) { MessageBox.Show(ex.Message); }
    }

    private void ApplyFilter()
    {
        var q = _search.Text.Trim().ToLowerInvariant();
        _filtered = string.IsNullOrWhiteSpace(q)
            ? _products.ToList()
            : _products.Where(p => (p.CategoryName + " " + p.Name).ToLowerInvariant().Contains(q)).ToList();

        _prodBS.DataSource = _filtered;
        _prodBS.ResetBindings(false);
    }
}
