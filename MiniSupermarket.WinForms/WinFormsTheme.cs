namespace MiniSupermarket.WinForms;

internal static class WinFormsTheme
{
    public static readonly Color Ink = Color.FromArgb(15, 23, 42);
    public static readonly Color Muted = Color.FromArgb(100, 116, 139);
    public static readonly Color Border = Color.FromArgb(226, 232, 240);
    public static readonly Color Green = Color.FromArgb(22, 128, 91);
    public static readonly Color Canvas = Color.FromArgb(247, 249, 252);

    public static void StyleGrid(DataGridView grid)
    {
        grid.EnableHeadersVisualStyles = false;
        grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        grid.ColumnHeadersHeight = 42;
        grid.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = Color.FromArgb(25, 45, 62),
            ForeColor = Color.White,
            Font = new Font("Segoe UI Semibold", 9.5F),
            SelectionBackColor = Color.FromArgb(25, 45, 62),
            SelectionForeColor = Color.White,
            Padding = new Padding(7, 0, 0, 0)
        };
        grid.DefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = Color.White,
            ForeColor = Ink,
            Font = new Font("Segoe UI", 9.5F),
            SelectionBackColor = Color.FromArgb(220, 245, 235),
            SelectionForeColor = Ink,
            Padding = new Padding(7, 0, 0, 0)
        };
        grid.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle { BackColor = Color.FromArgb(247, 250, 249) };
        grid.GridColor = Border;
        grid.BorderStyle = BorderStyle.None;
        grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        grid.RowHeadersVisible = false;
        grid.RowTemplate.Height = 36;
    }
}
