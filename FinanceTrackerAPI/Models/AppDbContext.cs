using Microsoft.EntityFrameworkCore;

namespace FinanceTrackerAPI.Models // Nhớ dòng này để nó nhận diện Category/Transaction
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        // Khai báo 2 bảng sẽ được tạo trong SQL Server
        public DbSet<Category> Categories { get; set; }
        public DbSet<Transaction> Transactions { get; set; }
    }
}