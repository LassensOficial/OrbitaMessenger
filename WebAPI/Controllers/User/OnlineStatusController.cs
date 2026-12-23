using MediatR;
using Microsoft.AspNetCore.Mvc;
using Application.Commands.UserCommands;

[ApiController]
[Route("api/onlineStatus")]
public class OnlineStatusController(ISender sender) : ControllerBase
{
    [HttpPut("updateUserStatus/{usersessionKey}")]
    public async Task UpdateUserStatus(string usersessionKey)
    {
        await sender.Send(new UpdateOnlineStatusCommand(usersessionKey));
    }

    [HttpGet("getLastTimeOnline/{userId}")]
    public async Task<IActionResult> GetLastTimeOnline(int userId)
    {
        return Ok(await sender.Send(new GetLastTimeOnlineCommand(userId)));
    }
    
}