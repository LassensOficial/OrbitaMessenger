using Application.Interfaces.UserInterface;
using Domain.Entities.Chats;
using Domain.Entities.Messages;
using Domain.Entities.Users;
using MediatR;

public class GetMessageByIdCommandHandler(IMessageRepository messageRepository, IUserRepository userRepository, IChatRepository chatRepository) : IRequestHandler<GetMessageByIdCommand, Message>
{
    public async Task<Message> Handle(GetMessageByIdCommand command, CancellationToken cancellationToken)
    {
        User user = await userRepository.GetUserByIdAsync(command.UserId);

        if (user.UserSessionKey == command.UserSessionKey)
        {
            Chat chat = await chatRepository.GetChatByIdAsync(command.ChatId);

            if (chat.UserIdInChat.Contains(command.UserId)) ;
            return await messageRepository.GetMessageByIdAsync(command.MessageId);
        }

        return null;
    }
}