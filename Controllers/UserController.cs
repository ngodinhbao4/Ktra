using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using CuaHangThuCungN6.Data;
using CuaHangThuCungN6.Models;

namespace CuaHangThuCungN6.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class UserController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public UserController(ApplicationDbContext context)
        {
            _context = context;
        }

        // 🧾 Lấy danh sách tất cả người dùng (trừ admin)
        [HttpGet("all")]
        public async Task<IActionResult> GetAllUsers()
        {
            try
            {
                var users = await _context.Users
                    .Where(u => u.Role != "admin")
                    .Select(u => new
                    {
                        u.UserId,
                        u.Email,
                        u.FullName,
                        u.Role
                    })
                    .ToListAsync();

                return Ok(users);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = "Lỗi khi lấy danh sách user", error = ex.Message });
            }
        }

        // 🧍‍♂️ Lấy thông tin người dùng theo ID
        [HttpGet("{id}")]
        public async Task<IActionResult> GetUserById(int id)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.UserId == id);
            if (user == null)
                return NotFound(new { message = "Không tìm thấy user" });

            return Ok(new
            {
                user.UserId,
                user.Email,
                user.FullName,
                user.Role
            });
        }

        // 🔎 Lấy vai trò người đăng nhập từ token
        [HttpGet("role")]
        public async Task<IActionResult> GetCurrentUserRole()
        {
            var email = GetEmailFromToken();
            if (email == null)
                return Unauthorized(new { message = "Không tìm thấy email trong token" });

            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
            if (user == null)
                return NotFound(new { message = "Không tìm thấy user" });

            return Ok(new { user.Role });
        }

        // 👤 Lấy thông tin tài khoản đang đăng nhập
        [HttpGet("profile")]
        public async Task<IActionResult> GetProfile()
        {
            var email = GetEmailFromToken();
            if (string.IsNullOrEmpty(email))
                return Unauthorized(new { message = "Không tìm thấy email trong token" });

            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
            if (user == null)
                return NotFound(new { message = "Không tìm thấy tài khoản" });

            return Ok(new
            {
                user.UserId,
                user.FullName,
                user.Email,
                user.Role
            });
        }

        // ✏️ Cập nhật thông tin tài khoản (chỉ tên và email)
        [HttpPut("update")]
        public async Task<IActionResult> UpdateProfile([FromBody] UpdateUserRequest model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var email = GetEmailFromToken();
            if (string.IsNullOrEmpty(email))
                return Unauthorized(new { message = "Không tìm thấy email trong token" });

            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
            if (user == null)
                return NotFound(new { message = "Không tìm thấy tài khoản" });

            // ⚙️ Cập nhật thông tin
            user.FullName = model.FullName ?? user.FullName;
            user.Email = model.Email ?? user.Email;

            _context.Users.Update(user);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "✅ Cập nhật thông tin thành công!",
                user.UserId,
                user.FullName,
                user.Email
            });
        }

        // 🧠 Hàm phụ: Lấy email từ token JWT (dành riêng cho kiểu token của bạn)
        private string? GetEmailFromToken()
        {
            var claim = User.Claims.FirstOrDefault(c =>
                c.Type == "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name"
            );

            if (claim == null)
            {
                Console.WriteLine("[DEBUG] ❌ Không tìm thấy claim name trong token!");
                foreach (var c in User.Claims)
                {
                    Console.WriteLine($"[DEBUG] {c.Type} = {c.Value}");
                }
                return null;
            }

            Console.WriteLine($"[DEBUG] ✅ Email lấy từ token: {claim.Value}");
            return claim.Value;
        }
    }

    // 📦 Model nhận dữ liệu cập nhật
    public class UpdateUserRequest
    {
        public string? FullName { get; set; }
        public string? Email { get; set; }
    }
}
