using MediatR;
using Microsoft.AspNetCore.Mvc;
using Application.Commands.ChatCommands;

[ApiController]
[Route("api/chat")]
public class ChatController(ISender sender) : ControllerBase
{
    [HttpPost("createChat")]
    public async Task<IActionResult> CreateChat([FromBody] QueryCreateChat query)
    {
        return Ok(await sender.Send(new CreateChatCommand(query.UsersIdInChat, query.ChatName, query.IsGroup, query.ChatImage)));
    }

    [HttpPost("existsChat")]
    public async Task<IActionResult> ExistsChat([FromBody] QeuryExistsChat query)
    {
        return Ok(await sender.Send(new ExistsChatCommand(query.UsersIdInChat)));
    }

    [HttpPost("getAllChatsUser")]
    public async Task<IActionResult> GetAllChatsUser(QueryGetAllChatsUser query)
    {
        return Ok(await sender.Send(new GetAllChatsUserCommand(query.UserSessionKey, query.UserId)));
    }

    [HttpGet("getChatName/{chatId}")]
    public async Task<IActionResult> GetChatName(int chatId)
    {
        return Ok(await sender.Send(new GetChatNameByIdCommand(chatId)));
    }
}