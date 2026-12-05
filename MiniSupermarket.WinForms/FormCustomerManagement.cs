using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace MiniSupermarket.WinForms;

public partial class FormCustomerManagement : Form
{
    // ===== Bảng màu và font =====
    private static readonly Color ColorPrimary = Color.FromArgb(37, 99, 235);
    private static readonly Color ColorAccent = Color.FromArgb(79, 70, 229);
    private static readonly Color ColorSuccess = Color.FromArgb(22, 163, 74);
    private static readonly Color ColorWarning = Color.FromArgb(217, 119, 6);
    private static readonly Color ColorDanger = Color.FromArgb(220, 38, 38);
    private static readonly Color ColorNeutral = Color.FromArgb(100, 116, 139);
    private static readonly Color ColorBackground = Color.FromArgb(243, 244, 246);
    private static readonly Color ColorBorder = Color.FromArgb(229, 231, 235);
    private static readonly Color ColorText = Color.FromArgb(31, 41, 55);
    private static readonly Color ColorGridHeader = Color.FromArgb(30, 41, 59);
    private static readonly Font FontBase = new("Segoe UI", 10F);
    private static readonly Font FontBold = new("Segoe UI Semibold", 10F);
    private static readonly Font FontTitle = new("Segoe UI Semibold", 18F);
    private static readonly Font FontSubtitle = new("Segoe UI", 9.5F);

    // ===== Các control được tạo hoàn toàn bằng code =====
    private readonly DataGridView dgvCustomers = new();
    private readonly TextBox txtCustomerId = new();
    private readonly TextBox txtCustomerName = new();
    private readonly TextBox txtPhoneNumber = new();
    private readonly TextBox txtAddress = new();
    private readonly TextBox txtRewardPoints = new();
    private readonly TextBox txtKeyword = new();
    private readonly ComboBox cboMembershipRank = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly Label lblStatus = new();
    private readonly Button btnLoad = new() { Text = "Tải lại" };
    private readonly Button btnAdd = new() { Text = "Thêm" };
    private readonly Button btnUpdate = new() { Text = "Sửa" };
    private readonly Button btnDelete = new() { Text = "Xóa" };
    private readonly Button btnSearch = new() { Text = "Tìm kiếm" };

    public FormCustomerManagement()
    {
        InitializeComponent();
        BuildUi();   // Phải gọi trước khi dùng cboMembershipRank

        // Nạp các hạng thẻ vào ComboBox
        cboMembershipRank.Items.AddRange(["Chuẩn", "Bạc", "Vàng", "Bạch Kim"]);
        cboMembershipRank.SelectedIndex = 0;

        Load += FormCustomerManagement_Load;
        btnLoad.Click += btnLoad_Click;
        btnAdd.Click += btnAdd_Click;
        btnUpdate.Click += btnUpdate_Click;
        btnDelete.Click += btnDelete_Click;
        btnSearch.Click += btnSearch_Click;
        dgvCustomers.CellClick += dgvCustomers_CellClick;
        dgvCustomers.CellFormatting += dgvCustomers_CellFormatting;
    }

    // ================= GIAO DIỆN =================
    private void BuildUi()
    {
        SuspendLayout();

        Text = "Quản lý khách hàng";
        ClientSize = new Size(1100, 720);
        MinimumSize = new Size(900, 600);
        StartPosition = FormStartPosition.Manual;
        Location = new Point(100, 80);
        BackColor = ColorBackground;
        Font = FontBase;
        DoubleBuffered = true;

        StyleInput(txtCustomerId, readOnly: true);   // ID do server tự tăng
        StyleInput(txtCustomerName);
        StyleInput(txtPhoneNumber);
        StyleInput(txtAddress);
        StyleInput(txtRewardPoints);
        StyleInput(cboMembershipRank);
        StyleInput(txtKeyword);
        txtKeyword.Width = 260;
        txtKeyword.PlaceholderText = "Tìm theo tên hoặc SĐT...";

        StyleButton(btnLoad, ColorNeutral);
        StyleButton(btnAdd, ColorSuccess);
        StyleButton(btnUpdate, ColorWarning);
        StyleButton(btnDelete, ColorDanger);
        StyleButton(btnSearch, ColorPrimary);

        // Lưới nhập liệu 2 cặp (nhãn + ô nhập) mỗi dòng:
        // (Mã, Tên) | (SĐT, Địa chỉ) | (Điểm, Hạng thẻ)
        var fields = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            ColumnCount = 4,
            BackColor = Color.White
        };
        fields.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        fields.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        AddField(fields, "Mã khách hàng", txtCustomerId);
        AddField(fields, "Tên khách hàng", txtCustomerName);
        AddField(fields, "Số điện thoại", txtPhoneNumber);
        AddField(fields, "Địa chỉ", txtAddress);
        AddField(fields, "Điểm tích lũy", txtRewardPoints);
        AddField(fields, "Hạng thẻ", cboMembershipRank);

