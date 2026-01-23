using FinanceTrackerAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore; // Nhớ dòng này để dùng Include

namespace FinanceTrackerAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TransactionController : ControllerBase
    {
        private readonly AppDbContext _context;

        public TransactionController(AppDbContext context)
        {
            _context = context;
        }

        // 1. LẤY TẤT CẢ GIAO DỊCH (KÈM TÊN DANH MỤC)
        [HttpGet]
        public IActionResult GetAllTransactions()
        {
            // .Include(t => t.Category): Lệnh này bảo SQL "Join" bảng Transaction với Category
            // Để lấy luôn tên danh mục, chứ không chỉ lấy mỗi số ID.
            var list = _context.Transactions.Include(t => t.Category).ToList();
            return Ok(list);
        }

        // 2. THÊM GIAO DỊCH MỚI
        [HttpPost]
        public IActionResult AddTransaction([FromBody] Transaction transaction)
        {
            // --- VALIDATION (KIỂM TRA LOGIC) ---

            // 1. Kiểm tra xem CategoryId người dùng gửi lên có tồn tại không?
            // Ví dụ: Gửi CategoryId = 99 trong khi database chỉ có đến 4 -> Lỗi.
            var categoryExists = _context.Categories.Any(c => c.Id == transaction.CategoryId);
            if (!categoryExists)
            {
                return BadRequest($"Không tìm thấy danh mục có ID = {transaction.CategoryId}");
            }

            // 2. Nếu ổn thì lưu
            transaction.Date = DateTime.Now; // Tự động lấy ngày giờ hiện tại
            _context.Transactions.Add(transaction);
            _context.SaveChanges();

            return Ok(transaction);
        }

        // 3. XÓA GIAO DỊCH
        [HttpDelete("{id}")]
        public IActionResult DeleteTransaction(int id)
        {
            var transaction = _context.Transactions.Find(id);
            if (transaction == null)
            {
                return NotFound("Không tìm thấy giao dịch để xóa");
            }

            _context.Transactions.Remove(transaction);
            _context.SaveChanges();
            return Ok("Đã xóa thành công!");
        }
    }
}