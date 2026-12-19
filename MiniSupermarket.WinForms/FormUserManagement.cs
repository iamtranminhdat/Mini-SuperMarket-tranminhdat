using System.Net.Http.Json;

namespace MiniSupermarket.WinForms;

public sealed class FormUserManagement : Form
{
    private readonly DataGridView _grid = new();
    private readonly TextBox _username = new();
    private readonly TextBox _fullName = new();
    private readonly TextBox _password = new() { UseSystemPasswordChar = true };
    private readonly TextBox _email = new();
    private readonly ComboBox _role = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private List<UserDto> _users = [];

    public FormUserManagement()
    {
        Text = "Quản trị tài khoản";
        Padding = new Padding(14);
        BackColor = Color.FromArgb(244, 245, 247);
        BuildUi();
        Load += async (_, _) => await LoadUsersAsync();
    }

    private void BuildUi()
    {
        var root = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 68));
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32));
        _grid.Dock = DockStyle.Fill;
        _grid.ReadOnly = true;
        _grid.AllowUserToAddRows = false;
        _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _grid.MultiSelect = false;
        _grid.BackgroundColor = Color.White;
        _grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "UserId", HeaderText = "Mã" });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Username", HeaderText = "Tài khoản" });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "FullName", HeaderText = "Họ tên" });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Role", HeaderText = "Vai trò" });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "FunctionScope", HeaderText = "Phạm vi" });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Email", HeaderText = "Email" });
        _grid.Columns.Add(new DataGridViewCheckBoxColumn { DataPropertyName = "IsActive", HeaderText = "Đang hoạt động" });
        WinFormsTheme.StyleGrid(_grid);

        var editor = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 10, Padding = new Padding(18, 0, 0, 0) };
        editor.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));
        editor.Controls.Add(new Label { Text = "Tài khoản nhân viên", Dock = DockStyle.Fill, Font = new Font("Segoe UI Semibold", 14F) }, 0, 0);
        AddField(editor, 1, "Tên đăng nhập", _username);
        AddField(editor, 2, "Họ và tên", _fullName);
        AddField(editor, 3, "Mật khẩu", _password);
        _role.Items.AddRange(["Admin", "Cashier", "Warehouse"]);
        _role.SelectedItem = "Cashier";
        AddField(editor, 4, "Vai trò", _role);
        AddField(editor, 5, "Email", _email);
        var add = MakeButton("Tạo tài khoản", Color.FromArgb(22, 163, 74));
        var reset = MakeButton("Đặt lại mật khẩu", Color.FromArgb(37, 99, 235));
        var toggle = MakeButton("Khóa / Mở khóa", Color.FromArgb(217, 119, 6));
        var reload = MakeButton("Tải lại danh sách", Color.FromArgb(100, 116, 139));
        editor.Controls.Add(add, 0, 6);
        editor.Controls.Add(reset, 0, 7);
        editor.Controls.Add(toggle, 0, 8);
        editor.Controls.Add(reload, 0, 9);
        add.Click += async (_, _) => await CreateUserAsync();
        reset.Click += async (_, _) => await ResetPasswordAsync();
        toggle.Click += async (_, _) => await ToggleStatusAsync();
        reload.Click += async (_, _) => await LoadUsersAsync();
        root.Controls.Add(_grid, 0, 0);
        root.Controls.Add(editor, 1, 0);
        Controls.Add(root);
    }

    private static void AddField(TableLayoutPanel table, int row, string caption, Control control)
    {
        var panel = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 2, ColumnCount = 1 };
        panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 22));
        panel.Controls.Add(new Label { Text = caption, Dock = DockStyle.Fill, ForeColor = Color.FromArgb(75, 85, 99) }, 0, 0);
        control.Dock = DockStyle.Fill;
        panel.Controls.Add(control, 0, 1);
        table.Controls.Add(panel, 0, row);
    }

    private static Button MakeButton(string text, Color color) => new()
    {
        Text = text, Dock = DockStyle.Top, Height = 38, Margin = new Padding(0, 5, 0, 5), FlatStyle = FlatStyle.Flat,
        FlatAppearance = { BorderSize = 0 }, BackColor = color, ForeColor = Color.White, Cursor = Cursors.Hand
    };

    private async Task LoadUsersAsync()
    {
        try
        {
            _users = await ApiClientService.Client.GetFromJsonAsync<List<UserDto>>("users") ?? [];
            _grid.DataSource = null;
            _grid.DataSource = _users;
        }
        catch (Exception ex) { ShowError("Không tải được tài khoản", ex); }
    }

    private async Task CreateUserAsync()
    {
        if (string.IsNullOrWhiteSpace(_username.Text) || string.IsNullOrWhiteSpace(_fullName.Text) || string.IsNullOrWhiteSpace(_password.Text))
        {
            MessageBox.Show("Vui lòng nhập đủ tên đăng nhập, họ tên và mật khẩu.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        try
        {
            var response = await ApiClientService.Client.PostAsJsonAsync("users", new
            {
                Username = _username.Text.Trim(), FullName = _fullName.Text.Trim(), Password = _password.Text,
                Role = _role.SelectedItem?.ToString() ?? "Cashier", Email = _email.Text.Trim()
            });
            if (!response.IsSuccessStatusCode) { await ShowApiErrorAsync(response); return; }
            _username.Clear(); _fullName.Clear(); _password.Clear(); _email.Clear();
            await LoadUsersAsync();
        }
        catch (Exception ex) { ShowError("Không tạo được tài khoản", ex); }
    }

    private async Task ResetPasswordAsync()
    {
        var user = SelectedUser();
        if (user is null) { MessageBox.Show("Chọn tài khoản cần đặt lại mật khẩu."); return; }
        if (string.IsNullOrWhiteSpace(_password.Text)) { MessageBox.Show("Nhập mật khẩu mới vào ô Mật khẩu."); return; }
        try
        {
            var response = await ApiClientService.Client.PutAsJsonAsync($"users/{Uri.EscapeDataString(user.Username)}/password", new { Password = _password.Text });
            if (!response.IsSuccessStatusCode) { await ShowApiErrorAsync(response); return; }
            _password.Clear();
            MessageBox.Show("Đã đổi mật khẩu.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex) { ShowError("Không đổi được mật khẩu", ex); }
    }

    private async Task ToggleStatusAsync()
    {
        var user = SelectedUser();
        if (user is null) { MessageBox.Show("Chọn tài khoản cần khóa hoặc mở khóa."); return; }
        try
        {
            var response = await ApiClientService.Client.PutAsync($"users/{Uri.EscapeDataString(user.Username)}/status", null);
            if (!response.IsSuccessStatusCode) { await ShowApiErrorAsync(response); return; }
            await LoadUsersAsync();
        }
        catch (Exception ex) { ShowError("Không cập nhật được trạng thái", ex); }
    }

    private UserDto? SelectedUser() => _grid.CurrentRow?.DataBoundItem as UserDto;

    private static async Task ShowApiErrorAsync(HttpResponseMessage response) =>
        MessageBox.Show(await response.Content.ReadAsStringAsync(), "API báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);

    private static void ShowError(string title, Exception ex) =>
        MessageBox.Show($"{title}: {ex.Message}", "Lỗi kết nối", MessageBoxButtons.OK, MessageBoxIcon.Error);

    private sealed record UserDto(int UserId, string Username, string FullName, string Role, string FunctionScope, string? Email, bool IsActive);
}
