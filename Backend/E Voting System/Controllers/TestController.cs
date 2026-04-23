using EVotingSystem.Hubs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;

namespace EVotingSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TestController : ControllerBase
    {
        private readonly IHubContext<VotingHub> _hubContext;

        public TestController(IHubContext<VotingHub> hubContext)
        {
            _hubContext = hubContext;
        }

        [HttpPost("send-notification")]
        public async Task<IActionResult> SendTestNotification([FromBody] TestNotificationRequest request)
        {
            // Send test notification to all users
            await _hubContext.Clients.All.SendAsync("ReceiveNotification", new {
                id = Guid.NewGuid().ToString(),
                message = request.Message,
                type = request.Type ?? "info",
                title = request.Title ?? "Test Notification",
                timestamp = DateTime.Now,
                read = false
            });

            return Ok(new { message = "Test notification sent successfully!" });
        }

        [HttpPost("send-election-update")]
        public async Task<IActionResult> SendTestElectionUpdate([FromBody] TestElectionUpdateRequest request)
        {
            // Send test election update to all users
            await _hubContext.Clients.All.SendAsync("ElectionUpdate", new {
                action = request.Action ?? "test",
                electionId = request.ElectionId ?? 1,
                title = request.Title ?? "Test Election",
                startDate = DateTime.Now,
                endDate = DateTime.Now.AddDays(7),
                isActive = true,
                updatedBy = "Test Admin",
                timestamp = DateTime.Now
            });

            return Ok(new { message = "Test election update sent successfully!" });
        }
    }

    public class TestNotificationRequest
    {
        public string Message { get; set; } = "This is a test notification from SignalR!";
        public string Type { get; set; } = "info";
        public string Title { get; set; } = "Test Notification";
    }

    public class TestElectionUpdateRequest
    {
        public string Action { get; set; } = "test";
        public int? ElectionId { get; set; }
        public string Title { get; set; } = "Test Election";
    }
}
