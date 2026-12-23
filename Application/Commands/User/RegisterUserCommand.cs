using MediatR;
using Domain.Entities.Users;
using Domain.Entities.Dto.Users;

namespace Application.Commands.UserCommands;

public class RegisterUserCommand() : IRequest<UserDto>
{
    public string UserName { get; set; }
    public string UserTag { get; set; }
    public string UserPassword { get; set; }
}