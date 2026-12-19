using System.Net.Http.Json;

namespace MiniSupermarket.WinForms;

public sealed class FormProductManagement : Form
{
    private readonly DataGridView _grid = new();
    private readonly TextBox _id = new() { ReadOnly = true };
    private readonly TextBox _barcode = new();
    private readonly TextBox _name = new();
    private readonly NumericUpDown _price = new() { Maximum = 999999999, DecimalPlaces = 0, ThousandsSeparator = true };
    private readonly NumericUpDown _stock = new() { Maximum = 10000000 };
    private readonly ComboBox _category = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly ComboBox _categoryFilter = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly TextBox _barcodeFilter = new() { PlaceholderText = "Tìm theo mã vạch..." };
    private List<ProductDto> _products = [];
    private List<CategoryDto> _categories = [];

    public FormProductManagement()
    {
        Text = "Quản lý sản phẩm";
        BackColor = Color.FromArgb(244, 245, 247);
        Padding = new Padding(12);
        BuildUi();
        Load += async (_, _) => { await LoadCategoriesAsync(); await LoadProductsAsync(); };
        _grid.SelectionChanged += (_, _) => CopySelectedProduct();
    }

    private void BuildUi()
    {
        var root = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 2 };
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 68));
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 54));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var search = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false, Padding = new Padding(0, 4, 0, 0) };
        _barcodeFilter.Width = 210;
        _categoryFilter.Width = 190;
        var searchButton = MakeButton("Tìm kiếm", Color.FromArgb(37, 99, 235));
        var reloadButton = MakeButton("Tải lại", Color.FromArgb(100, 116, 139));
        search.Controls.AddRange([_barcodeFilter, _categoryFilter, searchButton, reloadButton]);
        searchButton.Click += async (_, _) => await LoadProductsAsync();
        reloadButton.Click += async (_, _) => { _barcodeFilter.Clear(); _categoryFilter.SelectedIndex = 0; await LoadProductsAsync(); };

        _grid.Dock = DockStyle.Fill;
        _grid.ReadOnly = true;
        _grid.AllowUserToAddRows = false;
        _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _grid.MultiSelect = false;
        _grid.BackgroundColor = Color.White;
        _grid.AutoGenerateColumns = false;
        _grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ProductId", HeaderText = "Mã", FillWeight = 38 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Barcode", HeaderText = "Mã vạch", FillWeight = 90 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ProductName", HeaderText = "Tên sản phẩm", FillWeight = 130 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Price", HeaderText = "Đơn giá", FillWeight = 75, DefaultCellStyle = new DataGridViewCellStyle { Format = "N0" } });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "StockQuantity", HeaderText = "Tồn", FillWeight = 45 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "CategoryName", HeaderText = "Nhóm hàng", FillWeight = 85 });
        WinFormsTheme.StyleGrid(_grid);

        var editor = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 13, Padding = new Padding(14, 0, 0, 0) };
        editor.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        editor.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
        var heading = new Label { Text = "Thông tin sản phẩm", Dock = DockStyle.Fill, Font = new Font("Segoe UI Semibold", 14F), TextAlign = ContentAlignment.MiddleLeft };
        editor.Controls.Add(heading, 0, 0);
        AddField(editor, 1, "Mã sản phẩm", _id);
        AddField(editor, 2, "Mã vạch", _barcode);
        AddField(editor, 3, "Tên sản phẩm", _name);
        AddField(editor, 4, "Đơn giá (₫)", _price);
        AddField(editor, 5, "Số lượng tồn", _stock);
        AddField(editor, 6, "Nhóm hàng", _category);
        var actions = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = true };
        var add = MakeButton("Thêm", Color.FromArgb(22, 163, 74));
        var update = MakeButton("Cập nhật", Color.FromArgb(217, 119, 6));
        var delete = MakeButton("Xóa", Color.FromArgb(220, 38, 38));
        var clear = MakeButton("Làm mới", Color.FromArgb(100, 116, 139));
        actions.Controls.AddRange([add, update, delete, clear]);
        editor.Controls.Add(actions, 0, 7);
        add.Click += async (_, _) => await SaveProductAsync(false);
        update.Click += async (_, _) => await SaveProductAsync(true);
        delete.Click += async (_, _) => await DeleteProductAsync();
        clear.Click += (_, _) => ClearEditor();
        root.Controls.Add(search, 0, 0);
        root.SetColumnSpan(search, 2);
        root.Controls.Add(_grid, 0, 1);
        root.Controls.Add(editor, 1, 1);
        Controls.Add(root);
    }

    private static void AddField(TableLayoutPanel layout, int row, string caption, Control control)
    {
        var panel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 2, 8, 2) };
        var label = new Label { Text = caption, Dock = DockStyle.Top, Height = 21, ForeColor = Color.FromArgb(75, 85, 99) };
        control.Dock = DockStyle.Top;
        control.Height = 31;
        panel.Controls.Add(control);
        panel.Controls.Add(label);
        layout.Controls.Add(panel, 0, row);
    }

    private static Button MakeButton(string text, Color color)
    {
        var button = new Button
        {
            Text = text, Width = 96, Height = 36, Margin = new Padding(3), FlatStyle = FlatStyle.Flat,
            FlatAppearance = { BorderSize = 0 }, BackColor = color, ForeColor = Color.White, Cursor = Cursors.Hand
        };
        button.FlatAppearance.MouseOverBackColor = Color.FromArgb(Math.Max(0, color.R - 18), Math.Max(0, color.G - 18), Math.Max(0, color.B - 18));
        return button;
    }

    private async Task LoadCategoriesAsync()
    {
        try
        {
            _categories = await ApiClientService.Client.GetFromJsonAsync<List<CategoryDto>>("categories") ?? [];
            _category.DataSource = _categories.ToList();
            _category.DisplayMember = "CategoryName";
            _category.ValueMember = "CategoryId";
            _categoryFilter.Items.Clear();
            _categoryFilter.Items.Add("Tất cả nhóm hàng");
            _categoryFilter.Items.AddRange(_categories.Cast<object>().ToArray());
            _categoryFilter.DisplayMember = "CategoryName";
            _categoryFilter.SelectedIndex = 0;
        }
        catch (Exception ex) { ShowError("Không tải được nhóm hàng", ex); }
    }

    private async Task LoadProductsAsync()
    {
        try
        {
            var query = new List<string>();
            if (!string.IsNullOrWhiteSpace(_barcodeFilter.Text))
                query.Add("barcode=" + Uri.EscapeDataString(_barcodeFilter.Text.Trim()));
            if (_categoryFilter.SelectedItem is CategoryDto category)
                query.Add("categoryId=" + category.CategoryId);
            var suffix = query.Count == 0 ? string.Empty : "?" + string.Join("&", query);
            _products = await ApiClientService.Client.GetFromJsonAsync<List<ProductDto>>("products" + suffix) ?? [];
            _grid.DataSource = _products.Select(product => product with { CategoryName = product.Category?.CategoryName ?? "" }).ToList();
        }
        catch (Exception ex) { ShowError("Không tải được sản phẩm", ex); }
    }

    private void CopySelectedProduct()
    {
        if (_grid.CurrentRow?.DataBoundItem is not ProductDto product) return;
        _id.Text = product.ProductId.ToString();
        _barcode.Text = product.Barcode;
        _name.Text = product.ProductName;
        _price.Value = Math.Min(_price.Maximum, product.Price);
        _stock.Value = Math.Clamp(product.StockQuantity, (int)_stock.Minimum, (int)_stock.Maximum);
        _category.SelectedValue = product.CategoryId;
    }

    private async Task SaveProductAsync(bool update)
    {
        if (string.IsNullOrWhiteSpace(_barcode.Text) || string.IsNullOrWhiteSpace(_name.Text) || _category.SelectedValue is null)
        {
            MessageBox.Show("Nhập mã vạch, tên và chọn nhóm hàng.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        var item = new ProductDto
        {
            ProductId = int.TryParse(_id.Text, out var id) ? id : 0,
            Barcode = _barcode.Text.Trim(), ProductName = _name.Text.Trim(), Price = _price.Value,
            StockQuantity = (int)_stock.Value, CategoryId = Convert.ToInt32(_category.SelectedValue)
        };
        try
        {
            var response = update
                ? await ApiClientService.Client.PutAsJsonAsync($"products/{item.ProductId}", item)
                : await ApiClientService.Client.PostAsJsonAsync("products", item);
            if (!response.IsSuccessStatusCode) { await ShowResponseErrorAsync(response); return; }
            await LoadProductsAsync();
            ClearEditor();
        }
        catch (Exception ex) { ShowError("Không lưu được sản phẩm", ex); }
    }

    private async Task DeleteProductAsync()
    {
        if (!int.TryParse(_id.Text, out var id)) { MessageBox.Show("Chọn sản phẩm cần xóa."); return; }
        if (MessageBox.Show("Xóa sản phẩm đang chọn?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
        try
        {
            var response = await ApiClientService.Client.DeleteAsync($"products/{id}");
            if (!response.IsSuccessStatusCode) { await ShowResponseErrorAsync(response); return; }
            await LoadProductsAsync();
            ClearEditor();
        }
        catch (Exception ex) { ShowError("Không xóa được sản phẩm", ex); }
    }

    private void ClearEditor() { _id.Clear(); _barcode.Clear(); _name.Clear(); _price.Value = 0; _stock.Value = 0; _grid.ClearSelection(); }

    private static async Task ShowResponseErrorAsync(HttpResponseMessage response) =>
        MessageBox.Show(await response.Content.ReadAsStringAsync(), "API báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);

    private static void ShowError(string title, Exception ex) =>
        MessageBox.Show($"{title}: {ex.Message}", "Lỗi kết nối", MessageBoxButtons.OK, MessageBoxIcon.Error);

    public sealed record ProductDto
    {
        public int ProductId { get; init; }
        public string Barcode { get; init; } = string.Empty;
        public string ProductName { get; init; } = string.Empty;
        public decimal Price { get; init; }
        public int StockQuantity { get; init; }
        public int CategoryId { get; init; }
        public ProductCategoryDto? Category { get; init; }
        public string CategoryName { get; init; } = string.Empty;
    }

    public sealed record ProductCategoryDto { public string CategoryName { get; init; } = string.Empty; }
}
