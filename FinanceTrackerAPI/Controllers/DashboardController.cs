using FinanceTrackerAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore; // Để dùng hàm Sum

namespace FinanceTrackerAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DashboardController : ControllerBase
    {
        private readonly AppDbContext _context;

        public DashboardController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult GetSummary()
        {
            // 1. Tính Tổng Thu (Income)
            // Logic: Tìm các giao dịch mà Danh mục của nó có Type là "Income", rồi cộng dồn Amount lại
            var totalIncome = _context.Transactions
                .Where(t => t.Category.Type == "Income")
                .Sum(t => t.Amount);

            // 2. Tính Tổng Chi (Expense)
            var totalExpense = _context.Transactions
                .Where(t => t.Category.Type == "Expense")
                .Sum(t => t.Amount);

            // 3. Tính Số dư
            var balance = totalIncome - totalExpense;

            // 4. Trả về cục kết quả
            return Ok(new
            {
                TotalIncome = totalIncome,
                TotalExpense = totalExpense,
                Balance = balance
            });
        }
    }
}