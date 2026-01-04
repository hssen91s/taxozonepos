using RestaurantPOS.Models;
using RestaurantPOS.Services;

namespace RestaurantPOS.Forms;

public class UsersForm : Form
{
    private readonly DataGridView _grid = new() { ReadOnly = true, MultiSelect = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect, Dock = DockStyle.Fill };
    private readonly Button _add = new() { Text = "Add" };
    private readonly Button _edit = new() { Text = "Edit" };
    private readonly Button _delete = new() { Text = "Delete" };

    private readonly BindingSource _bs = new();
    private List<User> _users = [];

    \1
        UiTheme.Apply(this);
Text = "Users";
        ThemeService.Apply(this);
        StartPosition = FormStartPosition.CenterParent;
        Width = 800;
        Height = 500;

        var top = new Panel { Dock = DockStyle.Top, Height = 60 };
        _add.SetBounds(10, 10, 120, 40);
        _edit.SetBounds(140, 10, 120, 40);
        _delete.SetBounds(270, 10, 120, 40);
        top.Controls.AddRange([_add, _edit, _delete]);

        Controls.Add(_grid);
        Controls.Add(top);

        Load += (_, _) => Reload();
        _add.Click += (_, _) => AddUser();
        _edit.Click += (_, _) => EditUser();
        _delete.Click += (_, _) => DeleteUser();
    }

    private User? Selected() => _grid.CurrentRow?.DataBoundItem as User;

    private void Reload()
    {
        _users = UserService.GetUsers();
        _bs.DataSource = _users;
        _grid.DataSource = _bs;
        _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
    }

    private void AddUser()
    {
        using var dlg = new UserEditDialog("Add User", null);
        if (dlg.ShowDialog(this) != DialogResult.OK) return;

        try
        {
            UserService.CreateUser(dlg.Username, dlg.Pin, dlg.Role);
            Reload();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message);
        }
    }

    private void EditUser()
    {
        var u = Selected();
        if (u is null) return;

        using var dlg = new UserEditDialog("Edit User", u);
        if (dlg.ShowDialog(this) != DialogResult.OK) return;

        try
        {
            var pin = dlg.ChangePin ? dlg.Pin : null;
            UserService.UpdateUser(u.Id, dlg.Username, pin, dlg.Role);
            Reload();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message);
        }
    }

    private void DeleteUser()
    {
        var u = Selected();
        if (u is null) return;
        if (MessageBox.Show($"Delete {u.Username}?", "Confirm", MessageBoxButtons.YesNo) != DialogResult.Yes) return;

        try
        {
            UserService.DeleteUser(u.Id);
            Reload();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message);
        }
    }
}
