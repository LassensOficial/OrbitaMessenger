using MediatR;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/user")]
public class UserController(ISender sender) : ControllerBase
{
    [HttpGet("getUserProfile/{userId}")]
    public async Task<IActionResult> GetUserProfile(int userId)
    {
        return Ok(await sender.Send(new GetUserProfileCommand(userId)));
    }

    [HttpPost("getUsersProfileByTag")]
    public async Task<IActionResult> GetUsersProfileByTag([FromBody] string userTag)
    {
        return Ok(await sender.Send(new GetUsersProfileByTagCommand(userTag)));
    }

    [HttpGet("getUserNameById/{userId}")]
    public async Task<IActionResult> GetUserNameById(int userId)
    {
        return Ok(await sender.Send(new GetUserNameByIdCommand(userId)));
    }
}