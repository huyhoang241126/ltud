namespace MiniSupermarket.WinForms;

/// <summary>
/// Phần thiết kế giao diện cho Form Quản lý Khách hàng (FormCustomerManagement).
/// Được viết hoàn chỉnh bằng code C# thay cho Visual Studio Designer.
/// </summary>
partial class FormCustomerManagement
{
    /// <summary>
    /// Biến quản lý tài nguyên giao diện của Form.
    /// </summary>
    private System.ComponentModel.IContainer components = null!;

    // Khai báo các điều khiển bắt buộc theo đúng yêu cầu đề bài
    private DataGridView dgvCustomers = null!;
    private TextBox txtCustomerId = null!;
    private TextBox txtCustomerName = null!;
    private TextBox txtPhoneNumber = null!;
    private TextBox txtAddress = null!;
    private TextBox txtRewardPoints = null!;
    private TextBox txtKeyword = null!;
    private ComboBox cboMembershipRank = null!;
    private Button btnLoad = null!;
    private Button btnAdd = null!;
    private Button btnUpdate = null!;
    private Button btnDelete = null!;
    private Button btnSearch = null!;

    // Các nhãn (Label) và khung nhóm (GroupBox) hỗ trợ bố cục gọn gàng, không chồng lấn
    private Label lblTitle = null!;
    private GroupBox grpInput = null!;
    private Label lblCustomerId = null!;
    private Label lblCustomerName = null!;
    private Label lblPhoneNumber = null!;
    private Label lblAddress = null!;
    private Label lblRewardPoints = null!;
    private Label lblMembershipRank = null!;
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
    /// Khởi tạo và bố trí toàn bộ control trên FormCustomerManagement.
    /// </summary>
    private void InitializeComponent()
    {
        lblTitle = new Label();
        grpInput = new GroupBox();
        lblCustomerId = new Label();
        txtCustomerId = new TextBox();
        lblCustomerName = new Label();
        txtCustomerName = new TextBox();
        lblPhoneNumber = new Label();
        txtPhoneNumber = new TextBox();
        lblAddress = new Label();
        txtAddress = new TextBox();
        lblRewardPoints = new Label();
        txtRewardPoints = new TextBox();
        lblMembershipRank = new Label();
        cboMembershipRank = new ComboBox();
        btnAdd = new Button();
        btnUpdate = new Button();
        btnDelete = new Button();
        btnLoad = new Button();
        grpSearch = new GroupBox();
        lblKeyword = new Label();
        txtKeyword = new TextBox();
        btnSearch = new Button();
        dgvCustomers = new DataGridView();
        grpInput.SuspendLayout();
        grpSearch.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvCustomers).BeginInit();
        SuspendLayout();

