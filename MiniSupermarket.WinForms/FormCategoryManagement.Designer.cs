namespace MiniSupermarket.WinForms;

/// <summary>
/// Phần thiết kế giao diện cho Form Quản lý Nhóm hàng (FormCategoryManagement).
/// Được viết hoàn chỉnh bằng code C# thay cho Visual Studio Designer.
/// </summary>
partial class FormCategoryManagement
{
    /// <summary>
    /// Biến quản lý tài nguyên giao diện của Form.
    /// </summary>
    private System.ComponentModel.IContainer components = null!;

    // Khai báo các điều khiển bắt buộc theo yêu cầu đề bài
    private DataGridView dgvCategories = null!;
    private TextBox txtId = null!;
    private TextBox txtCategoryName = null!;
    private TextBox txtDescription = null!;
    private TextBox txtKeyword = null!;
    private Button btnLoad = null!;
    private Button btnAdd = null!;
    private Button btnUpdate = null!;
    private Button btnDelete = null!;
    private Button btnSearch = null!;

    // Các nhãn (Label) và khung nhóm (GroupBox) hỗ trợ bố cục gọn gàng, không chồng lấn
    private Label lblTitle = null!;
    private GroupBox grpInput = null!;
    private Label lblId = null!;
    private Label lblCategoryName = null!;
    private Label lblDescription = null!;
    private GroupBox grpSearch = null!;
    private Label lblKeyword = null!;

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
    /// Khởi tạo và bố trí toàn bộ control trên FormCategoryManagement.
    /// </summary>
    private void InitializeComponent()
    {
        lblTitle = new Label();
        grpInput = new GroupBox();
        lblId = new Label();
        txtId = new TextBox();
        lblCategoryName = new Label();
        txtCategoryName = new TextBox();
        lblDescription = new Label();
        txtDescription = new TextBox();
        btnAdd = new Button();
        btnUpdate = new Button();
        btnDelete = new Button();
        btnLoad = new Button();
        grpSearch = new GroupBox();
        lblKeyword = new Label();
        txtKeyword = new TextBox();
        btnSearch = new Button();
        dgvCategories = new DataGridView();
        grpInput.SuspendLayout();
        grpSearch.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvCategories).BeginInit();
        SuspendLayout();

