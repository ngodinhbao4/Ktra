using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using CuaHangThuCungN6.Data;
using CuaHangThuCungN6.Models;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;

namespace CuaHangThuCungN6.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // 🔒 Chỉ user có token mới truy cập được
    public class PetsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public PetsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // 🟢 Lấy danh sách thú cưng của user hiện tại
        [HttpGet]
        public async Task<IActionResult> GetMyPets()
        {
            try
            {
                var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (string.IsNullOrEmpty(userIdStr))
                    return Unauthorized(new { message = "Thiếu userId trong token" });

                int userId = int.Parse(userIdStr);

                var pets = await _context.Pets
                    .Where(p => p.OwnerId == userId)
                    .ToListAsync();

                return Ok(pets);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = $"Lỗi server: {ex.Message}" });
            }
        }

        // 🟢 Thêm thú cưng cho user hiện tại
        [HttpPost]
        public async Task<IActionResult> AddPet([FromBody] Pet pet)
        {
            try
            {
                var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (string.IsNullOrEmpty(userIdStr))
                    return Unauthorized(new { message = "Thiếu userId trong token" });

                int userId = int.Parse(userIdStr);

                pet.OwnerId = userId;
                _context.Pets.Add(pet);
                await _context.SaveChangesAsync();

                return Ok(new { message = "✅ Thêm thú cưng thành công!", pet });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = $"Lỗi server: {ex.Message}" });
            }
        }

        // ✏️ Sửa thú cưng (Admin có thể sửa tất cả, user chỉ sửa thú cưng của mình)
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdatePet(int id, [FromBody] Pet pet)
        {
            try
            {
                var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
                var userRole = User.FindFirstValue(ClaimTypes.Role);

                if (string.IsNullOrEmpty(userIdStr))
                    return Unauthorized(new { message = "Thiếu userId trong token" });

                int userId = int.Parse(userIdStr);

                Pet? existing;

                if (userRole == "admin")
                {
                    // 👑 Admin có thể sửa bất kỳ thú cưng nào
                    existing = await _context.Pets.FirstOrDefaultAsync(p => p.PetId == id);
                }
                else
                {
                    // 👤 User chỉ được sửa thú cưng của chính mình
                    existing = await _context.Pets.FirstOrDefaultAsync(p => p.PetId == id && p.OwnerId == userId);
                }

                if (existing == null)
                    return BadRequest(new { message = "❌ Không tìm thấy thú cưng hoặc không có quyền sửa" });

                existing.Name = pet.Name;
                existing.Type = pet.Type;
                existing.Age = pet.Age;
                existing.Description = pet.Description;
                existing.ImageUrl = pet.ImageUrl;

                await _context.SaveChangesAsync();
                return Ok(new { message = "✏️ Cập nhật thành công!", existing });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = $"Lỗi server: {ex.Message}" });
            }
        }

        // ❌ Xóa thú cưng (Admin có thể xóa bất kỳ, user chỉ xóa của mình)
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePet(int id)
        {
            try
            {
                var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
                var userRole = User.FindFirstValue(ClaimTypes.Role);

                if (string.IsNullOrEmpty(userIdStr))
                    return Unauthorized(new { message = "Thiếu userId trong token" });

                int userId = int.Parse(userIdStr);

                Pet? pet;

                if (userRole == "admin")
                {
                    // 👑 Admin có thể xóa bất kỳ thú cưng nào
                    pet = await _context.Pets.FirstOrDefaultAsync(p => p.PetId == id);
                }
                else
                {
                    // 👤 User chỉ được xóa thú cưng của chính mình
                    pet = await _context.Pets.FirstOrDefaultAsync(p => p.PetId == id && p.OwnerId == userId);
                }

                if (pet == null)
                    return BadRequest(new { message = "❌ Không tìm thấy thú cưng hoặc không có quyền xóa" });

                _context.Pets.Remove(pet);
                await _context.SaveChangesAsync();

                return Ok(new { message = "🗑️ Đã xóa thú cưng thành công." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = $"Lỗi server: {ex.Message}" });
            }
        }

        // 🧾 Admin xem tất cả thú cưng
        [HttpGet("all")]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> GetAllPets()
        {
            try
            {
                var pets = await _context.Pets
                    .Include(p => p.Owner)
                    .Select(p => new
                    {
                        p.PetId,
                        p.Name,
                        p.Type,
                        p.Age,
                        p.Description,
                        p.ImageUrl,
                        Owner = p.Owner != null ? new
                        {
                            p.Owner.UserId,
                            p.Owner.FullName,
                            p.Owner.Email,
                            p.Owner.Role
                        } : null
                    })
                    .ToListAsync();

                return Ok(pets);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = $"❌ Lỗi server: {ex.Message}" });
            }
        }

        // 📊 API thống kê dành cho Admin
        [HttpGet("stats")]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> GetStats()
        {
            try
            {
                var totalPets = await _context.Pets.CountAsync();
                var totalUsers = await _context.Users.CountAsync();
                var avgAge = await _context.Pets.AnyAsync()
                    ? await _context.Pets.AverageAsync(p => (double)p.Age)
                    : 0;

                return Ok(new
                {
                    totalPets,
                    totalUsers,
                    avgAge = Math.Round(avgAge, 1)
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = $"Lỗi server: {ex.Message}" });
            }
        }
    }
}
