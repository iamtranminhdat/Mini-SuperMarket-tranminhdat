using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace MiniSupermarket.WinForms;

public partial class FormCategoryManagement : Form
{
    // ===== Bảng màu và font =====
    private static readonly Color ColorPrimary = Color.FromArgb(22, 128, 91);
    private static readonly Color ColorAccent = Color.FromArgb(20, 63, 58);
    private static readonly Color ColorSuccess = Color.FromArgb(22, 128, 91);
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
    private readonly DataGridView dgvCategories = new();
    private readonly TextBox txtId = new();
    private readonly TextBox txtCategoryName = new();
    private readonly TextBox txtDescription = new();
    private readonly TextBox txtKeyword = new();
    private readonly Label lblStatus = new();
    private readonly Button btnLoad = new() { Text = "Tải lại" };
    private readonly Button btnAdd = new() { Text = "Thêm" };
    private readonly Button btnUpdate = new() { Text = "Sửa" };
    private readonly Button btnDelete = new() { Text = "Xóa" };
    private readonly Button btnSearch = new() { Text = "Tìm kiếm" };

    public FormCategoryManagement()
    {
        InitializeComponent();
        BuildUi();

        Load += FormCategoryManagement_Load;
        btnLoad.Click += btnLoad_Click;
        btnAdd.Click += btnAdd_Click;
        btnUpdate.Click += btnUpdate_Click;
        btnDelete.Click += btnDelete_Click;
        btnSearch.Click += btnSearch_Click;
        dgvCategories.CellClick += dgvCategories_CellClick;
    }

    // ================= GIAO DIỆN =================
    private void BuildUi()
    {
        SuspendLayout();

        // Cấu hình cửa sổ (đặt vị trí lệch nhau để 2 form không chồng khít)
        Text = "Quản lý nhóm hàng";
        ClientSize = new Size(1000, 680);
        MinimumSize = new Size(800, 560);
        StartPosition = FormStartPosition.Manual;
        Location = new Point(40, 40);
        BackColor = ColorBackground;
        Font = FontBase;
        DoubleBuffered = true;   // Giảm nháy hình khi vẽ lại

        // Ô nhập liệu
        StyleInput(txtId, readOnly: true);   // ID do server tự tăng
        StyleInput(txtCategoryName);
        StyleInput(txtDescription);
        StyleInput(txtKeyword);
        txtKeyword.Width = 260;
        txtKeyword.PlaceholderText = "Nhập từ khóa tìm kiếm...";

        // Nút lệnh: mỗi nút một màu theo ý nghĩa
        StyleButton(btnLoad, ColorNeutral);
        StyleButton(btnAdd, ColorSuccess);
        StyleButton(btnUpdate, ColorWarning);
        StyleButton(btnDelete, ColorDanger);
        StyleButton(btnSearch, ColorPrimary);

        // Khu nhập liệu: cột trái là nhãn, cột phải là ô nhập
        var fields = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            ColumnCount = 2,
            BackColor = Color.White
        };
        fields.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        AddField(fields, "Mã nhóm hàng", txtId);
        AddField(fields, "Tên nhóm hàng", txtCategoryName);
        AddField(fields, "Mô tả", txtDescription);

