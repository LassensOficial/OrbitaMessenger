using System.Data;
using Application.Commands.ChatCommands;
using MediatR;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/message")]
public class MessageController(ISender sender) : ControllerBase
{
    [HttpPost("GetAllMessagesInChat")]
    public async Task<IActionResult> GetAllMessagesInChat([FromBody] QueryGetAllMessagesInChat query)
    {
        return Ok(await sender.Send(new GetAllMessagesInChatCommand(query.UserSessionKey, query.ChatId, query.UserId)));

    }

    [HttpPut("UpdateStatusMessage")]
    public async Task<IActionResult> UpdateStatusMessage([FromBody] QueryUpdateMessageStatus query)
    {
        await sender.Send(new UpdateStatusMessageCommand(query.UserSessionKey, query.UserId, query.MessageId, query.ChatId));
        return Ok();
    }

    [HttpPost("GetMessageById")]
    public async Task<IActionResult> GetMessageById([FromBody] QueryGetMessageById query)
    {
        return Ok(await sender.Send(new GetMessageByIdCommand(query.MessageId, query.ChatId, query.UserId, query.UserSessionKey)));
    }
}