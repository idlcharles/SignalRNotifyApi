using Microsoft.AspNetCore.SignalR;
using System.Security.Claims;

namespace SignalRNotifyApi.Providers
{
    // Faz o SignalR usar o claim NameIdentifier (user.Id) como UserIdentifier
    public class NameUserIdProvider : IUserIdProvider
    {
        public string? GetUserId(HubConnectionContext connection)
        {
            return connection.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value
                   ?? connection.User?.FindFirst("sub")?.Value;
        }
    }
}
