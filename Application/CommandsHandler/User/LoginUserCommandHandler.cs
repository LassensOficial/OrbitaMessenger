using MediatR;
using Domain.Entities.Users;
using Application.Commands.UserCommands;
using Application.Interfaces.UserInterface;
using Domain.Entities.Dto.Users;
using Mapster;

public class LoginUserCommandHandler(IUserRepository userRepository) : IRequestHandler<LoginUserCommand, UserDto>
{
    public async Task<UserDto> Handle(LoginUserCommand command, CancellationToken cancellationToken)
    {
        bool userFound = await userRepository.ExistsUserByTagAsync(command.UserTag.ToLower());

        if (!userFound)
            throw new Exception("Пользователя не существует!");
        else
        {
            bool passwordIsCorrect = await userRepository.ExistsPasswordByTagAsync(command.UserTag.ToLower(), command.UserPassword);

            if (passwordIsCorrect)
            {
                User user = await userRepository.GetUserByTagAsync(command.UserTag.ToLower());

                return(user.Adapt<UserDto>());
            }
            else
                throw new Exception("Неверный пароль!");
        }
    }
}