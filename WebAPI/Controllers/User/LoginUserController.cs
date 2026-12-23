using Microsoft.AspNetCore.Mvc;
using MediatR;
using Application.Commands.UserCommands;

[ApiController]
[Route("api/[controller]")]
public class LoginUserController(ISender sender) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> LoginUser([FromBody] QueryLoginUser query)
    {
        return Ok(await sender.Send(new LoginUserCommand()
        {
            UserTag = query.UserTag,
            UserPassword = query.UserPassword
        }));

        
    }
}