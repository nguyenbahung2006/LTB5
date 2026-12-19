namespace LTB5_1;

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
        lblHuongDan = new Label();
        btnDongBo = new Button();
        btnBatDongBo = new Button();
        lblTrangThai = new Label();
        btnClickThu = new Button();
        lblSoLanClick = new Label();
        SuspendLayout();
        // 
        // lblTieuDe
        // 
        lblTieuDe.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
        lblTieuDe.Location = new Point(24, 18);
        lblTieuDe.Name = "lblTieuDe";
        lblTieuDe.Size = new Size(452, 34);
        lblTieuDe.TabIndex = 0;
        lblTieuDe.Text = "DEMO: ĐỒNG BỘ vs BẤT ĐỒNG BỘ";
        lblTieuDe.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // lblHuongDan
        // 
        lblHuongDan.Font = new Font("Segoe UI", 9.5F, FontStyle.Italic);
        lblHuongDan.ForeColor = Color.DimGray;
        lblHuongDan.Location = new Point(24, 56);
        lblHuongDan.Name = "lblHuongDan";
        lblHuongDan.Size = new Size(452, 48);
        lblHuongDan.TabIndex = 1;
        lblHuongDan.Text = "Bấm 1 trong 2 nút bên dưới (mỗi nút chờ 3 giây), rồi NGAY LẬP TỨC thử bấm nút 'Click thử' nhiều lần để xem Form có phản hồi không.";
        lblHuongDan.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // btnDongBo
        // 
        btnDongBo.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnDongBo.Location = new Point(24, 118);
        btnDongBo.Name = "btnDongBo";
        btnDongBo.Size = new Size(216, 38);
        btnDongBo.TabIndex = 2;
        btnDongBo.Text = "Tải dữ liệu (Đồng bộ)";
        btnDongBo.UseVisualStyleBackColor = true;
        btnDongBo.Click += btnDongBo_Click;
        // 
        // btnBatDongBo
        // 
        btnBatDongBo.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnBatDongBo.Location = new Point(260, 118);
        btnBatDongBo.Name = "btnBatDongBo";
        btnBatDongBo.Size = new Size(216, 38);
        btnBatDongBo.TabIndex = 3;
        btnBatDongBo.Text = "Tải dữ liệu (Bất đồng bộ)";
        btnBatDongBo.UseVisualStyleBackColor = true;
        btnBatDongBo.Click += btnBatDongBo_Click;
        // 
        // lblTrangThai
        // 
        lblTrangThai.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        lblTrangThai.ForeColor = Color.DarkBlue;
        lblTrangThai.Location = new Point(24, 174);
        lblTrangThai.Name = "lblTrangThai";
        lblTrangThai.Size = new Size(452, 28);
        lblTrangThai.TabIndex = 4;
        lblTrangThai.Text = "Sẵn sàng. Hãy bấm 1 trong 2 nút bên dưới.";
        lblTrangThai.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // btnClickThu
        // 
        btnClickThu.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
        btnClickThu.Location = new Point(125, 214);
        btnClickThu.Name = "btnClickThu";
        btnClickThu.Size = new Size(250, 36);
        btnClickThu.TabIndex = 5;
        btnClickThu.Text = "Click thử (xem Form có phản hồi)";
        btnClickThu.UseVisualStyleBackColor = true;
        btnClickThu.Click += btnClickThu_Click;
        // 
        // lblSoLanClick
        // 
        lblSoLanClick.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
        lblSoLanClick.ForeColor = Color.DarkGreen;
        lblSoLanClick.Location = new Point(24, 264);
        lblSoLanClick.Name = "lblSoLanClick";
        lblSoLanClick.Size = new Size(452, 24);
        lblSoLanClick.TabIndex = 6;
        lblSoLanClick.Text = "Số lần bấm nút 'Click thử' trong lúc chờ: 0";
        lblSoLanClick.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // Form1
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(500, 306);
        Controls.Add(lblSoLanClick);
        Controls.Add(btnClickThu);
        Controls.Add(lblTrangThai);
        Controls.Add(btnBatDongBo);
        Controls.Add(btnDongBo);
        Controls.Add(lblHuongDan);
        Controls.Add(lblTieuDe);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Demo Async/Await";
        ResumeLayout(false);
    }

    #endregion

    private Label lblTieuDe = null!;
    private Label lblHuongDan = null!;
    private Button btnDongBo = null!;
    private Button btnBatDongBo = null!;
    private Label lblTrangThai = null!;
    private Button btnClickThu = null!;
    private Label lblSoLanClick = null!;
}
