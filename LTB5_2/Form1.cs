using Microsoft.EntityFrameworkCore;

namespace LTB5_2;

public partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();
    }

    private async void btnLoadDuLieu_Click(object? sender, EventArgs e)
    {
        try
        {
            using var context = new AppDbContext();
            var dssv = await context.Students.ToListAsync();
            dataGridView1.DataSource = dssv;
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Lỗi tải dữ liệu:\n{ex.Message}",
                "Lỗi",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }
}
