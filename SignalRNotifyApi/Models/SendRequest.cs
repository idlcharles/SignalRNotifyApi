namespace SignalRNotifyApi.Models
{
    public class SendRequest
    {
        public string UserId { get; set; } = null!;
        public string Message { get; set; } = null!;
    }
}
