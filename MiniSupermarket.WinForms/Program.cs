namespace MiniSupermarket.WinForms;

/// <summary>
/// Lớp khởi chạy chính của ứng dụng Windows Forms Quản lý Siêu thị Mini.
/// </summary>
internal static class Program
{
    /// <summary>
    /// Điểm bắt đầu chính (Main Entry Point) của ứng dụng.
    /// </summary>
    [STAThread]
    private static void Main()
    {
        // Khởi tạo cấu hình mặc định cho ứng dụng WinForms (.NET 8)
        ApplicationConfiguration.Initialize();

        // Chạy FormMain làm màn hình khởi động chính
        Application.Run(new FormMain());
    }
}

