using Baitapbuoi04.Model;
using Microsoft.EntityFrameworkCore;

namespace Baitapbuoi04.Data
{
    public class AppDbContext :
        Microsoft.EntityFrameworkCore.DbContext
    {
        public DbSet<Student> Students { get; set; } = null!;
        public DbSet<Class> Classes { get; set; }

        protected override void OnConfiguring(
            Microsoft.EntityFrameworkCore.DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(
                    @"Server=LAPTOP-NCP76QLN\SQLEXPRESS;Database=QuanLySinhVienEF;
                    Trusted_Connection=True;
                    TrustServerCertificate=True;");
            }
        }
    }
}