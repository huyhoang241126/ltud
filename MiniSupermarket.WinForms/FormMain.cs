namespace MiniSupermarket.WinForms;

/// <summary>
/// Form chính của ứng dụng, cung cấp nút điều hướng mở Form Quản lý Nhóm hàng và Form Quản lý Khách hàng.
/// </summary>
public partial class FormMain : Form
{
    /// <summary>
    /// Khởi tạo FormMain.
    /// </summary>
    public FormMain()
    {
        InitializeComponent();
    }

    /// <summary>
    /// Sự kiện khi nhấn nút mở Form Quản lý Nhóm hàng.
    /// </summary>
    private void btnCategoryManagement_Click(object? sender, EventArgs e)
    {
        using var formCategory = new FormCategoryManagement();
        formCategory.ShowDialog(this);
    }

    /// <summary>
    /// Sự kiện khi nhấn nút mở Form Quản lý Khách hàng.
    /// </summary>
    private void btnCustomerManagement_Click(object? sender, EventArgs e)
    {
        using var formCustomer = new FormCustomerManagement();
        formCustomer.ShowDialog(this);
    }
}

