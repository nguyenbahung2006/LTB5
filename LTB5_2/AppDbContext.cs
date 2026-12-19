using Microsoft.EntityFrameworkCore;

namespace LTB5_2;

public class AppDbContext : DbContext
{
    public DbSet<Student> Students { get; set; } = null!;

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        // Sửa lại Server cho đúng máy của bạn nếu dùng instance khác (ví dụ .\SQLEXPRESS)
        optionsBuilder.UseSqlServer(
            "Server=.;" +
            "Database=QuanLySinhVien;" +
            "Trusted_Connection=True;TrustServerCertificate=True;"
        );
    }
}