        // 
        // lblTitle
        // 
        lblTitle.AutoSize = false;
        lblTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold, GraphicsUnit.Point);
        lblTitle.ForeColor = Color.FromArgb(46, 125, 50);
        lblTitle.Location = new Point(20, 12);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(880, 34);
        lblTitle.Text = "QUẢN LÝ KHÁCH HÀNG THÂN THIẾT (CUSTOMERS)";
        lblTitle.TextAlign = ContentAlignment.MiddleCenter;

        // 
        // grpInput
        // 
        grpInput.Controls.Add(lblCustomerId);
        grpInput.Controls.Add(txtCustomerId);
        grpInput.Controls.Add(lblCustomerName);
        grpInput.Controls.Add(txtCustomerName);
        grpInput.Controls.Add(lblPhoneNumber);
        grpInput.Controls.Add(txtPhoneNumber);
        grpInput.Controls.Add(lblAddress);
        grpInput.Controls.Add(txtAddress);
        grpInput.Controls.Add(lblRewardPoints);
        grpInput.Controls.Add(txtRewardPoints);
        grpInput.Controls.Add(lblMembershipRank);
        grpInput.Controls.Add(cboMembershipRank);
        grpInput.Controls.Add(btnAdd);
        grpInput.Controls.Add(btnUpdate);
        grpInput.Controls.Add(btnDelete);
        grpInput.Controls.Add(btnLoad);
        grpInput.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
        grpInput.Location = new Point(20, 52);
        grpInput.Name = "grpInput";
        grpInput.Size = new Size(880, 215);
        grpInput.TabIndex = 0;
        grpInput.TabStop = false;
        grpInput.Text = "Thông tin Khách hàng";

        // 
        // lblCustomerId
        // 
        lblCustomerId.AutoSize = true;
        lblCustomerId.Location = new Point(20, 33);
        lblCustomerId.Name = "lblCustomerId";
        lblCustomerId.Size = new Size(105, 17);
        lblCustomerId.Text = "Mã khách hàng:";

        // 
        // txtCustomerId
        // 
        txtCustomerId.BackColor = Color.FromArgb(238, 238, 238);
        txtCustomerId.Location = new Point(135, 29);
        txtCustomerId.Name = "txtCustomerId";
        txtCustomerId.ReadOnly = true;
        txtCustomerId.Size = new Size(140, 24);
        txtCustomerId.TabIndex = 0;
        txtCustomerId.PlaceholderText = "Tự động tăng";

        // 
        // lblCustomerName
        // 
        lblCustomerName.AutoSize = true;
        lblCustomerName.Location = new Point(295, 33);
        lblCustomerName.Name = "lblCustomerName";
        lblCustomerName.Size = new Size(105, 17);
        lblCustomerName.Text = "Tên khách hàng (*):";

        // 
        // txtCustomerName
        // 
        txtCustomerName.Location = new Point(425, 29);
        txtCustomerName.Name = "txtCustomerName";
        txtCustomerName.Size = new Size(430, 24);
        txtCustomerName.TabIndex = 1;
        txtCustomerName.PlaceholderText = "Nhập họ và tên khách hàng...";

        // 
        // lblPhoneNumber
        // 
        lblPhoneNumber.AutoSize = true;
        lblPhoneNumber.Location = new Point(20, 73);
        lblPhoneNumber.Name = "lblPhoneNumber";
        lblPhoneNumber.Size = new Size(110, 17);
        lblPhoneNumber.Text = "Số điện thoại (*):";

        // 
        // txtPhoneNumber
        // 
        txtPhoneNumber.Location = new Point(135, 69);
        txtPhoneNumber.Name = "txtPhoneNumber";
        txtPhoneNumber.Size = new Size(180, 24);
        txtPhoneNumber.TabIndex = 2;
        txtPhoneNumber.PlaceholderText = "VD: 0901234567";

        // 
        // lblRewardPoints
        // 
        lblRewardPoints.AutoSize = true;
        lblRewardPoints.Location = new Point(335, 73);
        lblRewardPoints.Name = "lblRewardPoints";
        lblRewardPoints.Size = new Size(90, 17);
        lblRewardPoints.Text = "Điểm tích lũy:";

        // 
        // txtRewardPoints
        // 
        txtRewardPoints.Location = new Point(425, 69);
        txtRewardPoints.Name = "txtRewardPoints";
        txtRewardPoints.Size = new Size(130, 24);
        txtRewardPoints.TabIndex = 3;
        txtRewardPoints.Text = "0";

        // 
        // lblMembershipRank
        // 
        lblMembershipRank.AutoSize = true;
        lblMembershipRank.Location = new Point(575, 73);
        lblMembershipRank.Name = "lblMembershipRank";
        lblMembershipRank.Size = new Size(110, 17);
        lblMembershipRank.Text = "Hạng thành viên:";

        // 
        // cboMembershipRank
        // 
        cboMembershipRank.DropDownStyle = ComboBoxStyle.DropDownList;
        cboMembershipRank.FormattingEnabled = true;
        cboMembershipRank.Items.AddRange(new object[] { "Chuẩn", "Bạc", "Vàng", "Bạch Kim" });
        cboMembershipRank.Location = new Point(695, 69);
        cboMembershipRank.Name = "cboMembershipRank";
        cboMembershipRank.Size = new Size(160, 24);
        cboMembershipRank.TabIndex = 4;

        // 
        // lblAddress
        // 
        lblAddress.AutoSize = true;
        lblAddress.Location = new Point(20, 113);
        lblAddress.Name = "lblAddress";
        lblAddress.Size = new Size(100, 17);
        lblAddress.Text = "Địa chỉ liên hệ:";

        // 
        // txtAddress
        // 
        txtAddress.Location = new Point(135, 109);
        txtAddress.Name = "txtAddress";
        txtAddress.Size = new Size(720, 24);
        txtAddress.TabIndex = 5;
        txtAddress.PlaceholderText = "Nhập địa chỉ khách hàng (không bắt buộc)...";

        // 
        // btnAdd
        // 
        btnAdd.BackColor = Color.FromArgb(46, 125, 50);
        btnAdd.FlatStyle = FlatStyle.Flat;
        btnAdd.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
        btnAdd.ForeColor = Color.White;
        btnAdd.Location = new Point(135, 155);
        btnAdd.Name = "btnAdd";
        btnAdd.Size = new Size(160, 40);
        btnAdd.TabIndex = 6;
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
        btnUpdate.Location = new Point(320, 155);
        btnUpdate.Name = "btnUpdate";
        btnUpdate.Size = new Size(160, 40);
        btnUpdate.TabIndex = 7;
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
        btnDelete.Location = new Point(505, 155);
        btnDelete.Name = "btnDelete";
        btnDelete.Size = new Size(160, 40);
        btnDelete.TabIndex = 8;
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
        btnLoad.Location = new Point(695, 155);
        btnLoad.Name = "btnLoad";
        btnLoad.Size = new Size(160, 40);
        btnLoad.TabIndex = 9;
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
        grpSearch.Location = new Point(20, 276);
        grpSearch.Name = "grpSearch";
        grpSearch.Size = new Size(880, 68);
        grpSearch.TabIndex = 1;
        grpSearch.TabStop = false;
        grpSearch.Text = "Tìm kiếm Khách hàng (theo Họ tên hoặc Số điện thoại)";

        // 
        // lblKeyword
        // 
        lblKeyword.AutoSize = true;
        lblKeyword.Location = new Point(20, 30);
        lblKeyword.Name = "lblKeyword";
        lblKeyword.Size = new Size(110, 17);
        lblKeyword.Text = "Từ khóa tìm kiếm:";

        // 
        // txtKeyword
        // 
        txtKeyword.Location = new Point(135, 26);
        txtKeyword.Name = "txtKeyword";
        txtKeyword.Size = new Size(540, 24);
        txtKeyword.TabIndex = 0;
        txtKeyword.PlaceholderText = "Nhập tên hoặc số điện thoại khách hàng (để trống để tải toàn bộ)...";

        // 
        // btnSearch
        // 
        btnSearch.BackColor = Color.FromArgb(25, 118, 210);
        btnSearch.FlatStyle = FlatStyle.Flat;
        btnSearch.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
        btnSearch.ForeColor = Color.White;
        btnSearch.Location = new Point(695, 20);
        btnSearch.Name = "btnSearch";
        btnSearch.Size = new Size(160, 36);
        btnSearch.TabIndex = 1;
        btnSearch.Text = "Tìm kiếm";
        btnSearch.UseVisualStyleBackColor = false;
        btnSearch.Click += btnSearch_Click;

        // 
        // dgvCustomers
        // 
        dgvCustomers.AllowUserToAddRows = false;
        dgvCustomers.AllowUserToDeleteRows = false;
        dgvCustomers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvCustomers.BackgroundColor = Color.White;
        dgvCustomers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvCustomers.Location = new Point(20, 356);
        dgvCustomers.MultiSelect = false;
        dgvCustomers.Name = "dgvCustomers";
        dgvCustomers.ReadOnly = true;
        dgvCustomers.RowHeadersVisible = false;
        dgvCustomers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvCustomers.Size = new Size(880, 255);
        dgvCustomers.TabIndex = 2;
        dgvCustomers.CellClick += dgvCustomers_CellClick;

        // 
        // FormCustomerManagement
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.WhiteSmoke;
        ClientSize = new Size(920, 630);
        Controls.Add(lblTitle);
        Controls.Add(grpInput);
        Controls.Add(grpSearch);
        Controls.Add(dgvCustomers);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Name = "FormCustomerManagement";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Quản lý Khách hàng - Siêu thị Mini";
        Load += FormCustomerManagement_Load;
        grpInput.ResumeLayout(false);
        grpInput.PerformLayout();
        grpSearch.ResumeLayout(false);
        grpSearch.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvCustomers).EndInit();
        ResumeLayout(false);
    }
}

