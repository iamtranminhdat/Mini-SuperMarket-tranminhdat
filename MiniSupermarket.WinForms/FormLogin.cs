using System.Net.Http.Json;
using System.Text.Json;

namespace MiniSupermarket.WinForms
{
    public partial class FormLogin : Form
    {
        // Khởi tạo HttpClient trỏ đến địa chỉ của Web API Backend (kiểm tra lại Port)
        private static readonly HttpClient _client = new HttpClient
        {
            BaseAddress = new Uri("https://localhost:7118/api/")
        };

        public FormLogin()
        {
            InitializeComponent();
            BuildLoginUi();
        }

        private void BuildLoginUi()
        {
            Text = "Đăng nhập · Tiệm Tạp hóa Thanh Bình";
            ClientSize = new Size(1000, 640);
            MinimumSize = new Size(900, 600);
            MaximumSize = new Size(1000, 640);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            BackColor = Color.FromArgb(247, 249, 252);
            Font = new Font("Segoe UI", 10F);
            Controls.Clear();

            var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Margin = Padding.Empty };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 43));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 57));

            var hero = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(20, 63, 58), Padding = new Padding(48) };
            var heroLayout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 5, BackColor = hero.BackColor };
            heroLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 31));
            heroLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
            heroLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 140));
            heroLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 34));
            heroLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
            var brand = new Label
            {
                Text = "THANH BÌNH",
                Dock = DockStyle.Fill,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 18F, FontStyle.Bold),
                TextAlign = ContentAlignment.BottomLeft
            };
            var eyebrow = new Label
            {
                Text = "HỆ THỐNG QUẢN LÝ BÁN LẺ",
                Dock = DockStyle.Fill,
                ForeColor = Color.FromArgb(167, 243, 208),
                Font = new Font("Segoe UI Semibold", 9F),
                TextAlign = ContentAlignment.MiddleLeft
            };
            var headline = new Label
            {
                Text = "Quản lý cửa hàng\ndễ dàng mỗi ngày",
                Dock = DockStyle.Fill,
                ForeColor = Color.White,
                Font = new Font("Segoe UI Semibold", 25F),
                TextAlign = ContentAlignment.MiddleLeft
            };
            var description = new Label
            {
                Text = "Danh mục, sản phẩm, khách hàng và bán hàng được kết nối trong một nơi.",
                Dock = DockStyle.Top,
                Height = 90,
                ForeColor = Color.FromArgb(203, 213, 225),
                Font = new Font("Segoe UI", 11F),
                TextAlign = ContentAlignment.TopLeft
            };
            var footer = new Label
            {
                Text = "TIỆM TẠP HÓA THANH BÌNH  ·  2026",
                Dock = DockStyle.Fill,
                ForeColor = Color.FromArgb(148, 163, 184),
                Font = new Font("Segoe UI", 8.5F),
                TextAlign = ContentAlignment.BottomLeft
            };
            heroLayout.Controls.Add(brand, 0, 0);
            heroLayout.Controls.Add(eyebrow, 0, 1);
            heroLayout.Controls.Add(headline, 0, 2);
            heroLayout.Controls.Add(description, 0, 3);
            heroLayout.Controls.Add(footer, 0, 4);
            hero.Controls.Add(heroLayout);

            var right = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(247, 249, 252), Padding = new Padding(34, 24, 34, 24) };
            var centerLayout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 3, Margin = Padding.Empty };
            centerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 5));
            centerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 90));
            centerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 5));
            centerLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 9));
            centerLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 82));
            centerLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 9));
            var formLayout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 11, Margin = Padding.Empty };
            formLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 28));
            formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
            formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
            formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 26));
            formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));
            formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 24));
            formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));
            formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 22));
            formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 50));
            formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 54));
            formLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            var welcome = new Label { Text = "CHÀO MỪNG TRỞ LẠI", Dock = DockStyle.Fill, ForeColor = Color.FromArgb(22, 128, 91), Font = new Font("Segoe UI Semibold", 9F), TextAlign = ContentAlignment.MiddleLeft };
            var title = new Label { Text = "Đăng nhập hệ thống", Dock = DockStyle.Fill, ForeColor = Color.FromArgb(15, 23, 42), Font = new Font("Segoe UI Semibold", 23F), TextAlign = ContentAlignment.MiddleLeft };
            var subtitle = new Label { Text = "Nhập tài khoản nhân viên để tiếp tục.", Dock = DockStyle.Fill, ForeColor = Color.FromArgb(100, 116, 139), TextAlign = ContentAlignment.MiddleLeft };
            StyleLoginLabel(lblUser, "Tài khoản nhân viên");
            StyleLoginLabel(lblPass, "Mật khẩu");
            StyleLoginInput(txtUser);
            StyleLoginInput(txtPass);
            txtUser.PlaceholderText = "Ví dụ: admin01";
            txtPass.PlaceholderText = "Nhập mật khẩu";
            btnLogin.Dock = DockStyle.Fill;
            btnLogin.Text = "Đăng nhập  →";
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.FlatAppearance.MouseOverBackColor = Color.FromArgb(18, 112, 79);
            btnLogin.BackColor = Color.FromArgb(22, 128, 91);
            btnLogin.ForeColor = Color.White;
            btnLogin.Font = new Font("Segoe UI Semibold", 11F);
            btnLogin.Cursor = Cursors.Hand;
            var credentials = new Label
            {
                Text = "Tài khoản mẫu: admin01 · cashier01 · ware01\nMật khẩu: 123456",
                Dock = DockStyle.Fill,
                ForeColor = Color.FromArgb(100, 116, 139),
                Font = new Font("Segoe UI", 9F),
                TextAlign = ContentAlignment.TopLeft
            };
            formLayout.Controls.Add(welcome, 0, 0);
            formLayout.Controls.Add(title, 0, 1);
            formLayout.Controls.Add(subtitle, 0, 2);
            formLayout.Controls.Add(lblUser, 0, 3);
            formLayout.Controls.Add(txtUser, 0, 4);
            formLayout.Controls.Add(lblPass, 0, 5);
            formLayout.Controls.Add(txtPass, 0, 6);
            formLayout.Controls.Add(new Panel(), 0, 7);
            formLayout.Controls.Add(btnLogin, 0, 8);
            formLayout.Controls.Add(credentials, 0, 9);
            centerLayout.Controls.Add(formLayout, 1, 1);
            right.Controls.Add(centerLayout);
            layout.Controls.Add(hero, 0, 0);
            layout.Controls.Add(right, 1, 0);
            Controls.Add(layout);
            AcceptButton = btnLogin;
        }

        private static void StyleLoginLabel(Label label, string text)
        {
            label.Text = text;
            label.Dock = DockStyle.Fill;
            label.ForeColor = Color.FromArgb(51, 65, 85);
            label.Font = new Font("Segoe UI Semibold", 9.5F);
            label.TextAlign = ContentAlignment.BottomLeft;
        }

        private static void StyleLoginInput(TextBox textBox)
        {
            textBox.Dock = DockStyle.Fill;
            textBox.BorderStyle = BorderStyle.FixedSingle;
            textBox.BackColor = Color.White;
            textBox.ForeColor = Color.FromArgb(15, 23, 42);
            textBox.Font = new Font("Segoe UI", 11F);
            textBox.Margin = new Padding(0, 3, 0, 4);
        }

        // Sự kiện khi người dùng bấm nút Đăng nhập
        private async void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUser.Text.Trim();
            string password = txtPass.Text.Trim();

            // Kiểm tra ràng buộc cơ bản phía Client
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ tài khoản và mật khẩu!", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                btnLogin.Enabled = false;
                btnLogin.Text = "Đang đăng nhập...";
                // Đóng gói dữ liệu gửi lên endpoint POST /api/auth/login
                var loginData = new { Username = username, Password = password };
                var response = await _client.PostAsJsonAsync("auth/login", loginData);

                if (response.IsSuccessStatusCode)
                {
                    // Đọc chuỗi JSON trả về từ Server khi đăng nhập thành công
                    var jsonString = await response.Content.ReadAsStringAsync();
                    using var doc = JsonDocument.Parse(jsonString);

                    // Trích xuất Token và Role lưu vào lớp tĩnh SessionManager dùng chung toàn ứng dụng
                    SessionManager.JwtToken = doc.RootElement.GetProperty("token").GetString() ?? string.Empty;
                    SessionManager.CurrentRole = doc.RootElement.GetProperty("role").GetString() ?? string.Empty;
                    SessionManager.CurrentUsername = doc.RootElement.GetProperty("username").GetString() ?? username;
                    SessionManager.CurrentFullName = doc.RootElement.GetProperty("fullName").GetString() ?? string.Empty;
                    ApiClientService.SetSessionToken(SessionManager.JwtToken);

                    MessageBox.Show($"Đăng nhập thành công với quyền: {SessionManager.CurrentRole}",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Mở trang điều hướng sau đăng nhập; các trang quản lý mở theo lựa chọn.
                    Hide();
                    using (var mainForm = new FormMainShell())
                        mainForm.ShowDialog();
                    ApiClientService.SetSessionToken(string.Empty);
                    Show();
                }
                else
                {
                    SessionManager.JwtToken = string.Empty;
                    SessionManager.CurrentUsername = string.Empty;
                    SessionManager.CurrentFullName = string.Empty;
                    SessionManager.CurrentRole = string.Empty;
                    MessageBox.Show("Sai tài khoản hoặc mật khẩu!", "Đăng nhập thất bại",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối đến Server: " + ex.Message, "Lỗi hệ thống",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (!IsDisposed)
                {
                    btnLogin.Enabled = true;
                    btnLogin.Text = "Đăng nhập  →";
                }
            }
        }
    }
}
