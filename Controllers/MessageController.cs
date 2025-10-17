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
    [Authorize]
    public class MessageController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public MessageController(ApplicationDbContext context)
        {
            _context = context;
        }

        // 📨 Gửi tin nhắn
        [HttpPost("send")]
        public async Task<IActionResult> SendMessage([FromBody] Message message)
        {
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userIdStr))
                return Unauthorized(new { message = "Thiếu userId trong token" });

            int userId = int.Parse(userIdStr);
            message.SenderId = userId;
            message.SentAt = DateTime.UtcNow;

            _context.Messages.Add(message);
            await _context.SaveChangesAsync();

            return Ok(new { message = "✅ Tin nhắn đã được gửi", messageObj = message });
        }

        // 📥 Lấy lịch sử chat giữa user và admin
        [HttpGet("chat/{receiverId}")]
        public async Task<IActionResult> GetChat(int receiverId)
        {
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userIdStr))
                return Unauthorized();

            int userId = int.Parse(userIdStr);

            var messages = await _context.Messages
                .Where(m =>
                    (m.SenderId == userId && m.ReceiverId == receiverId) ||
                    (m.SenderId == receiverId && m.ReceiverId == userId))
                .OrderBy(m => m.SentAt)
                .ToListAsync();

            return Ok(messages);
        }

        // 🧾 Lấy tất cả hội thoại (Admin dùng)
        [HttpGet("conversations")]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> GetAllConversations()
        {
            var conversations = await _context.Messages
                .Include(m => m.Sender)
                .GroupBy(m => m.SenderId)
                .Select(g => new
                {
                    SenderId = g.Key,
                    SenderName = g.First().Sender!.FullName,
                    LastMessage = g.OrderByDescending(m => m.SentAt).First().Content,
                    LastTime = g.Max(m => m.SentAt)
                })
                .ToListAsync();

            return Ok(conversations);
        }
    }
}
