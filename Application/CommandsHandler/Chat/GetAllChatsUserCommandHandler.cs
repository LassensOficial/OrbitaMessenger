using MediatR;
using Domain.Entities.Chats;
using Application.Commands.ChatCommands;
using Application.Interfaces.UserInterface;
using Domain.Entities.Users;

public class GetAllChatsUserCommandHandler(IUserRepository userRepository, IChatRepository chatRepository) : IRequestHandler<GetAllChatsUserCommand, List<Chat>>
{
    public async Task<List<Chat>> Handle(GetAllChatsUserCommand command, CancellationToken cancellationToken)
    {
        bool userFound = await userRepository.ExistsBySessionKeyAsync(command.UserSessionKey, command.UserId);

        if (userFound)
        {
            return await chatRepository.GetAllChatsUserAsync(command.UserId);
        }
        else
            throw new Exception("Такого пользователя не существует!");
    }
}