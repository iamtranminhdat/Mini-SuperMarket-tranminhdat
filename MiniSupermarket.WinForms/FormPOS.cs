using System.Net.Http.Json;
using System.Text.Json;

namespace MiniSupermarket.WinForms;

public sealed class FormPOS : Form
{
    private readonly List<CartItem> _cart = [];
    private readonly TextBox _barcode = new() { PlaceholderText = "Quét hoặc nhập mã vạch, nhấn Enter" };
    private readonly TextBox _phone = new() { PlaceholderText = "SĐT khách hàng (không bắt buộc)" };
    private readonly Label _customer = new() { Text = "Khách vãng lai" };
    private readonly Label _total = new() { Text = "0 ₫" };
    private readonly Label _change = new() { Text = "Tiền thừa: 0 ₫" };
    private readonly TextBox _cash = new() { PlaceholderText = "Tiền khách đưa" };
    private readonly DataGridView _grid = new();
    private readonly DataGridView _productGrid = new();
    private readonly Label _catalogStatus = new() { Text = "Đang tải sản phẩm...", ForeColor = WinFormsTheme.Muted };

    public FormPOS()
    {
        Text = "Bán hàng POS";
        Padding = new Padding(14);
        BackColor = Color.FromArgb(244, 245, 247);
        BuildUi();
        Load += async (_, _) => await LoadProductsAsync();
        _barcode.KeyDown += async (_, e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; await AddScannedProductAsync(); } };
        _phone.Leave += async (_, _) => await FindCustomerAsync();
        _cash.TextChanged += (_, _) => UpdateChange();
    }

    private void BuildUi()
    {
        var root = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65));
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35));
        var left = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 3, Padding = new Padding(0, 0, 12, 0) };
        left.RowStyles.Add(new RowStyle(SizeType.Absolute, 52));
        left.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        left.RowStyles.Add(new RowStyle(SizeType.Absolute, 28));
        _barcode.Dock = DockStyle.Fill;
        _barcode.Font = new Font("Segoe UI", 12F);
        _grid.Dock = DockStyle.Fill;
        _grid.ReadOnly = true;
        _grid.AllowUserToAddRows = false;
        _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _grid.BackgroundColor = Color.White;
        _grid.Columns.Add("ProductId", "Mã SP");
        _grid.Columns.Add("ProductName", "Tên sản phẩm");
        _grid.Columns.Add("UnitPrice", "Đơn giá");
        _grid.Columns.Add("Quantity", "SL");
        _grid.Columns.Add("LineTotal", "Thành tiền");
        _grid.Columns[1].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        WinFormsTheme.StyleGrid(_grid);

        _productGrid.Dock = DockStyle.Fill;
        _productGrid.ReadOnly = true;
        _productGrid.AllowUserToAddRows = false;
        _productGrid.AutoGenerateColumns = false;
        _productGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _productGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _productGrid.MultiSelect = false;
        _productGrid.BackgroundColor = Color.White;
        _productGrid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Barcode", HeaderText = "Mã vạch", FillWeight = 85 });
        _productGrid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ProductName", HeaderText = "Tên sản phẩm", FillWeight = 145 });
        _productGrid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Price", HeaderText = "Đơn giá", FillWeight = 70, DefaultCellStyle = new DataGridViewCellStyle { Format = "N0" } });
        _productGrid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "StockQuantity", HeaderText = "Tồn kho", FillWeight = 55 });
        WinFormsTheme.StyleGrid(_productGrid);
        var addSelected = MakeButton("Thêm sản phẩm đang chọn vào giỏ", Color.FromArgb(22, 128, 91));
        addSelected.Dock = DockStyle.Right;
        addSelected.Width = 250;
        addSelected.Click += (_, _) => AddSelectedProduct();
        _productGrid.CellDoubleClick += (_, e) => { if (e.RowIndex >= 0) AddSelectedProduct(); };
        var catalogPage = new TabPage("Sản phẩm") { BackColor = Color.White, Padding = new Padding(8) };
        var catalogLayout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2 };
        catalogLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        catalogLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
        var catalogActions = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 5, 0, 0) };
        catalogActions.Controls.Add(addSelected);
        catalogLayout.Controls.Add(_productGrid, 0, 0);
        catalogLayout.Controls.Add(catalogActions, 0, 1);
        catalogPage.Controls.Add(catalogLayout);
        var cartPage = new TabPage("Giỏ hàng") { BackColor = Color.White, Padding = new Padding(8) };
        cartPage.Controls.Add(_grid);
        var tabs = new TabControl { Dock = DockStyle.Fill, Font = new Font("Segoe UI Semibold", 9.5F) };
        tabs.TabPages.Add(cartPage);
        tabs.TabPages.Add(catalogPage);
        tabs.SelectedTab = catalogPage;
        _catalogStatus.Dock = DockStyle.Fill;
        _catalogStatus.TextAlign = ContentAlignment.MiddleLeft;
        left.Controls.Add(_barcode, 0, 0);
        left.Controls.Add(tabs, 0, 1);
        left.Controls.Add(_catalogStatus, 0, 2);

        var right = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 10, Padding = new Padding(10, 4, 4, 4) };
        right.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
        right.RowStyles.Add(new RowStyle(SizeType.Absolute, 78));
        right.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
        right.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));
        right.RowStyles.Add(new RowStyle(SizeType.Absolute, 66));
        right.RowStyles.Add(new RowStyle(SizeType.Absolute, 78));
        right.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
        right.RowStyles.Add(new RowStyle(SizeType.Absolute, 58));
        right.RowStyles.Add(new RowStyle(SizeType.Absolute, 58));
        right.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        right.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
        var title = new Label { Text = "Thanh toán", Dock = DockStyle.Fill, Font = new Font("Segoe UI Semibold", 16F) };
        right.Controls.Add(title, 0, 0);
        AddControl(right, 1, "Khách hàng", _phone);
        _customer.Dock = DockStyle.Fill;
        _customer.ForeColor = Color.FromArgb(37, 99, 235);
        right.Controls.Add(_customer, 0, 2);
        var totalCaption = new Label { Text = "TỔNG THANH TOÁN", Dock = DockStyle.Fill, ForeColor = Color.FromArgb(75, 85, 99), TextAlign = ContentAlignment.BottomLeft };
        right.Controls.Add(totalCaption, 0, 3);
        _total.Dock = DockStyle.Fill;
        _total.Font = new Font("Segoe UI Semibold", 25F);
        _total.ForeColor = Color.FromArgb(22, 101, 52);
        right.Controls.Add(_total, 0, 4);
        AddControl(right, 5, "Tiền khách đưa", _cash);
        _change.Dock = DockStyle.Fill;
        right.Controls.Add(_change, 0, 6);
        var checkout = MakeButton("THANH TOÁN (F9)", Color.FromArgb(22, 101, 52));
        checkout.Dock = DockStyle.Fill;
        var clear = MakeButton("HỦY GIỎ HÀNG", Color.FromArgb(220, 38, 38));
        clear.Dock = DockStyle.Fill;
        right.Controls.Add(checkout, 0, 7);
        right.Controls.Add(clear, 0, 8);
        checkout.Click += async (_, _) => await CheckoutAsync();
        clear.Click += (_, _) => ClearCart();
        AcceptButton = checkout;
        root.Controls.Add(left, 0, 0);
        root.Controls.Add(right, 1, 0);
        Controls.Add(root);
    }

    private static void AddControl(TableLayoutPanel table, int row, string caption, Control control)
    {
        var panel = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2 };
        panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 22));
        panel.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        panel.Controls.Add(new Label { Text = caption, Dock = DockStyle.Fill, ForeColor = Color.FromArgb(75, 85, 99) }, 0, 0);
        control.Dock = DockStyle.Fill;
        panel.Controls.Add(control, 0, 1);
        table.Controls.Add(panel, 0, row);
    }

    private static Button MakeButton(string text, Color color)
    {
        var button = new Button
        {
            Text = text, Height = 46, Margin = new Padding(0, 8, 0, 0), FlatStyle = FlatStyle.Flat,
            FlatAppearance = { BorderSize = 0 }, BackColor = color, ForeColor = Color.White,
            Font = new Font("Segoe UI Semibold", 10F), Cursor = Cursors.Hand
        };
        button.FlatAppearance.MouseOverBackColor = Color.FromArgb(Math.Max(0, color.R - 18), Math.Max(0, color.G - 18), Math.Max(0, color.B - 18));
        return button;
    }

    private async Task AddScannedProductAsync()
    {
        var barcode = _barcode.Text.Trim();
        _barcode.Clear();
        if (barcode.Length == 0) return;
        try
        {
            var product = await ApiClientService.Client.GetFromJsonAsync<ProductResponse>($"products/barcode/{Uri.EscapeDataString(barcode)}");
            if (product is null) { MessageBox.Show("Không tìm thấy sản phẩm theo mã vạch.", "Không tìm thấy", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
            AddProductToCart(product.ProductId, product.ProductName, product.Price);
            _barcode.Focus();
        }
        catch (Exception ex) { MessageBox.Show($"Không tra cứu được sản phẩm: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }

    private async Task LoadProductsAsync()
    {
        try
        {
            var products = await ApiClientService.Client.GetFromJsonAsync<List<ProductCatalogItem>>("products") ?? [];
            _productGrid.DataSource = products;
            _catalogStatus.Text = $"Có {products.Count} sản phẩm · Nhấp đúp hoặc chọn dòng rồi bấm Thêm vào giỏ.";
        }
        catch (Exception ex)
        {
            _catalogStatus.Text = "Không tải được danh sách sản phẩm.";
            MessageBox.Show($"Không tải được sản phẩm từ API: {ex.Message}", "Lỗi kết nối", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void AddSelectedProduct()
    {
        if (_productGrid.CurrentRow?.DataBoundItem is not ProductCatalogItem product) return;
        if (product.StockQuantity < 1)
        {
            MessageBox.Show("Sản phẩm đã hết hàng.", "Hết tồn kho", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        AddProductToCart(product.ProductId, product.ProductName, product.Price);
    }

    private void AddProductToCart(int productId, string productName, decimal price)
    {
        var existing = _cart.FirstOrDefault(item => item.ProductId == productId);
        if (existing is null) _cart.Add(new CartItem(productId, productName, price, 1));
        else existing.Quantity++;
        RefreshCart();
    }

    private async Task FindCustomerAsync()
    {
        if (string.IsNullOrWhiteSpace(_phone.Text)) { _customer.Text = "Khách vãng lai"; return; }
        try
        {
            var matches = await ApiClientService.Client.GetFromJsonAsync<List<CustomerResponse>>($"customers/search?keyword={Uri.EscapeDataString(_phone.Text.Trim())}");
            var customer = matches?.FirstOrDefault(item => item.PhoneNumber == _phone.Text.Trim());
            _customer.Text = customer is null ? "Không tìm thấy khách hàng" : $"{customer.CustomerName} · Hạng {customer.MembershipRank} · {customer.RewardPoints} điểm";
        }
        catch (Exception ex) { _customer.Text = "Không tra cứu được khách hàng"; MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }

    private void RefreshCart()
    {
        _grid.Rows.Clear();
        foreach (var item in _cart) _grid.Rows.Add(item.ProductId, item.ProductName, item.UnitPrice.ToString("N0"), item.Quantity, item.Total.ToString("N0"));
        _total.Text = _cart.Sum(item => item.Total).ToString("N0") + " ₫";
        UpdateChange();
    }

    private void UpdateChange()
    {
        var total = _cart.Sum(item => item.Total);
        _change.Text = decimal.TryParse(_cash.Text, out var cash) ? $"Tiền thừa: {Math.Max(0, cash - total):N0} ₫" : "Tiền thừa: 0 ₫";
    }

    private async Task CheckoutAsync()
    {
        var total = _cart.Sum(item => item.Total);
        if (_cart.Count == 0) { MessageBox.Show("Giỏ hàng đang trống."); return; }
        if (!decimal.TryParse(_cash.Text, out var cash) || cash < total) { MessageBox.Show("Tiền khách đưa chưa đủ.", "Kiểm tra thanh toán", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
        await FindCustomerAsync();
        try
        {
            var response = await ApiClientService.Client.PostAsJsonAsync("orders/checkout", new
            {
                CustomerPhone = _phone.Text.Trim(),
                Items = _cart.Select(item => new { item.ProductId, item.Quantity }).ToList()
            });
            if (!response.IsSuccessStatusCode)
            {
                MessageBox.Show(await response.Content.ReadAsStringAsync(), "Không thể thanh toán", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
            var orderId = document.RootElement.GetProperty("orderId").GetInt32();
            var finalTotal = document.RootElement.GetProperty("totalAmount").GetDecimal();
            MessageBox.Show($"Thanh toán thành công.\nMã hóa đơn: {orderId}\nTổng tiền: {finalTotal:N0} ₫\nTiền thừa: {cash - finalTotal:N0} ₫",
                "Hoàn tất", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ClearCart();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Không thể lưu hóa đơn: {ex.Message}", "Lỗi kết nối", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ClearCart() { _cart.Clear(); _phone.Clear(); _cash.Clear(); _customer.Text = "Khách vãng lai"; RefreshCart(); }

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        if (keyData == Keys.F9)
        {
            _ = CheckoutAsync();
            return true;
        }
        return base.ProcessCmdKey(ref msg, keyData);
    }

    private sealed class CartItem(int productId, string productName, decimal unitPrice, int quantity)
    {
        public int ProductId { get; } = productId;
        public string ProductName { get; } = productName;
        public decimal UnitPrice { get; } = unitPrice;
        public int Quantity { get; set; } = quantity;
        public decimal Total => UnitPrice * Quantity;
    }

    public sealed record ProductResponse
    {
        public int ProductId { get; init; }
        public string ProductName { get; init; } = string.Empty;
        public decimal Price { get; init; }
    }

    public sealed record CustomerResponse
    {
        public int CustomerId { get; init; }
        public string CustomerName { get; init; } = string.Empty;
        public string PhoneNumber { get; init; } = string.Empty;
        public string MembershipRank { get; init; } = string.Empty;
        public int RewardPoints { get; init; }
    }

    public sealed record ProductCatalogItem
    {
        public int ProductId { get; init; }
        public string Barcode { get; init; } = string.Empty;
        public string ProductName { get; init; } = string.Empty;
        public decimal Price { get; init; }
        public int StockQuantity { get; init; }
    }
}
