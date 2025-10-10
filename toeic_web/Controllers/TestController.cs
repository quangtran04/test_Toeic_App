using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using toeic_web.Models;

namespace toeic_web.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TestController : ControllerBase
    {
        private readonly SupabaseDbContext _context;

        public TestController(SupabaseDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Get()
        {
            return Ok(new { message = "API is working!" });
        }

        // Đổi sang lấy dữ liệu từ bảng NguoiDungs (người dùng)
        [HttpGet("users")]
        public async Task<IActionResult> GetAllUsers()
        {
            var users = await _context.NguoiDungs.ToListAsync();
            return Ok(users);
        }
    }
}