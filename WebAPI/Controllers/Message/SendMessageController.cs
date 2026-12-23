using Microsoft.AspNetCore.Mvc;
using Domain.Entities.Messages;
using Application.Commands.MessageCommand;
using MediatR;

[ApiController]
[Route("api/sendMessage")]
public class SendMessageController(ISender sender) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> SendMessageAsync([FromBody] QuerySendMessage query)
    {
        await sender.Send(new SendMessageCommand(query.CurrentMessage, query.UsersIdInChat));

        return Ok();
    }
}