        // Thanh công cụ: nút CRUD bên trái, tìm kiếm bên phải
        var leftFlow = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            WrapContents = false,
            Margin = Padding.Empty
        };
        leftFlow.Controls.AddRange([btnLoad, btnAdd, btnUpdate, btnDelete]);

        txtKeyword.Margin = new Padding(0, 6, 8, 0);   // Căn ô nhập ngang hàng với nút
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

        StyleGrid(dgvCategories);

        // Thanh trạng thái phía dưới
        lblStatus.Dock = DockStyle.Fill;
        lblStatus.TextAlign = ContentAlignment.MiddleLeft;
        lblStatus.ForeColor = ColorNeutral;
        lblStatus.Padding = new Padding(16, 0, 0, 0);
        lblStatus.Margin = Padding.Empty;
        lblStatus.Text = "Đang tải dữ liệu...";

        // Bố cục gốc: Tiêu đề -> thẻ nhập liệu -> thẻ nút lệnh -> bảng dữ liệu -> thanh trạng thái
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
        root.Controls.Add(MakeHeader("QUẢN LÝ NHÓM HÀNG", "Hệ thống siêu thị mini"), 0, 0);
        root.Controls.Add(MakeCard("Thông tin nhóm hàng", fields, new Padding(16, 16, 16, 0)), 0, 1);
        root.Controls.Add(MakeCard(null, toolbar, new Padding(16, 12, 16, 12)), 0, 2);
        root.Controls.Add(dgvCategories, 0, 3);
        root.Controls.Add(lblStatus, 0, 4);
        Controls.Add(root);

        // Mỗi lần gán DataSource xong: đổi tiêu đề cột sang tiếng Việt và cập nhật tổng số
        dgvCategories.DataBindingComplete += (_, _) =>
        {
            SetColumn("CategoryId", "Mã", 20);
            SetColumn("CategoryName", "Tên nhóm hàng", 50);
            SetColumn("Description", "Mô tả", 80);
            lblStatus.Text = $"Tổng số: {dgvCategories.Rows.Count} nhóm hàng";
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

    // "Thẻ" nền trắng có viền mảnh, tiêu đề nhỏ màu xanh (tùy chọn)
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

        // Vẽ viền quanh thẻ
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

    // Thêm 1 dòng "nhãn + ô nhập" vào lưới nhập liệu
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

    // Nút phẳng, đổi màu khi rê chuột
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

    // Ô nhập: viền mảnh; ô chỉ đọc có nền xám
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

    // DataGridView phẳng: tiêu đề đậm, dòng xen kẽ màu, chọn nguyên dòng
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

        grid.EnableHeadersVisualStyles = false;   // Bắt buộc, nếu không Windows ghi đè màu tiêu đề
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
            SelectionBackColor = Color.FromArgb(220, 245, 235),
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

    // Đổi tiêu đề cột sang tiếng Việt và chỉnh độ rộng tương đối
    private void SetColumn(string name, string header, float weight)
    {
        if (dgvCategories.Columns[name] is { } col)
        {
            col.HeaderText = header;
            col.FillWeight = weight;
        }
    }

    private static Color Darken(Color c, int amount) =>
        Color.FromArgb(Math.Max(0, c.R - amount), Math.Max(0, c.G - amount), Math.Max(0, c.B - amount));

    // ================= XỬ LÝ NGHIỆP VỤ (GỌI API) =================

    // Tạo HttpClient có gắn kèm Bearer Token bảo mật (Token lấy từ SessionManager sau khi đăng nhập)
    private HttpClient GetAuthenticatedClient()
    {
        // Port phải khớp với API (Swagger của bạn đang chạy ở 7118)
        var client = new HttpClient
        {
            BaseAddress = new Uri("https://localhost:7118/api/")
        };

        // Đính kèm Token vào Header theo chuẩn Bearer Authentication
        if (!string.IsNullOrEmpty(SessionManager.JwtToken))
        {
            client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", SessionManager.JwtToken);
        }
        return client;
    }

    private async void FormCategoryManagement_Load(object? sender, EventArgs e)
    {
        await LoadDataAsync();
    }

    // GET: lấy danh sách và đổ lên DataGridView
    private async Task LoadDataAsync()
    {
        try
        {
            using var client = GetAuthenticatedClient();   // Sử dụng client đã gắn Bearer Token
            var categories = await client.GetFromJsonAsync<List<CategoryDto>>("categories");
            dgvCategories.DataSource = categories;
        }
        catch (Exception ex)
        {
            lblStatus.Text = "Không tải được dữ liệu";
            MessageBox.Show("Lỗi quyền truy cập hoặc mất kết nối: " + ex.Message, "Lỗi",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async void btnLoad_Click(object? sender, EventArgs e) => await LoadDataAsync();

    // Click 1 dòng: đưa dữ liệu lên các ô nhập
    private void dgvCategories_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;

        if (dgvCategories.Rows[e.RowIndex].DataBoundItem is CategoryDto cat)
        {
            txtId.Text = cat.CategoryId.ToString();
            txtCategoryName.Text = cat.CategoryName;
            txtDescription.Text = cat.Description ?? string.Empty;
        }
    }

    // CREATE: POST
    private async void btnAdd_Click(object? sender, EventArgs e)
    {
        var newCat = new CategoryDto
        {
            CategoryName = txtCategoryName.Text.Trim(),
            Description = txtDescription.Text.Trim()
        };

        try
        {
            using var client = GetAuthenticatedClient();
            var response = await client.PostAsJsonAsync("categories", newCat);
            if (response.IsSuccessStatusCode)
            {
                MessageBox.Show("Thêm mới thành công!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                await LoadDataAsync();
                ClearInputs();
            }
            else
            {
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

    // UPDATE: PUT /categories/{id}
    private async void btnUpdate_Click(object? sender, EventArgs e)
    {
        if (!int.TryParse(txtId.Text, out int id))
        {
            MessageBox.Show("Vui lòng chọn nhóm hàng cần sửa!", "Cảnh báo",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var updateCat = new CategoryDto
        {
            CategoryId = id,
            CategoryName = txtCategoryName.Text.Trim(),
            Description = txtDescription.Text.Trim()
        };

        try
        {
            using var client = GetAuthenticatedClient();
            var response = await client.PutAsJsonAsync($"categories/{id}", updateCat);
            if (response.IsSuccessStatusCode)
            {
                MessageBox.Show("Cập nhật thành công!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                await LoadDataAsync();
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

    // DELETE: DELETE /categories/{id}
    private async void btnDelete_Click(object? sender, EventArgs e)
    {
        if (!new[] { "Admin", "Warehouse" }.Contains(SessionManager.CurrentRole, StringComparer.OrdinalIgnoreCase))
        {
            MessageBox.Show("Bạn không có quyền xóa nhóm hàng này.",
                "Không đủ quyền", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (!int.TryParse(txtId.Text, out int id))
        {
            MessageBox.Show("Vui lòng chọn nhóm hàng cần xóa!", "Cảnh báo",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var confirm = MessageBox.Show($"Bạn có chắc muốn xóa nhóm hàng ID = {id}?", "Xác nhận",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (confirm != DialogResult.Yes) return;

        try
        {
            using var client = GetAuthenticatedClient();
            var response = await client.DeleteAsync($"categories/{id}");
            if (response.IsSuccessStatusCode)
            {
                MessageBox.Show("Xóa thành công!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                await LoadDataAsync();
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

    // SEARCH: GET /categories/search?keyword=...
    private async void btnSearch_Click(object? sender, EventArgs e)
    {
        string keyword = txtKeyword.Text.Trim();
        if (string.IsNullOrEmpty(keyword))
        {
            await LoadDataAsync();
            return;
        }

        try
        {
            // EscapeDataString để ký tự "&" trong từ khóa không làm hỏng query string
            using var client = GetAuthenticatedClient();
            var result = await client.GetFromJsonAsync<List<CategoryDto>>(
                $"categories/search?keyword={Uri.EscapeDataString(keyword)}");

            dgvCategories.DataSource = result;

            if (result is null || result.Count == 0)
            {
                MessageBox.Show("Không tìm thấy kết quả phù hợp!", "Thông báo",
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
        txtId.Clear();
        txtCategoryName.Clear();
        txtDescription.Clear();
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
public class CategoryDto
{
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public string? Description { get; set; }
}
