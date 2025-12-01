
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class WhatsAppController : BaseController
{
    private readonly ISender _sender;

    public WhatsAppController(ISender sender)
    {
        _sender = sender;
    }

    /// <summary>
    /// Webhook to receive messages from WhatsApp.
    /// </summary>
    [HttpPost("receive")]
    public IActionResult ReceiveMessage([FromBody] object payload)
    {
        // Placeholder: Here we would create and send a ReceiveWhatsAppMessageCommand
        // await _sender.Send(new ReceiveWhatsAppMessageCommand(payload));
        return Ok();
    }

    /// <summary>
    /// Sends a message to a user via WhatsApp.
    /// </summary>
    [HttpPost("send")]
    public IActionResult SendMessage([FromBody] object payload)
    {
        // Placeholder: Here we would create and send a SendWhatsAppMessageCommand
        // await _sender.Send(new SendWhatsAppMessageCommand(payload));
        return Ok();
    }
}
