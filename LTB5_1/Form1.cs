
namespace LTB5_1;

public partial class Form1 : Form
{
    private int _soLanClick = 0;

    public Form1()
    {
        InitializeComponent();
    }

    // ===== CÁCH 1: ĐỒNG BỘ - Form sẽ bị "đứng hình" (UI Freeze) =====
    private void btnDongBo_Click(object? sender, EventArgs e)
    {
        _soLanClick = 0;
        lblSoLanClick.Text = "Số lần bấm nút 'Click thử' trong lúc chờ: 0";
        lblTrangThai.Text = "Đang tải (đồng bộ)...";
        lblTrangThai.ForeColor = Color.DarkOrange;
        lblSoLanClick.Refresh();
        lblTrangThai.Refresh(); // Ép vẽ lại ngay - nếu không dòng chữ này sẽ không kịp hiện ra

        Thread.Sleep(3000); // Đứng yên 3 giây - khóa hoàn toàn UI Thread

        lblTrangThai.Text = "Đã tải xong (đồng bộ)!";
        lblTrangThai.ForeColor = Color.DarkGreen;
    }

    // ===== CÁCH 2: BẤT ĐỒNG BỘ - Form vẫn phản hồi bình thường =====
    private async void btnBatDongBo_Click(object? sender, EventArgs e)
    {
        _soLanClick = 0;
        lblSoLanClick.Text = "Số lần bấm nút 'Click thử' trong lúc chờ: 0";
        lblTrangThai.Text = "Đang tải (bất đồng bộ)...";
        lblTrangThai.ForeColor = Color.DarkOrange;

        btnDongBo.Enabled = false;
        btnBatDongBo.Enabled = false;
        try
        {
            await Task.Delay(3000); // "Chờ" 3 giây nhưng không khóa UI Thread

            lblTrangThai.Text = "Đã tải xong (bất đồng bộ)!";
            lblTrangThai.ForeColor = Color.DarkGreen;
        }
        finally
        {
            btnDongBo.Enabled = true;
            btnBatDongBo.Enabled = true;
        }
    }

    // ===== Nút kiểm tra phản hồi giao diện trong lúc chờ =====
    private void btnClickThu_Click(object? sender, EventArgs e)
    {
        _soLanClick++;
        lblSoLanClick.Text = $"Số lần bấm nút 'Click thử' trong lúc chờ: {_soLanClick}";
    }
}
