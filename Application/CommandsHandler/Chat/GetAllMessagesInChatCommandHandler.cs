using MediatR;
using Application.Commands.ChatCommands;
using Application.Interfaces.UserInterface;
using Domain.Entities.Messages;
using Domain.Entities.Chats;

public class GetAllMessagesInChatCommandHandler(IUserRepository userRepository, IMessageRepository messageRepository) : IRequestHandler<GetAllMessagesInChatCommand, List<Message>>
{
    public async Task<List<Message>> Handle(GetAllMessagesInChatCommand command, CancellationToken cancellationToken)
    {
        bool userSessionKeyIsCorrect = await userRepository.ExistsBySessionKeyAsync(command.UserSessionKey, command.UserId);

        try
        {
            if (userSessionKeyIsCorrect)
                return await messageRepository.GetAllMessagesInChatByIdAsync(command.ChatId);
            else
                throw new Exception("Неправильный ключ, не хулигань!");
        }
        catch
        {
            throw;
        }
    }
}