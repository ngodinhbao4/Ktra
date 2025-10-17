using Microsoft.AspNetCore.SignalR;

namespace CuaHangThuCungN6.Hubs
{
    public class EmailBasedUserIdProvider : IUserIdProvider
    {
        public string? GetUserId(HubConnectionContext connection)
        {
            // 🔍 Lấy email từ ClaimsIdentity (JWT token)
            return connection.User?.Identity?.Name;
        }
    }
}
