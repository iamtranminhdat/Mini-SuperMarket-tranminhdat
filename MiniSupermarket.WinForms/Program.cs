namespace MiniSupermarket.WinForms
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            // Mở form khách hàng, rồi chạy form nhóm hàng làm form chính
            new FormCustomerManagement().Show();
            Application.Run(new FormCategoryManagement());
        }
    }
}