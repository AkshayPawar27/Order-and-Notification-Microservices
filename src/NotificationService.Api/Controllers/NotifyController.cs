using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace NotificationService.Api.Controllers
{
    public record NotifyRequest(Guid OrderId, string CustomerId, DateTime Timestamp);

    [ApiController]
    [Route("[controller]")]
    public class NotifyController : ControllerBase
    {
        [HttpPost]
        public IActionResult Post([FromBody] object payload)
        {
            // For demo: accept any payload and return Accepted
            return Accepted(new { Message = "Notification received", ReceivedAt = DateTime.UtcNow });
        }
    }
}