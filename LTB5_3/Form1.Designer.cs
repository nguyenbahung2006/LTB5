namespace LTB5_3;

partial class Form1
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        lblTieuDe = new Label();
        lblHoTen = new Label();
        txtHoTen = new TextBox();
        lblDiem = new Label();
        txtDiem = new TextBox();
        btnThem = new Button();
        btnSua = new Button();
        btnXoa = new Button();
        btnTaiLai = new Button();
        btnLocDat = new Button();
        dgvSinhVien = new DataGridView();
        lblTrangThai = new Label();
        ((System.ComponentModel.ISupportInitialize)dgvSinhVien).BeginInit();
        SuspendLayout();
        // 
        // lblTieuDe
        // 
        lblTieuDe.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblTieuDe.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        lblTieuDe.Location = new Point(20, 14);
        lblTieuDe.Name = "lblTieuDe";
        lblTieuDe.Size = new Size(680, 32);
        lblTieuDe.TabIndex = 0;
        lblTieuDe.Text = "QUẢN LÝ SINH VIÊN";
        lblTieuDe.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // lblHoTen
        // 
        lblHoTen.AutoSize = true;
        lblHoTen.Location = new Point(24, 62);
        lblHoTen.Name = "lblHoTen";
        lblHoTen.Size = new Size(46, 15);
        lblHoTen.TabIndex = 1;
        lblHoTen.Text = "Họ tên:";
        // 
        // txtHoTen
        // 
        txtHoTen.Location = new Point(80, 59);
        txtHoTen.Name = "txtHoTen";
        txtHoTen.Size = new Size(340, 23);
        txtHoTen.TabIndex = 2;
        // 
        // lblDiem
        // 
        lblDiem.AutoSize = true;
        lblDiem.Location = new Point(445, 62);
        lblDiem.Name = "lblDiem";
        lblDiem.Size = new Size(39, 15);
        lblDiem.TabIndex = 3;
        lblDiem.Text = "Điểm:";
        // 
        // txtDiem
        // 
        txtDiem.Location = new Point(494, 59);
        txtDiem.Name = "txtDiem";
        txtDiem.Size = new Size(202, 23);
        txtDiem.TabIndex = 4;
        // 
        // btnThem
        // 
        btnThem.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnThem.Location = new Point(24, 96);
        btnThem.Name = "btnThem";
        btnThem.Size = new Size(100, 32);
        btnThem.TabIndex = 5;
        btnThem.Text = "+ Thêm";
        btnThem.UseVisualStyleBackColor = true;
        btnThem.Click += btnThem_Click;
        // 
        // btnSua
        // 
        btnSua.Location = new Point(136, 96);
        btnSua.Name = "btnSua";
        btnSua.Size = new Size(100, 32);
        btnSua.TabIndex = 6;
        btnSua.Text = "Sửa";
        btnSua.UseVisualStyleBackColor = true;
        btnSua.Click += btnSua_Click;
        // 
        // btnXoa
        // 
        btnXoa.Location = new Point(248, 96);
        btnXoa.Name = "btnXoa";
        btnXoa.Size = new Size(100, 32);
        btnXoa.TabIndex = 7;
        btnXoa.Text = "Xóa";
        btnXoa.UseVisualStyleBackColor = true;
        btnXoa.Click += btnXoa_Click;
        // 
        // btnTaiLai
        // 
        btnTaiLai.Location = new Point(360, 96);
        btnTaiLai.Name = "btnTaiLai";
        btnTaiLai.Size = new Size(156, 32);
        btnTaiLai.TabIndex = 8;
        btnTaiLai.Text = "Tải lại danh sách";
        btnTaiLai.UseVisualStyleBackColor = true;
        btnTaiLai.Click += btnTaiLai_Click;
        // 
        // btnLocDat
        // 
        btnLocDat.Location = new Point(528, 96);
        btnLocDat.Name = "btnLocDat";
        btnLocDat.Size = new Size(168, 32);
        btnLocDat.TabIndex = 9;
        btnLocDat.Text = "Lọc SV đạt (LINQ)";
        btnLocDat.UseVisualStyleBackColor = true;
        btnLocDat.Click += btnLocDat_Click;
        // 
        // dgvSinhVien
        // 
        dgvSinhVien.AllowUserToAddRows = false;
        dgvSinhVien.AllowUserToDeleteRows = false;
        dgvSinhVien.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvSinhVien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvSinhVien.BackgroundColor = SystemColors.Window;
        dgvSinhVien.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvSinhVien.Location = new Point(24, 142);
        dgvSinhVien.MultiSelect = false;
        dgvSinhVien.Name = "dgvSinhVien";
        dgvSinhVien.ReadOnly = true;
        dgvSinhVien.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvSinhVien.Size = new Size(672, 265);
        dgvSinhVien.TabIndex = 10;
        dgvSinhVien.SelectionChanged += dgvSinhVien_SelectionChanged;
        // 
        // lblTrangThai
        // 
        lblTrangThai.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        lblTrangThai.Font = new Font("Segoe UI", 9.5F, FontStyle.Italic);
        lblTrangThai.ForeColor = Color.DimGray;
        lblTrangThai.Location = new Point(24, 418);
        lblTrangThai.Name = "lblTrangThai";
        lblTrangThai.Size = new Size(672, 24);
        lblTrangThai.TabIndex = 11;
        lblTrangThai.Text = "Sẵn sàng.";
        lblTrangThai.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // Form1
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(720, 456);
        Controls.Add(lblTrangThai);
        Controls.Add(dgvSinhVien);
        Controls.Add(btnLocDat);
        Controls.Add(btnTaiLai);
        Controls.Add(btnXoa);
        Controls.Add(btnSua);
        Controls.Add(btnThem);
        Controls.Add(txtDiem);
        Controls.Add(lblDiem);
        Controls.Add(txtHoTen);
        Controls.Add(lblHoTen);
        Controls.Add(lblTieuDe);
        MinimumSize = new Size(736, 420);
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Quản lý Sinh viên - EF Core CRUD";
        Load += Form1_Load;
        ((System.ComponentModel.ISupportInitialize)dgvSinhVien).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label lblTieuDe = null!;
    private Label lblHoTen = null!;
    private TextBox txtHoTen = null!;
    private Label lblDiem = null!;
    private TextBox txtDiem = null!;
    private Button btnThem = null!;
    private Button btnSua = null!;
    private Button btnXoa = null!;
    private Button btnTaiLai = null!;
    private Button btnLocDat = null!;
    private DataGridView dgvSinhVien = null!;
    private Label lblTrangThai = null!;
}
