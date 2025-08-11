using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using SignalRNotifyApi.Hubs;
using SignalRNotifyApi.Models;

namespace SignalRNotifyApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // exige que quem envia esteja autenticado (ex: ADMIN)
    public class NotificationsController : ControllerBase
    {
        private readonly IHubContext<NotificationHub> _hub;

        public NotificationsController(IHubContext<NotificationHub> hub) => _hub = hub;

        [HttpPost("send-to-user")]
        public async Task<IActionResult> SendToUser([FromBody] SendRequest req)
        {
            await _hub.Clients.User(req.UserId).SendAsync("ReceiveNotification", req.Message);
            return Ok(new { sent = true });
        }
    }
}
