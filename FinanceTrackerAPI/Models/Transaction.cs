using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FinanceTrackerAPI.Models
{
    public class Transaction
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")] // Định dạng tiền tệ cho SQL (18 số, 2 số thập phân)
        public decimal Amount { get; set; }

        public string? Note { get; set; } // Dấu ? nghĩa là cho phép null (không nhập cũng được)

        public DateTime Date { get; set; } = DateTime.Now;

        // --- KHÓA NGOẠI (Foreign Key) ---
        // Một giao dịch phải thuộc về một danh mục
        public int CategoryId { get; set; }

        // Cái này gọi là Navigation Property (để sau này từ Giao dịch có thể chấm ra tên Danh mục)
        public Category? Category { get; set; }
    }
}