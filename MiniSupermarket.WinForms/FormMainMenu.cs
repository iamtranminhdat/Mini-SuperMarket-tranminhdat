namespace MiniSupermarket.WinForms;

/// <summary>Trang điều hướng tới các chức năng quản lý sau khi đăng nhập.</summary>
public sealed class FormMainMenu : Form
{
    public FormMainMenu()
    {
        Text = "Trang quản lý - Siêu thị mini";
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(560, 360);
        ClientSize = new Size(680, 420);
        BackColor = Color.FromArgb(243, 244, 246);
        Font = new Font("Segoe UI", 10F);

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 4,
            Padding = Padding.Empty,
            Margin = Padding.Empty,
            BackColor = BackColor
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 96));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 76));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 46));

        var title = new Label
        {
            Text = "HỆ THỐNG SIÊU THỊ MINI",
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleCenter,
            Font = new Font("Segoe UI Semibold", 20F),
            ForeColor = Color.White,
            BackColor = Color.FromArgb(37, 99, 235)
        };
        var subtitle = new Label
        {
            Text = $"Xin chào! Quyền hiện tại: {SessionManager.CurrentRole}\nChọn chức năng bạn muốn sử dụng",
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleCenter,
            ForeColor = Color.FromArgb(55, 65, 81)
        };

        var categoryButton = CreateMenuButton("Quản lý Category", Color.FromArgb(37, 99, 235));
        categoryButton.Click += (_, _) => OpenManagementForm(new FormCategoryManagement());

        var customerButton = CreateMenuButton("Quản lý Customer", Color.FromArgb(22, 163, 74));
        customerButton.Click += (_, _) => OpenManagementForm(new FormCustomerManagement());

        var buttons = new FlowLayoutPanel
        {
            Dock = DockStyle.None,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            AutoSize = true,
            Anchor = AnchorStyles.None,
            Margin = Padding.Empty,
            Padding = Padding.Empty
        };
        buttons.Controls.Add(categoryButton);
        buttons.Controls.Add(customerButton);

        var logoutButton = new Button
        {
            Text = "Đăng xuất",
            Dock = DockStyle.Fill,
            FlatStyle = FlatStyle.Flat,
            ForeColor = Color.FromArgb(75, 85, 99),
            BackColor = Color.White
        };
        logoutButton.Click += (_, _) => Close();

        layout.Controls.Add(title, 0, 0);
        layout.Controls.Add(subtitle, 0, 1);
        layout.Controls.Add(buttons, 0, 2);
        layout.Controls.Add(logoutButton, 0, 3);
        Controls.Add(layout);
    }

    private static Button CreateMenuButton(string text, Color color) => new()
    {
        Text = text,
        Width = 300,
        Height = 58,
        Margin = new Padding(0, 0, 0, 14),
        FlatStyle = FlatStyle.Flat,
        FlatAppearance = { BorderSize = 0 },
        BackColor = color,
        ForeColor = Color.White,
        Font = new Font("Segoe UI Semibold", 12F),
        Cursor = Cursors.Hand
    };

    private void OpenManagementForm(Form form)
    {
        using (form)
            form.ShowDialog(this);
    }
}
