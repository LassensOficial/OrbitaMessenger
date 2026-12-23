using Domain.Entities.Messages;
using Microsoft.AspNetCore.SignalR;
using Infrastructure.ConnectionHub;
using Domain.Entities.Chats;

public class NotificationService(IHubContext<ConnectionHub> hub) : INotificationService
{
    public async Task SendNotificationSendMessageAsync(List<string> usersSessionKeyInChat, Message message) // SIGNALR
    {
        foreach (string id in usersSessionKeyInChat)
        {
            await hub.Clients.Users(id).SendAsync("ReciveMessage", message);
        }
    }

    public async Task SendNotificationCreateNewChat(List<string> usersSessionKeyInChat, Chat chat)
    {
        foreach (string id in usersSessionKeyInChat)
        {
            await hub.Clients.Users(id).SendAsync("CreateNewChat", chat);
        }
    }

    public async Task SendNoticationMessageIsRead(List<string> usersSessionKeyInChat, int messageId, int chatId)
    {
        foreach(string userSessionKey in usersSessionKeyInChat)
        {
            await hub.Clients.Users(userSessionKey).SendAsync("MessageIsRead", messageId, chatId);
        }
    }
}