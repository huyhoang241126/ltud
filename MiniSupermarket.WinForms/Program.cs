namespace MiniSupermarket.WinForms
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new FormCategoryManagement());
            // Đổi sang dòng dưới khi cần chạy nghiệm thu Form Quản lý Khách hàng:
            // Application.Run(new FormCustomerManagement());
        }
    }
}