        // 
        // lblTitle
        // 
        lblTitle.AutoSize = false;
        lblTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold, GraphicsUnit.Point);
        lblTitle.ForeColor = Color.FromArgb(25, 118, 210);
        lblTitle.Location = new Point(20, 12);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(800, 34);
        lblTitle.Text = "QUẢN LÝ NHÓM HÀNG (CATEGORIES)";
        lblTitle.TextAlign = ContentAlignment.MiddleCenter;

        // 
        // grpInput
        // 
        grpInput.Controls.Add(lblId);
        grpInput.Controls.Add(txtId);
        grpInput.Controls.Add(lblCategoryName);
        grpInput.Controls.Add(txtCategoryName);
        grpInput.Controls.Add(lblDescription);
        grpInput.Controls.Add(txtDescription);
        grpInput.Controls.Add(btnAdd);
        grpInput.Controls.Add(btnUpdate);
        grpInput.Controls.Add(btnDelete);
        grpInput.Controls.Add(btnLoad);
        grpInput.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
        grpInput.Location = new Point(20, 52);
        grpInput.Name = "grpInput";
        grpInput.Size = new Size(800, 175);
        grpInput.TabIndex = 0;
        grpInput.TabStop = false;
        grpInput.Text = "Thông tin Nhóm hàng";

        // 
        // lblId
        // 
        lblId.AutoSize = true;
        lblId.Location = new Point(20, 33);
        lblId.Name = "lblId";
        lblId.Size = new Size(105, 17);
        lblId.Text = "Mã nhóm hàng:";

        // 
        // txtId
        // 
        txtId.BackColor = Color.FromArgb(238, 238, 238);
        txtId.Location = new Point(140, 29);
        txtId.Name = "txtId";
        txtId.ReadOnly = true;
        txtId.Size = new Size(150, 24);
        txtId.TabIndex = 0;
        txtId.PlaceholderText = "Tự động tăng";

        // 
        // lblCategoryName
        // 
        lblCategoryName.AutoSize = true;
        lblCategoryName.Location = new Point(320, 33);
        lblCategoryName.Name = "lblCategoryName";
        lblCategoryName.Size = new Size(115, 17);
        lblCategoryName.Text = "Tên nhóm hàng (*):";

        // 
        // txtCategoryName
        // 
        txtCategoryName.Location = new Point(450, 29);
        txtCategoryName.Name = "txtCategoryName";
        txtCategoryName.Size = new Size(325, 24);
        txtCategoryName.TabIndex = 1;
        txtCategoryName.PlaceholderText = "Nhập tên nhóm hàng...";

        // 
        // lblDescription
        // 
        lblDescription.AutoSize = true;
        lblDescription.Location = new Point(20, 75);
        lblDescription.Name = "lblDescription";
        lblDescription.Size = new Size(105, 17);
        lblDescription.Text = "Mô tả chi tiết:";

        // 
        // txtDescription
        // 
        txtDescription.Location = new Point(140, 71);
        txtDescription.Name = "txtDescription";
        txtDescription.Size = new Size(635, 24);
        txtDescription.TabIndex = 2;
        txtDescription.PlaceholderText = "Nhập mô tả nhóm hàng (không bắt buộc)...";

        // 
        // btnAdd
        // 
        btnAdd.BackColor = Color.FromArgb(46, 125, 50);
        btnAdd.FlatStyle = FlatStyle.Flat;
        btnAdd.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
        btnAdd.ForeColor = Color.White;
        btnAdd.Location = new Point(140, 118);
        btnAdd.Name = "btnAdd";
        btnAdd.Size = new Size(140, 38);
        btnAdd.TabIndex = 3;
        btnAdd.Text = "Thêm mới";
        btnAdd.UseVisualStyleBackColor = false;
        btnAdd.Click += btnAdd_Click;

        // 
        // btnUpdate
        // 
        btnUpdate.BackColor = Color.FromArgb(245, 124, 0);
        btnUpdate.FlatStyle = FlatStyle.Flat;
        btnUpdate.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
        btnUpdate.ForeColor = Color.White;
        btnUpdate.Location = new Point(305, 118);
        btnUpdate.Name = "btnUpdate";
        btnUpdate.Size = new Size(140, 38);
        btnUpdate.TabIndex = 4;
        btnUpdate.Text = "Cập nhật";
        btnUpdate.UseVisualStyleBackColor = false;
        btnUpdate.Click += btnUpdate_Click;

        // 
        // btnDelete
        // 
        btnDelete.BackColor = Color.FromArgb(198, 40, 40);
        btnDelete.FlatStyle = FlatStyle.Flat;
        btnDelete.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
        btnDelete.ForeColor = Color.White;
        btnDelete.Location = new Point(470, 118);
        btnDelete.Name = "btnDelete";
        btnDelete.Size = new Size(140, 38);
        btnDelete.TabIndex = 5;
        btnDelete.Text = "Xóa";
        btnDelete.UseVisualStyleBackColor = false;
        btnDelete.Click += btnDelete_Click;

        // 
        // btnLoad
        // 
        btnLoad.BackColor = Color.FromArgb(97, 97, 97);
        btnLoad.FlatStyle = FlatStyle.Flat;
        btnLoad.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
        btnLoad.ForeColor = Color.White;
        btnLoad.Location = new Point(635, 118);
        btnLoad.Name = "btnLoad";
        btnLoad.Size = new Size(140, 38);
        btnLoad.TabIndex = 6;
        btnLoad.Text = "Tải lại / Làm mới";
        btnLoad.UseVisualStyleBackColor = false;
        btnLoad.Click += btnLoad_Click;

        // 
        // grpSearch
        // 
        grpSearch.Controls.Add(lblKeyword);
        grpSearch.Controls.Add(txtKeyword);
        grpSearch.Controls.Add(btnSearch);
        grpSearch.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
        grpSearch.Location = new Point(20, 236);
        grpSearch.Name = "grpSearch";
        grpSearch.Size = new Size(800, 68);
        grpSearch.TabIndex = 1;
        grpSearch.TabStop = false;
        grpSearch.Text = "Tìm kiếm Nhóm hàng";

        // 
        // lblKeyword
        // 
        lblKeyword.AutoSize = true;
        lblKeyword.Location = new Point(20, 30);
        lblKeyword.Name = "lblKeyword";
        lblKeyword.Size = new Size(115, 17);
        lblKeyword.Text = "Từ khóa tên nhóm:";

        // 
        // txtKeyword
        // 
        txtKeyword.Location = new Point(140, 26);
        txtKeyword.Name = "txtKeyword";
        txtKeyword.Size = new Size(470, 24);
        txtKeyword.TabIndex = 0;
        txtKeyword.PlaceholderText = "Nhập tên nhóm hàng cần tìm (để trống để tải toàn bộ)...";

        // 
        // btnSearch
        // 
        btnSearch.BackColor = Color.FromArgb(25, 118, 210);
        btnSearch.FlatStyle = FlatStyle.Flat;
        btnSearch.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
        btnSearch.ForeColor = Color.White;
        btnSearch.Location = new Point(635, 20);
        btnSearch.Name = "btnSearch";
        btnSearch.Size = new Size(140, 36);
        btnSearch.TabIndex = 1;
        btnSearch.Text = "Tìm kiếm";
        btnSearch.UseVisualStyleBackColor = false;
        btnSearch.Click += btnSearch_Click;

        // 
        // dgvCategories
        // 
        dgvCategories.AllowUserToAddRows = false;
        dgvCategories.AllowUserToDeleteRows = false;
        dgvCategories.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvCategories.BackgroundColor = Color.White;
        dgvCategories.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvCategories.Location = new Point(20, 316);
        dgvCategories.MultiSelect = false;
        dgvCategories.Name = "dgvCategories";
        dgvCategories.ReadOnly = true;
        dgvCategories.RowHeadersVisible = false;
        dgvCategories.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvCategories.Size = new Size(800, 245);
        dgvCategories.TabIndex = 2;
        dgvCategories.CellClick += dgvCategories_CellClick;

        // 
        // FormCategoryManagement
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.WhiteSmoke;
        ClientSize = new Size(840, 580);
        Controls.Add(lblTitle);
        Controls.Add(grpInput);
        Controls.Add(grpSearch);
        Controls.Add(dgvCategories);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Name = "FormCategoryManagement";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Quản lý Nhóm hàng - Siêu thị Mini";
        Load += FormCategoryManagement_Load;
        grpInput.ResumeLayout(false);
        grpInput.PerformLayout();
        grpSearch.ResumeLayout(false);
        grpSearch.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvCategories).EndInit();
        ResumeLayout(false);
    }
}

