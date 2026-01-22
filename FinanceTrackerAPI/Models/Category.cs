using System.ComponentModel.DataAnnotations;

namespace FinanceTrackerAPI.Models
{
    public class Category
    {
        [Key] // Đánh dấu đây là Khóa chính (Primary Key)
        public int Id { get; set; }

        [Required] // Bắt buộc phải có tên
        [MaxLength(50)] // Tên dài tối đa 50 ký tự
        public string Name { get; set; } = string.Empty;

        public string Type { get; set; } = "Expense"; // "Expense" (Chi) hoặc "Income" (Thu)
    }
}