using Microsoft.AspNetCore.Mvc;
using MediatR;
using Application.Commands.UserCommands;

[ApiController]
[Route("api/[controller]")]
public class RegisterUserController(ISender sender) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> RegisterUser([FromBody] QueryRegisterUser query)
    {
        return Ok(await sender.Send(new RegisterUserCommand()
        {
            UserName = query.UserName,
            UserTag = query.UserTag,
            UserPassword = query.UserPassword
        }));
    }
}