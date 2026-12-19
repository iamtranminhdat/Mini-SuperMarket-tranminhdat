namespace MiniSupermarket.WinForms;

public sealed class FormMainShell : Form
{
    private static readonly Color SidebarColor = Color.FromArgb(24, 30, 48);
    private static readonly Color ActiveColor = Color.FromArgb(22, 128, 91);
    private static readonly Color WorkspaceColor = Color.FromArgb(244, 245, 247);
    private readonly Panel _content = new();
    private readonly Label _screenTitle = new();
    private readonly Label _userInfo = new();
    private readonly Dictionary<string, Button> _menuButtons = new();
    private Form? _activeForm;

    public FormMainShell()
    {
        Text = "Hệ thống Quản lý Bán lẻ & Tồn kho - Tiệm Tạp hóa Thanh Bình";
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(1100, 680);
        ClientSize = new Size(1280, 760);
        BackColor = WorkspaceColor;
        Font = new Font("Segoe UI", 10F);
        BuildShell();
        Load += (_, _) => InitializeForRole();
        FormClosed += (_, _) => ClearSession();
    }

    private void BuildShell()
    {
        var root = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Margin = Padding.Empty };
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 238));
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        var sidebar = new Panel { Dock = DockStyle.Fill, BackColor = SidebarColor, Padding = new Padding(12, 18, 12, 12) };
        var sidebarLayout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3, BackColor = SidebarColor };
        sidebarLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 92));
        sidebarLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        sidebarLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 76));
        var logo = new Label
        {
            Text = "🛒  TIỆM TẠP HÓA\n       THANH BÌNH",
            Dock = DockStyle.Fill,
            ForeColor = Color.White,
            Font = new Font("Segoe UI Semibold", 14F),
            TextAlign = ContentAlignment.MiddleLeft
        };
        var menu = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            AutoScroll = true,
            BackColor = SidebarColor,
            Padding = new Padding(0, 10, 0, 0)
        };
        AddMenu(menu, "POS", "🛒  Bán hàng (POS)", "BÁN HÀNG TẠI QUẦY");
        AddMenu(menu, "Category", "📁  Quản lý Danh mục", "QUẢN LÝ DANH MỤC NHÓM HÀNG");
        AddMenu(menu, "Product", "📦  Quản lý Sản phẩm", "QUẢN LÝ SẢN PHẨM & KHO HÀNG");
        AddMenu(menu, "Customer", "👥  Quản lý Khách hàng", "QUẢN LÝ KHÁCH HÀNG");
        AddMenu(menu, "Reports", "📊  Báo cáo Doanh thu", "BÁO CÁO DOANH THU");
        AddMenu(menu, "Users", "🛡  Quản trị Tài khoản", "QUẢN TRỊ TÀI KHOẢN");

        var logout = CreateMenuButton("🚪  Đăng xuất");
        logout.Click += (_, _) => Logout();
        var footer = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 8, 0, 0), BackColor = SidebarColor };
        footer.Controls.Add(logout);
        logout.Dock = DockStyle.Fill;
        sidebarLayout.Controls.Add(logo, 0, 0);
        sidebarLayout.Controls.Add(menu, 0, 1);
        sidebarLayout.Controls.Add(footer, 0, 2);
        sidebar.Controls.Add(sidebarLayout);

        var workArea = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2, Margin = Padding.Empty };
        workArea.RowStyles.Add(new RowStyle(SizeType.Absolute, 68));
        workArea.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        var header = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(24, 0, 24, 0) };
        var headerLayout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Margin = Padding.Empty };
        headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 64));
        headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36));
        _screenTitle.Dock = DockStyle.Fill;
        _screenTitle.TextAlign = ContentAlignment.MiddleLeft;
        _screenTitle.Font = new Font("Segoe UI Semibold", 13F);
        _screenTitle.ForeColor = Color.FromArgb(31, 41, 55);
        _screenTitle.AutoEllipsis = true;
        _userInfo.Dock = DockStyle.Fill;
        _userInfo.TextAlign = ContentAlignment.MiddleRight;
        _userInfo.ForeColor = Color.FromArgb(75, 85, 99);
        _userInfo.Font = new Font("Segoe UI", 9.5F);
        _userInfo.AutoEllipsis = true;
        headerLayout.Controls.Add(_screenTitle, 0, 0);
        headerLayout.Controls.Add(_userInfo, 1, 0);
        header.Controls.Add(headerLayout);
        _content.Dock = DockStyle.Fill;
        _content.BackColor = WorkspaceColor;
        _content.Padding = new Padding(12);
        workArea.Controls.Add(header, 0, 0);
        workArea.Controls.Add(_content, 0, 1);
        root.Controls.Add(sidebar, 0, 0);
        root.Controls.Add(workArea, 1, 0);
        Controls.Add(root);
    }

    private void AddMenu(FlowLayoutPanel menu, string key, string text, string title)
    {
        var button = CreateMenuButton(text);
        button.Click += (_, _) => OpenScreen(key, title);
        _menuButtons.Add(key, button);
        menu.Controls.Add(button);
    }

    private static Button CreateMenuButton(string text)
    {
        var button = new Button
        {
            Text = text,
            Width = 210,
            Height = 48,
            Margin = new Padding(0, 0, 0, 6),
            FlatStyle = FlatStyle.Flat,
            FlatAppearance = { BorderSize = 0 },
            BackColor = SidebarColor,
            ForeColor = Color.White,
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(12, 0, 0, 0),
            Font = new Font("Segoe UI", 9.5F),
            Cursor = Cursors.Hand
        };
        button.FlatAppearance.MouseOverBackColor = Color.FromArgb(44, 58, 78);
        button.FlatAppearance.MouseDownBackColor = Color.FromArgb(22, 128, 91);
        return button;
    }

    private void InitializeForRole()
    {
        _userInfo.Text = $"{SessionManager.CurrentFullName}  ·  {SessionManager.CurrentRole}";
        var role = SessionManager.CurrentRole;
        foreach (var entry in _menuButtons)
        {
            entry.Value.Visible = role switch
            {
                "Admin" => true,
                "Cashier" => entry.Key is "POS" or "Customer",
                "Warehouse" => entry.Key is "Category" or "Product",
                _ => false
            };
        }

        var defaultScreen = role switch
        {
            "Admin" => "Category",
            "Cashier" => "POS",
            "Warehouse" => "Product",
            _ => string.Empty
        };
        if (defaultScreen.Length == 0)
        {
            MessageBox.Show("Tài khoản chưa được cấp vai trò hợp lệ.", "Không thể truy cập", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            Close();
            return;
        }
        OpenScreen(defaultScreen, defaultScreen switch
        {
            "Category" => "QUẢN LÝ DANH MỤC NHÓM HÀNG",
            "POS" => "BÁN HÀNG TẠI QUẦY",
            _ => "QUẢN LÝ SẢN PHẨM & KHO HÀNG"
        });
    }

    private void OpenScreen(string key, string title)
    {
        var role = SessionManager.CurrentRole;
        var allowed = role == "Admin"
            || role == "Cashier" && key is "POS" or "Customer"
            || role == "Warehouse" && key is "Category" or "Product";
        if (!allowed)
        {
            MessageBox.Show("Vai trò hiện tại không được phép mở chức năng này.", "Từ chối truy cập", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            return;
        }
        if (key == "Reports" && role != "Admin")
        {
            MessageBox.Show("Bạn không có quyền xem dữ liệu tài chính của tiệm.", "Từ chối truy cập", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            return;
        }

        Form? child = key switch
        {
            "POS" => new FormPOS(),
            "Category" => new FormCategoryManagement(),
            "Product" => new FormProductManagement(),
            "Customer" => new FormCustomerManagement(),
            "Reports" => new FormQuickReport(),
            "Users" => new FormUserManagement(),
            _ => null
        };
        if (child is null) return;

        _activeForm?.Close();
        _activeForm?.Dispose();
        _activeForm = child;
        foreach (var button in _menuButtons.Values)
            button.BackColor = SidebarColor;
        if (_menuButtons.TryGetValue(key, out var activeButton))
            activeButton.BackColor = ActiveColor;
        _screenTitle.Text = title;
        _content.Controls.Clear();
        child.TopLevel = false;
        child.FormBorderStyle = FormBorderStyle.None;
        child.Dock = DockStyle.Fill;
        _content.Controls.Add(child);
        child.Show();
    }

    private void Logout()
    {
        if (MessageBox.Show("Bạn có chắc muốn đăng xuất?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            return;
        ClearSession();
        Close();
    }

    private static void ClearSession()
    {
        SessionManager.JwtToken = string.Empty;
        SessionManager.CurrentUsername = string.Empty;
        SessionManager.CurrentFullName = string.Empty;
        SessionManager.CurrentRole = string.Empty;
        ApiClientService.SetSessionToken(string.Empty);
    }
}
