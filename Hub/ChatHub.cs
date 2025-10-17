using Microsoft.AspNetCore.SignalR;
using System.Threading.Tasks;

namespace CuaHangThuCungN6.Hubs
{
    public class ChatHub : Hub
    {
        /// <summary>
        /// Gửi tin nhắn riêng giữa 2 người (theo email)
        /// </summary>
        public async Task SendMessage(string senderEmail, string receiverEmail, string message)
        {
            // ✅ Gửi tới người nhận (receiver)
            await Clients.User(receiverEmail).SendAsync("ReceiveMessage", senderEmail, receiverEmail, message);

            // ✅ Gửi lại cho chính người gửi để cập nhật giao diện
            await Clients.User(senderEmail).SendAsync("ReceiveMessage", senderEmail, receiverEmail, message);

            Console.WriteLine($"💬 {senderEmail} → {receiverEmail}: {message}");
        }

        /// <summary>
        /// Ghi log khi người dùng kết nối tới Hub
        /// </summary>
        public override async Task OnConnectedAsync()
        {
            var email = Context.User?.Identity?.Name;
            if (!string.IsNullOrEmpty(email))
            {
                Console.WriteLine($"✅ {email} đã kết nối tới ChatHub");
            }
            await base.OnConnectedAsync();
        }

        /// <summary>
        /// Ghi log khi người dùng ngắt kết nối
        /// </summary>
        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            var email = Context.User?.Identity?.Name;
            Console.WriteLine($"⚠️ {email} đã ngắt kết nối.");
            await base.OnDisconnectedAsync(exception);
        }
    }
}
