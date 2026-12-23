using MediatR;
using Application.Commands.UserCommands;
using Application.Interfaces.UserInterface;
using Domain.Entities.Users;
using Application.Interfaces.SessionKey;
using Application.Interfaces.Image;
using Mapster;
using Domain.Entities.Dto.Users;

public class RegisterUserCommandHandler(IUserRepository userRepository, ISessionKey sessionKey, IImageGenerator imageGenerator) : IRequestHandler<RegisterUserCommand, UserDto>
{
    public async Task<UserDto> Handle(RegisterUserCommand command, CancellationToken cancellationToken)
    {
        bool userFound = await userRepository.ExistsUserByTagAsync(command.UserTag.ToLower());

        if (userFound)
            throw new Exception($"@{command.UserTag} уже занят, выберите другой!");
        else
        {
            User user = new()
            {
                UserTag = command.UserTag.ToLower(),
                UserName = command.UserName,
                UserPassword = command.UserPassword,
                UserSessionKey = await sessionKey.CreateSessionKey(),
                UserCreatedAccount = DateTime.UtcNow,
                UserByte = imageGenerator.GenerateUserAvatar(command.UserName)
            };

            User addedUser = await userRepository.AddUserAsync(user);

            return (addedUser.Adapt<UserDto>());
        }
    }
}