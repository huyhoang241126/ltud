namespace MiniSupermarket.WinForms;

/// <summary>
/// Phần thiết kế giao diện cho Form chính (FormMain) điều hướng tới các chức năng quản lý.
/// </summary>
partial class FormMain
{
    /// <summary>
    /// Biến quản lý tài nguyên giao diện của Form.
    /// </summary>
    private System.ComponentModel.IContainer components = null!;

    // Khai báo các điều khiển (Controls) trên FormMain
    private Label lblTitle = null!;
    private Label lblSubtitle = null!;
    private Label lblApiUrl = null!;
    private Button btnCategoryManagement = null!;
    private Button btnCustomerManagement = null!;

    /// <summary>
    /// Giải phóng tài nguyên đang sử dụng.
    /// </summary>
    /// <param name="disposing">true nếu cần giải phóng cả managed resources.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    /// <summary>
    /// Khởi tạo và bố trí các điều khiển trên FormMain.
    /// </summary>
    private void InitializeComponent()
    {
        lblTitle = new Label();
        lblSubtitle = new Label();
        lblApiUrl = new Label();
        btnCategoryManagement = new Button();
        btnCustomerManagement = new Button();
        SuspendLayout();

        // 
        // lblTitle
        // 
        lblTitle.AutoSize = false;
        lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point);
        lblTitle.ForeColor = Color.FromArgb(25, 118, 210);
        lblTitle.Location = new Point(20, 25);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(480, 40);
        lblTitle.Text = "HỆ THỐNG QUẢN LÝ SIÊU THỊ MINI";
        lblTitle.TextAlign = ContentAlignment.MiddleCenter;

        // 
        // lblSubtitle
        // 
        lblSubtitle.AutoSize = false;
        lblSubtitle.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
        lblSubtitle.ForeColor = Color.DimGray;
        lblSubtitle.Location = new Point(20, 70);
        lblSubtitle.Name = "lblSubtitle";
        lblSubtitle.Size = new Size(480, 25);
        lblSubtitle.Text = "Chọn một phân hệ bên dưới để bắt đầu làm việc";
        lblSubtitle.TextAlign = ContentAlignment.MiddleCenter;

        // 
        // btnCategoryManagement
        // 
        btnCategoryManagement.BackColor = Color.FromArgb(33, 150, 243);
        btnCategoryManagement.FlatStyle = FlatStyle.Flat;
        btnCategoryManagement.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point);
        btnCategoryManagement.ForeColor = Color.White;
        btnCategoryManagement.Location = new Point(60, 120);
        btnCategoryManagement.Name = "btnCategoryManagement";
        btnCategoryManagement.Size = new Size(400, 52);
        btnCategoryManagement.TabIndex = 0;
        btnCategoryManagement.Text = "Quản lý Nhóm hàng (Categories)";
        btnCategoryManagement.UseVisualStyleBackColor = false;
        btnCategoryManagement.Click += btnCategoryManagement_Click;

        // 
        // btnCustomerManagement
        // 
        btnCustomerManagement.BackColor = Color.FromArgb(46, 125, 50);
        btnCustomerManagement.FlatStyle = FlatStyle.Flat;
        btnCustomerManagement.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point);
        btnCustomerManagement.ForeColor = Color.White;
        btnCustomerManagement.Location = new Point(60, 190);
        btnCustomerManagement.Name = "btnCustomerManagement";
        btnCustomerManagement.Size = new Size(400, 52);
        btnCustomerManagement.TabIndex = 1;
        btnCustomerManagement.Text = "Quản lý Khách hàng (Customers)";
        btnCustomerManagement.UseVisualStyleBackColor = false;
        btnCustomerManagement.Click += btnCustomerManagement_Click;

        // 
        // lblApiUrl
        // 
        lblApiUrl.AutoSize = false;
        lblApiUrl.Font = new Font("Segoe UI", 9F, FontStyle.Italic, GraphicsUnit.Point);
        lblApiUrl.ForeColor = Color.Gray;
        lblApiUrl.Location = new Point(20, 265);
        lblApiUrl.Name = "lblApiUrl";
        lblApiUrl.Size = new Size(480, 25);
        lblApiUrl.Text = "Địa chỉ kết nối API: https://localhost:7123/api/";
        lblApiUrl.TextAlign = ContentAlignment.MiddleCenter;

        // 
        // FormMain
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.WhiteSmoke;
        ClientSize = new Size(520, 310);
        Controls.Add(lblTitle);
        Controls.Add(lblSubtitle);
        Controls.Add(btnCategoryManagement);
        Controls.Add(btnCustomerManagement);
        Controls.Add(lblApiUrl);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Name = "FormMain";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Siêu thị Mini - Màn hình chính";
        ResumeLayout(false);
    }
}

