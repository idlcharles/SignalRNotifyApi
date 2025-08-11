using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace SignalRNotifyApi.Hubs
{
    [Authorize]
    public class NotificationHub : Hub
    {
        // Exemplo: enviar para todos
        public async Task SendAll(string message)
        {
            await Clients.All.SendAsync("ReceiveNotification", message);
        }

        // Exemplo: envio para um usuário (usa IUserIdProvider -> Context.UserIdentifier)
        public async Task SendToUser(string userId, string message)
        {
            await Clients.User(userId).SendAsync("ReceiveNotification", message);
        }
    }
}
