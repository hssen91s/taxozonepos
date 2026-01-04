using RestaurantPOS.Models;
using RestaurantPOS.Services;

namespace RestaurantPOS.Forms;

public class ProductsForm : Form
{
    private readonly DataGridView _grid = new() { ReadOnly = true, MultiSelect = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect, Dock = DockStyle.Fill };
    private readonly Button _add = new() { Text = "Add" };
    private readonly Button _edit = new() { Text = "Edit" };
    private readonly Button _delete = new() { Text = "Delete" };
    private readonly Button _refresh = new() { Text = "Refresh" };

    private readonly BindingSource _bs = new();
    private List<ProductAdminRow> _rows = [];

    \1
        UiTheme.Apply(this);
Text = "Products";
        ThemeService.Apply(this);
        StartPosition = FormStartPosition.CenterParent;
        Width = 1200;
        Height = 650;

        var top = new Panel { Dock = DockStyle.Top, Height = 60 };
        _add.SetBounds(10, 10, 120, 40);
        _edit.SetBounds(140, 10, 120, 40);
        _delete.SetBounds(270, 10, 120, 40);
        _refresh.SetBounds(400, 10, 120, 40);
        top.Controls.AddRange([_add, _edit, _delete, _refresh]);

        Controls.Add(_grid);
        Controls.Add(top);

        Load += (_, _) => Reload();
        _refresh.Click += (_, _) => Reload();
        _add.Click += (_, _) => AddRow();
        _edit.Click += (_, _) => EditRow();
        _delete.Click += (_, _) => DeleteRow();
    }

    private ProductAdminRow? Selected() => _grid.CurrentRow?.DataBoundItem as ProductAdminRow;

    private void Reload()
    {
        _rows = ProductAdminService.GetAllProducts();
        _bs.DataSource = _rows;
        _grid.DataSource = _bs;
        _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
    }

    private void AddRow()
    {
        var cats = CategoryService.GetCategories();
        using var dlg = new ProductEditDialog("Add Product", cats, null);
        if (dlg.ShowDialog(this) != DialogResult.OK) return;

        try
        {
            ProductAdminService.Create(dlg.CategoryId, dlg.ProductName, dlg.Price, dlg.Cost, dlg.StockQty, dlg.StockMin, dlg.IsActive, dlg.SortOrder);
            Reload();
        }
        catch (Exception ex) { MessageBox.Show(ex.Message); }
    }

    private void EditRow()
    {
        var row = Selected();
        if (row is null) return;

        var cats = CategoryService.GetCategories();
        using var dlg = new ProductEditDialog("Edit Product", cats, row);
        if (dlg.ShowDialog(this) != DialogResult.OK) return;

        try
        {
            ProductAdminService.Update(row.Id, dlg.CategoryId, dlg.ProductName, dlg.Price, dlg.Cost, dlg.StockQty, dlg.StockMin, dlg.IsActive, dlg.SortOrder);
            Reload();
        }
        catch (Exception ex) { MessageBox.Show(ex.Message); }
    }

    private void DeleteRow()
    {
        var row = Selected();
        if (row is null) return;
        if (MessageBox.Show($"Delete {row.Name}?", "Confirm", MessageBoxButtons.YesNo) != DialogResult.Yes) return;

        try { ProductAdminService.Delete(row.Id); Reload(); }
        catch (Exception ex) { MessageBox.Show(ex.Message); }
    }
}
