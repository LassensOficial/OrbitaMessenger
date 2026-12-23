using Application.Interfaces.UserInterface;
using Domain.Entities.Chats;
using Domain.Entities.Users;
using MediatR;

public class UpdateStatusMessageCommandHandler(IMessageRepository messageRepository, IUserRepository userRepository, INotificationService notificationService, IChatRepository chatRepository) : IRequestHandler<UpdateStatusMessageCommand>
{
    public async Task Handle(UpdateStatusMessageCommand command, CancellationToken cancellationToken)
    {
        User user = await userRepository.GetUserByIdAsync(command.UserId);

        if (user.UserSessionKey == command.UserSessionKey)
        {
            Chat chat = await chatRepository.GetChatByIdAsync(command.ChatId);

            if (chat.UserIdInChat.Contains(command.UserId))
            {
                await messageRepository.UpdateStatusMessageAsync(command.MessageId);

                List<string> userSessionKeys = await userRepository.GetUsersSessionKeyByIdAsync(chat.UserIdInChat);

                await notificationService.SendNoticationMessageIsRead(userSessionKeys, command.MessageId, command.ChatId);
            }
        }
        else
            throw new Exception("Не хулигань");
    }
}