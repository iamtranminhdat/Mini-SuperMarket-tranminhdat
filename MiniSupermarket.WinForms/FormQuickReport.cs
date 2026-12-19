using System.Net.Http.Json;

namespace MiniSupermarket.WinForms;

public sealed class FormQuickReport : Form
{
    private readonly DateTimePicker _date = new() { Format = DateTimePickerFormat.Short };
    private readonly Label _orders = MakeValueLabel();
    private readonly Label _revenue = MakeValueLabel();
    private readonly Label _bestSeller = MakeValueLabel();

    public FormQuickReport()
    {
        Text = "Báo cáo doanh thu";
        Padding = new Padding(24);
        BackColor = Color.FromArgb(244, 245, 247);
        BuildUi();
        Load += async (_, _) => await LoadReportAsync();
    }

    private void BuildUi()
    {
        var root = new TableLayoutPanel { Dock = DockStyle.Top, Height = 320, ColumnCount = 1, RowCount = 3 };
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 52));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 170));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 76));
        var filter = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false, Padding = new Padding(0, 4, 0, 0) };
        filter.Controls.Add(new Label { Text = "Ngày báo cáo:", AutoSize = true, Padding = new Padding(0, 8, 8, 0) });
        _date.Width = 140;
        filter.Controls.Add(_date);
        var run = new Button { Text = "Xem báo cáo", Width = 130, Height = 34, BackColor = Color.FromArgb(37, 99, 235), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
        run.Click += async (_, _) => await LoadReportAsync();
        filter.Controls.Add(run);

        var cards = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, Padding = new Padding(0, 8, 0, 8) };
        for (var index = 0; index < 3; index++) cards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
        AddCard(cards, 0, "TỔNG SỐ HÓA ĐƠN", _orders, Color.FromArgb(37, 99, 235));
        AddCard(cards, 1, "TỔNG DOANH THU", _revenue, Color.FromArgb(22, 163, 74));
        AddCard(cards, 2, "MẶT HÀNG BÁN CHẠY", _bestSeller, Color.FromArgb(124, 58, 237));
        var note = new Label
        {
            Text = "Báo cáo hiện lấy giao dịch trong phiên chạy POS này. Lưu hóa đơn lâu dài sẽ được bổ sung ở Buổi 5.",
            Dock = DockStyle.Fill, ForeColor = Color.FromArgb(100, 116, 139), TextAlign = ContentAlignment.MiddleLeft
        };
        root.Controls.Add(filter, 0, 0);
        root.Controls.Add(cards, 0, 1);
        root.Controls.Add(note, 0, 2);
        Controls.Add(root);
    }

    private static Label MakeValueLabel() => new()
    {
        Dock = DockStyle.Fill, ForeColor = Color.White, Font = new Font("Segoe UI Semibold", 21F),
        TextAlign = ContentAlignment.MiddleCenter, AutoEllipsis = true
    };

    private static void AddCard(TableLayoutPanel parent, int column, string title, Label value, Color color)
    {
        var card = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 2, ColumnCount = 1, BackColor = color, Margin = new Padding(6) };
        card.RowStyles.Add(new RowStyle(SizeType.Percent, 42));
        card.RowStyles.Add(new RowStyle(SizeType.Percent, 58));
        card.Controls.Add(new Label { Text = title, Dock = DockStyle.Fill, ForeColor = Color.White, Font = new Font("Segoe UI Semibold", 9F), TextAlign = ContentAlignment.MiddleCenter }, 0, 0);
        card.Controls.Add(value, 0, 1);
        parent.Controls.Add(card, column, 0);
    }

    private async Task LoadReportAsync()
    {
        if (SessionManager.CurrentRole != "Admin")
        {
            MessageBox.Show("Bạn không có quyền xem dữ liệu tài chính của tiệm.", "Từ chối", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            return;
        }
        try
        {
            var date = Uri.EscapeDataString(_date.Value.ToString("yyyy-MM-dd"));
            var report = await ApiClientService.Client.GetFromJsonAsync<ReportDto>($"orders/report?date={date}");
            _orders.Text = (report?.TotalOrders ?? 0).ToString();
            _revenue.Text = (report?.TotalRevenue ?? 0).ToString("N0") + " ₫";
            _bestSeller.Text = report?.BestSeller ?? "Chưa có dữ liệu";
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Không tải được báo cáo: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private sealed record ReportDto(int TotalOrders, decimal TotalRevenue, string BestSeller);
}
