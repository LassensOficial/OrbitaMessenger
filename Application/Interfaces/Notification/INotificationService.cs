using Domain.Entities.Chats;
using Domain.Entities.Messages;

public interface INotificationService
{
    Task SendNotificationSendMessageAsync(List<string> usersSessionKeyInChat, Message message);
    Task SendNotificationCreateNewChat(List<string> usersSessionKeyInChat, Chat chat);
    Task SendNoticationMessageIsRead(List<string> usersSessionKeyInChat, int messageId, int chatId);
}