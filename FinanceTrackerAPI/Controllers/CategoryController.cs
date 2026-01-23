using FinanceTrackerAPI.Models;
using Microsoft.AspNetCore.Mvc;

namespace FinanceTrackerAPI.Controllers
{
    [Route("api/[controller]")] // Địa chỉ truy cập: api/category
    [ApiController]
    public class CategoryController : ControllerBase
    {
        // 1. KHAI BÁO BIẾN ĐỂ GIỮ KẾT NỐI DATABASE
        private readonly AppDbContext _context;

        // 2. DEPENDENCY INJECTION (DI) - Kỹ thuật quan trọng nhất .NET
        // Controller này đòi: "Ai gọi tui thì phải đưa tui cái chìa khóa vào Database (context)"
        // Visual Studio sẽ tự động "tiêm" cái context vào đây (do hôm qua mình đã khai báo trong Program.cs)
        public CategoryController(AppDbContext context)
        {
            _context = context;
        }

        // --- HÀNH ĐỘNG 1: LẤY DANH SÁCH (GET) ---
        // Khi ai đó truy cập: GET api/category
        [HttpGet]
        public IActionResult GetAllCategories()
        {
            // Vào database, lấy bảng Categories, chuyển thành List
            var list = _context.Categories.ToList();

            // Trả về kết quả OK (200) kèm theo cái list đó
            return Ok(list);
        }

        // --- HÀNH ĐỘNG 2: TẠO MỚI (POST) ---
        // Khi ai đó gửi dữ liệu: POST api/category
        [HttpPost]
        public IActionResult CreateCategory([FromBody] Category category)
        {
            // Kiểm tra dữ liệu (Ví dụ: tên rỗng thì báo lỗi)
            if (string.IsNullOrEmpty(category.Name))
            {
                return BadRequest("Tên danh mục không được để trống");
            }

            // 1. Thêm vào hàng đợi lưu
            _context.Categories.Add(category);

            // 2. Ra lệnh lưu thật sự vào SQL (Lúc này mới có Id)
            _context.SaveChanges();

            // Trả về kết quả OK kèm thông tin vừa tạo
            return Ok(category);
        }
    }
}