        // Thanh công cụ: nút CRUD bên trái, tìm kiếm bên phải
        var leftFlow = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            WrapContents = false,
            Margin = Padding.Empty
        };
        leftFlow.Controls.AddRange([btnLoad, btnAdd, btnUpdate, btnDelete]);

        txtKeyword.Margin = new Padding(0, 6, 8, 0);
        var rightFlow = new FlowLayoutPanel
        {
            Anchor = AnchorStyles.Right,
            AutoSize = true,
            WrapContents = false,
            Margin = Padding.Empty
        };
        rightFlow.Controls.AddRange([txtKeyword, btnSearch]);

        var toolbar = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            ColumnCount = 2,
            RowCount = 1,
            BackColor = Color.White
        };
        toolbar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        toolbar.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        toolbar.Controls.Add(leftFlow, 0, 0);
        toolbar.Controls.Add(rightFlow, 1, 0);

        StyleGrid(dgvCustomers);

        lblStatus.Dock = DockStyle.Fill;
        lblStatus.TextAlign = ContentAlignment.MiddleLeft;
        lblStatus.ForeColor = ColorNeutral;
        lblStatus.Padding = new Padding(16, 0, 0, 0);
        lblStatus.Margin = Padding.Empty;
        lblStatus.Text = "Đang tải dữ liệu...";

        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 5,
            BackColor = ColorBackground
        };
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 84));
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 32));
        root.Controls.Add(MakeHeader("QUẢN LÝ KHÁCH HÀNG", "Hệ thống siêu thị mini"), 0, 0);
        root.Controls.Add(MakeCard("Thông tin khách hàng", fields, new Padding(16, 16, 16, 0)), 0, 1);
        root.Controls.Add(MakeCard(null, toolbar, new Padding(16, 12, 16, 12)), 0, 2);
        root.Controls.Add(dgvCustomers, 0, 3);
        root.Controls.Add(lblStatus, 0, 4);
        Controls.Add(root);

        dgvCustomers.DataBindingComplete += (_, _) =>
        {
            SetColumn("CustomerId", "Mã", 15);
            SetColumn("CustomerName", "Tên khách hàng", 40);
            SetColumn("PhoneNumber", "Số điện thoại", 25);
            SetColumn("Address", "Địa chỉ", 45);
            SetColumn("RewardPoints", "Điểm", 15);
            SetColumn("MembershipRank", "Hạng thẻ", 20);
            lblStatus.Text = $"Tổng số: {dgvCustomers.Rows.Count} khách hàng";
        };

        ResumeLayout();
    }

    // Thanh tiêu đề: nền chuyển sắc, chữ nằm giữa, có dòng phụ bên dưới
    private static Panel MakeHeader(string title, string subtitle)
    {
        var header = new Panel { Dock = DockStyle.Fill, Margin = Padding.Empty };
        header.Paint += (_, e) =>
        {
            var rect = header.ClientRectangle;
            if (rect.Width <= 0 || rect.Height <= 0) return;

            using var brush = new System.Drawing.Drawing2D.LinearGradientBrush(
                rect, ColorPrimary, ColorAccent, 0f);
            e.Graphics.FillRectangle(brush, rect);

            using var center = new StringFormat
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center
            };
            using var subtitleBrush = new SolidBrush(Color.FromArgb(219, 234, 254));
            e.Graphics.DrawString(title, FontTitle, Brushes.White,
                new RectangleF(0, 8, rect.Width, 46), center);
            e.Graphics.DrawString(subtitle, FontSubtitle, subtitleBrush,
                new RectangleF(0, 52, rect.Width, 24), center);
        };
        header.Resize += (_, _) => header.Invalidate();
        return header;
    }

    private static TableLayoutPanel MakeCard(string? title, Control content, Padding margin)
    {
        var card = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            ColumnCount = 1,
            BackColor = Color.White,
            Padding = new Padding(16),
            Margin = margin
        };
        card.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        card.Paint += (_, e) =>
        {
            using var pen = new Pen(ColorBorder);
            e.Graphics.DrawRectangle(pen, 0, 0, card.Width - 1, card.Height - 1);
        };
        card.Resize += (_, _) => card.Invalidate();

        if (title is not null)
        {
            card.Controls.Add(new Label
            {
                Text = title,
                AutoSize = true,
                Font = FontBold,
                ForeColor = ColorPrimary,
                Margin = new Padding(0, 0, 0, 8)
            });
        }

        content.Dock = DockStyle.Fill;
        card.Controls.Add(content);
        return card;
    }

    private static void AddField(TableLayoutPanel table, string label, Control input)
    {
        table.Controls.Add(new Label
        {
            Text = label,
            AutoSize = true,
            Anchor = AnchorStyles.Left,
            ForeColor = ColorText,
            Margin = new Padding(0, 8, 12, 8)
        });
        input.Dock = DockStyle.Fill;
        input.Margin = new Padding(0, 4, 24, 4);
        table.Controls.Add(input);
    }

    private static void StyleButton(Button button, Color color)
    {
        button.Size = new Size(110, 38);
        button.FlatStyle = FlatStyle.Flat;
        button.FlatAppearance.BorderSize = 0;
        button.BackColor = color;
        button.ForeColor = Color.White;
        button.Font = FontBold;
        button.Cursor = Cursors.Hand;
        button.Margin = new Padding(0, 0, 8, 0);
        button.FlatAppearance.MouseOverBackColor = Darken(color, 25);
        button.FlatAppearance.MouseDownBackColor = Darken(color, 45);
    }

    private static void StyleInput(Control control, bool readOnly = false)
    {
        control.Font = FontBase;
        if (control is TextBox tb)
        {
            tb.BorderStyle = BorderStyle.FixedSingle;
            if (readOnly)
            {
                tb.ReadOnly = true;
                tb.BackColor = Color.FromArgb(229, 231, 235);
            }
        }
    }

    private static void StyleGrid(DataGridView grid)
    {
        grid.Dock = DockStyle.Fill;
        grid.Margin = new Padding(16, 0, 16, 8);
        grid.BackgroundColor = Color.White;
        grid.BorderStyle = BorderStyle.FixedSingle;
        grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        grid.GridColor = ColorBorder;
        grid.RowHeadersVisible = false;
        grid.RowTemplate.Height = 36;

        grid.EnableHeadersVisualStyles = false;
        grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        grid.ColumnHeadersHeight = 42;
        grid.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = ColorGridHeader,
            ForeColor = Color.White,
            Font = FontBold,
            SelectionBackColor = ColorGridHeader,
            SelectionForeColor = Color.White,
            Alignment = DataGridViewContentAlignment.MiddleLeft,
            Padding = new Padding(10, 0, 0, 0)
        };
        grid.DefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = Color.White,
            ForeColor = ColorText,
            Font = FontBase,
            SelectionBackColor = Color.FromArgb(219, 234, 254),
            SelectionForeColor = ColorText,
            Padding = new Padding(10, 0, 0, 0)
        };
        grid.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = Color.FromArgb(249, 250, 251)
        };

        grid.ReadOnly = true;
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.AllowUserToResizeRows = false;
        grid.MultiSelect = false;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
    }

    private void SetColumn(string name, string header, float weight)
    {
        if (dgvCustomers.Columns[name] is { } col)
        {
            col.HeaderText = header;
            col.FillWeight = weight;
        }
    }

    // Tô màu cột "Hạng thẻ" theo cấp bậc
    private void dgvCustomers_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || e.Value is not string rank) return;
        if (dgvCustomers.Columns[e.ColumnIndex].Name != "MembershipRank") return;

        e.CellStyle.ForeColor = rank switch
        {
            "Bạch Kim" => Color.FromArgb(124, 58, 237),   // Tím
            "Vàng" => Color.FromArgb(180, 120, 0),        // Vàng đậm
            "Bạc" => Color.FromArgb(100, 116, 139),       // Xám xanh
            _ => ColorText
        };
        e.CellStyle.Font = FontBold;
    }

    private static Color Darken(Color c, int amount) =>
        Color.FromArgb(Math.Max(0, c.R - amount), Math.Max(0, c.G - amount), Math.Max(0, c.B - amount));

    // ================= XỬ LÝ NGHIỆP VỤ (GỌI API) =================

    // Tạo HttpClient có gắn kèm Bearer Token bảo mật (Token lấy từ SessionManager sau khi đăng nhập)
    private HttpClient GetAuthenticatedClient()
    {
        var client = new HttpClient
        {
            BaseAddress = new Uri("https://localhost:7118/api/")   // Port phải khớp với API
        };

        // Đính kèm Token vào Header theo chuẩn Bearer Authentication
        if (!string.IsNullOrEmpty(SessionManager.JwtToken))
        {
            client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", SessionManager.JwtToken);
        }
        return client;
    }

    private async void FormCustomerManagement_Load(object? sender, EventArgs e)
    {
        // Phân quyền giao diện: chỉ Admin mới được thao tác nút Xóa khách hàng
        if (SessionManager.CurrentRole != "Admin")
        {
            btnDelete.Enabled = false;
            btnDelete.Text = "Xóa (Chỉ Admin)";
            btnDelete.Width = 160;                 // Nới rộng để chữ không bị cắt
            btnDelete.BackColor = ColorNeutral;    // Đổi màu xám để biểu thị nút bị khóa
        }

        // Hiển thị vai trò đang đăng nhập trên tiêu đề Form
        Text = $"Quản lý Khách hàng - Quyền hiện tại: {SessionManager.CurrentRole}";

        await LoadCustomersAsync();
    }

    // GET: lấy danh sách khách hàng đổ lên DataGridView
    private async Task LoadCustomersAsync()
    {
        try
        {
            using var client = GetAuthenticatedClient();
            var customers = await client.GetFromJsonAsync<List<CustomerDto>>("customers");
            dgvCustomers.DataSource = customers;
        }
        catch (Exception ex)
        {
            lblStatus.Text = "Không tải được dữ liệu";
            MessageBox.Show("Lỗi quyền truy cập hoặc mất kết nối: " + ex.Message, "Lỗi",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async void btnLoad_Click(object? sender, EventArgs e) => await LoadCustomersAsync();

    // Click 1 dòng: hiển thị dữ liệu lên các ô nhập liệu
    private void dgvCustomers_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;

        if (dgvCustomers.Rows[e.RowIndex].DataBoundItem is CustomerDto c)
        {
            txtCustomerId.Text = c.CustomerId.ToString();
            txtCustomerName.Text = c.CustomerName;
            txtPhoneNumber.Text = c.PhoneNumber;
            txtAddress.Text = c.Address ?? string.Empty;
            txtRewardPoints.Text = c.RewardPoints.ToString();
            cboMembershipRank.SelectedItem = c.MembershipRank;
        }
    }

    // Gom dữ liệu từ các ô nhập thành CustomerDto; trả về null nếu điểm không hợp lệ
    private CustomerDto? ReadInputs(int id = 0)
    {
        if (!int.TryParse(txtRewardPoints.Text, out int points) || points < 0)
        {
            MessageBox.Show("Điểm tích lũy phải là số nguyên không âm!", "Cảnh báo",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return null;
        }

        return new CustomerDto
        {
            CustomerId = id,
            CustomerName = txtCustomerName.Text.Trim(),
            PhoneNumber = txtPhoneNumber.Text.Trim(),
            Address = txtAddress.Text.Trim(),
            RewardPoints = points,
            MembershipRank = cboMembershipRank.SelectedItem?.ToString() ?? "Chuẩn"
        };
    }

    // CREATE
    private async void btnAdd_Click(object? sender, EventArgs e)
    {
        var newCustomer = ReadInputs();
        if (newCustomer is null) return;

        try
        {
            using var client = GetAuthenticatedClient();
            var response = await client.PostAsJsonAsync("customers", newCustomer);
            if (response.IsSuccessStatusCode)
            {
                MessageBox.Show("Thêm khách hàng mới thành công!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                await LoadCustomersAsync();
                ClearInputs();
            }
            else
            {
                // 400 (sai Data Annotations: tên, SĐT, điểm...) hoặc 409 (trùng SĐT): hiện đúng câu API trả về
                MessageBox.Show("Thêm mới thất bại: " + await ReadErrorAsync(response), "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show("Lỗi kết nối Server: " + ex.Message, "Lỗi",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // UPDATE
    private async void btnUpdate_Click(object? sender, EventArgs e)
    {
        if (!int.TryParse(txtCustomerId.Text, out int id))
        {
            MessageBox.Show("Vui lòng chọn khách hàng cần sửa!", "Cảnh báo",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var updateCustomer = ReadInputs(id);
        if (updateCustomer is null) return;

        try
        {
            using var client = GetAuthenticatedClient();
            var response = await client.PutAsJsonAsync($"customers/{id}", updateCustomer);
            if (response.IsSuccessStatusCode)
            {
                MessageBox.Show("Cập nhật khách hàng thành công!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                await LoadCustomersAsync();
                ClearInputs();
            }
            else
            {
                MessageBox.Show("Cập nhật thất bại: " + await ReadErrorAsync(response), "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show("Lỗi kết nối Server: " + ex.Message, "Lỗi",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // DELETE (chỉ Admin; Cashier bị khóa nút và API cũng trả 403)
    private async void btnDelete_Click(object? sender, EventArgs e)
    {
        if (!int.TryParse(txtCustomerId.Text, out int id))
        {
            MessageBox.Show("Vui lòng chọn khách hàng cần xóa!", "Cảnh báo",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var confirm = MessageBox.Show($"Bạn có chắc muốn xóa khách hàng ID = {id}?", "Xác nhận",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (confirm != DialogResult.Yes) return;

        try
        {
            using var client = GetAuthenticatedClient();
            var response = await client.DeleteAsync($"customers/{id}");
            if (response.IsSuccessStatusCode)
            {
                MessageBox.Show("Xóa thành công!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                await LoadCustomersAsync();
                ClearInputs();
            }
            else
            {
                MessageBox.Show("Xóa thất bại: " + await ReadErrorAsync(response), "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show("Lỗi kết nối Server: " + ex.Message, "Lỗi",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // SEARCH theo tên hoặc số điện thoại
    private async void btnSearch_Click(object? sender, EventArgs e)
    {
        string keyword = txtKeyword.Text.Trim();
        if (string.IsNullOrEmpty(keyword))
        {
            await LoadCustomersAsync();
            return;
        }

        try
        {
            using var client = GetAuthenticatedClient();
            var result = await client.GetFromJsonAsync<List<CustomerDto>>(
                $"customers/search?keyword={Uri.EscapeDataString(keyword)}");

            dgvCustomers.DataSource = result;

            if (result is null || result.Count == 0)
            {
                MessageBox.Show("Không tìm thấy khách hàng phù hợp!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show("Lỗi khi tìm kiếm: " + ex.Message, "Lỗi",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ClearInputs()
    {
        txtCustomerId.Clear();
        txtCustomerName.Clear();
        txtPhoneNumber.Clear();
        txtAddress.Clear();
        txtRewardPoints.Text = "0";
        cboMembershipRank.SelectedIndex = 0;
    }

    // Đọc thông báo lỗi từ response của API: 401/403, lỗi validation { "errors": {...} } hoặc { "message": "..." }
    private static async Task<string> ReadErrorAsync(HttpResponseMessage response)
    {
        if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            return "Phiên đăng nhập hết hạn hoặc chưa đăng nhập!";
        if (response.StatusCode == System.Net.HttpStatusCode.Forbidden)
            return "Bạn không có quyền thực hiện thao tác này!";

        try
        {
            var json = await response.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;

            // Lỗi Data Annotations do [ApiController] tự trả về
            if (root.TryGetProperty("errors", out var errors) && errors.ValueKind == JsonValueKind.Object)
            {
                var messages = errors.EnumerateObject()
                    .SelectMany(p => p.Value.EnumerateArray())
                    .Select(v => v.GetString())
                    .Where(s => !string.IsNullOrEmpty(s));
                return string.Join("\n", messages);
            }

            // Lỗi do Controller tự trả về
            if (root.TryGetProperty("message", out var msg) && msg.GetString() is { Length: > 0 } text)
                return text;
        }
        catch
        {
            // Body rỗng hoặc không phải JSON: dùng thông báo mặc định bên dưới
        }
        return response.ReasonPhrase ?? "Lỗi không xác định";
    }
}

// Lớp DTO trung gian tại Client hứng dữ liệu JSON trả về từ Server
public class CustomerDto
{
    public int CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string? Address { get; set; }
    public int RewardPoints { get; set; }
    public string MembershipRank { get; set; } = "Chuẩn";
}