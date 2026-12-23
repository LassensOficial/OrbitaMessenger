using System.Net.Cache;
using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.SignalR.Client;
using Microsoft.Extensions.Options;

namespace DotNetMessenger.BlazorClient.Pages;

public partial class Messenger
{
    [Inject] public required HttpClient HttpClient { get; set; }

    public int CurrentChatId { get; set; }

    private readonly ConnectOptions _options;

    public Messenger(IOptions<ConnectOptions> options)
    {
        _options = options.Value;
    }

    protected override async Task OnInitializedAsync()
    {
        Console.WriteLine(User.UserId);
        Console.WriteLine(User.UserSessionKey);

        if (User.Connection == null)
        {
            var encodeUSK = Uri.EscapeDataString(User.UserSessionKey);

            User.Connection = new HubConnectionBuilder()
            .WithUrl(_options.EndPoints["apiConnectionSignalR"] + $"?userSessionKey={encodeUSK}")
            .Build();

            User.Connection.On<Chat>("CreateNewChat", CreateNewChat);
            User.Connection.On<Message>("ReciveMessage", ReciveMessage);
            User.Connection.On<int, int>("MessageIsRead", MessageIsRead);

            await User.Connection.StartAsync();

            Console.WriteLine($"Статус подключения - {User.Connection.State}");
        }

        GetAllChatsUserQuery query = new(User.UserSessionKey, User.UserId);

        var response = await HttpClient.PostAsJsonAsync(_options.EndPoints["apiGetAllChatsUser"], query);

        if (response.IsSuccessStatusCode)
        {
            var getAllChatsUserResponse = await response.Content.ReadFromJsonAsync<List<Chat>>();

            User.chats = (getAllChatsUserResponse == null ? User.chats : getAllChatsUserResponse);
        }
    }

    public async Task CreateNewChat(Chat chat)
    {
        Console.WriteLine($"Новый чат - {chat.ChatId}");
        User.chats.Add(chat);

        await OnNewChatReceivedAsync(chat); // рендер нового чата
    }

    public async Task ReciveMessage(Message message)
    {
        Console.WriteLine($"Новое сообщение - {message.MessageContext}");

        int indexChat = User.chats.FindIndex(c => c.ChatId == message.ChatId);
        User.chats[indexChat].Messages.Add(message);

        await OnNewMessageReceivedAsync(message); // рендер нового сообщения
    }

    public async Task MessageIsRead(int messageId, int chatId)
    {
        Console.WriteLine($"Прочитано сообщение - {messageId}");

        var chat = User.chats?.FirstOrDefault(c => c.ChatId == chatId);
        var message = chat?.Messages?.FirstOrDefault(m => m.MessageId == messageId);

        if (message != null)
        {
            message.IsRead = true;
        }

        if (_chatLastMessages.TryGetValue(chatId, out var cachedLast) && cachedLast.MessageId == messageId)
        {
            cachedLast.IsRead = true;
        }

        await RefreshUiAsync();
    }

    public async Task SendMessageAsync(Message message)
    {
        Console.WriteLine(message);

        Console.WriteLine($"{message.ChatId}, {message.MessageContext}, {message.OwnerId}");

        List<int> usersIdInChat = User.chats.First(c => c.ChatId == CurrentChatId).UserIdInChat;

        SendMessageQuery query = new SendMessageQuery(message, usersIdInChat);

        var response = await HttpClient.PostAsJsonAsync(_options.EndPoints["apiSendMessage"], query);
    }

    public async Task GetAllMessagesInChat(int chatId)
    {
        GetChatQuery query = new(User.UserSessionKey, chatId, User.UserId);

        var response = await HttpClient.PostAsJsonAsync(_options.EndPoints["apiGetChat"], query);

        if (response.IsSuccessStatusCode)
        {
            List<Message> messages = await response.Content.ReadFromJsonAsync<List<Message>>();

            if (messages != null)
            {
                int indexChat = User.chats.FindIndex(c => c.ChatId == chatId);

                User.chats[indexChat].Messages = messages;
            }
        }
    }

    public async Task<byte[]> GetBytesAsync(string userSessionKey, string typeFile, int? userId, int? chatId, int? messageId, string typeByte, int indexChat, int indexMessage)
    {
        GetBytesQuery query = new(userSessionKey, typeFile, userId, chatId, messageId, typeByte);

        var response = await HttpClient.PostAsJsonAsync(_options.EndPoints["apiGetBytes"], query);

        if (response.IsSuccessStatusCode)
        {
            byte[]? bytes = await response.Content.ReadFromJsonAsync<byte[]>();

            if (bytes != null)
            {
                switch (typeByte)
                {
                    case ("message"):
                        User.chats[indexChat].Messages[indexMessage].MessageByte = bytes;
                        break;
                    case ("chatImage"):
                        User.chats[indexChat].ChatBytes = bytes;
                        break;
                    case "avatar":
                        if (userId == User.UserId)
                            User.UserBytes = bytes;
                        break;
                }
            }
            return bytes;
        }
        return null;
    }

    public async Task<List<UserProfile>> GetUsersByTag(string userTag)
    {
        var response = await HttpClient.PostAsJsonAsync(_options.EndPoints["apiGetUsersProfileByTag"], userTag);

        if (response.IsSuccessStatusCode)
        {
            try
            {
                return await response.Content.ReadFromJsonAsync<List<UserProfile>>();
            }
            catch
            {
                return [];
            }
        }
        else
        {
            return [];
        }
    }

    public async Task<bool> ExistsChat(List<int> usersIdInChat) // true - чат есть false - чата нет
    {
        ExistsChatQuery query = new(usersIdInChat);

        var response = await HttpClient.PostAsJsonAsync(_options.EndPoints["apiExistsChat"], query);

        if (response.IsSuccessStatusCode)
            return await response.Content.ReadFromJsonAsync<bool>();
        else
            return true;
    }

    public async Task CreateChat(List<int> usersIdInChat, string chatName, bool isGroup, byte[] chatImage)
    {
        CreateChatQuery query = new(usersIdInChat, chatName, isGroup, chatImage);

        var response = await HttpClient.PostAsJsonAsync(_options.EndPoints["apiCreateChat"], query);
    }

    public async Task<string> GetUserNameByIdAsync(int userId)
    {
        return await HttpClient.GetStringAsync(_options.EndPoints["apiGetUserNameById"] + $"{userId}");
    }

    public async Task<DateTime> GetLastTimeOnlineUserAsync(int userId)
    {
        return await HttpClient.GetFromJsonAsync<DateTime>(_options.EndPoints["apiGetOnlineLastTime"] + $"{userId}");
    }

    public async Task<string> GetChatNameByIdAsync(int chatId)
    {
        return await HttpClient.GetStringAsync(_options.EndPoints["apiGetChatName"] + $"{chatId}");
    }

    public async Task UpdateStatusMessageAsync(int messageId, int chatId)
    {
        UpdateMessageStatusQuery query = new(User.UserId, User.UserSessionKey, messageId, chatId);

        await HttpClient.PutAsJsonAsync(_options.EndPoints["apiUpdateStatusMessage"], query);
    }
    
    public async Task<Message> GetMessageById(int messageId, int chatId)
    {
        GetMessageByIdQuery query = new(messageId, chatId, User.UserId, User.UserSessionKey);

        var response = await HttpClient.PostAsJsonAsync(_options.EndPoints["apiGetMessageById"], query);

        if (response.IsSuccessStatusCode)
            return await response.Content.ReadFromJsonAsync<Message>();
        else
            return null;
    }
}

public record GetAllChatsUserQuery(string UserSessionKey, int UserId);
public record SendMessageQuery(Message CurrentMessage, List<int> UsersIdInChat);
public record GetChatQuery(string UserSessionKey, int ChatId, int UserId);
public record ExistsChatQuery(List<int> UsersIdInChat);
public record CreateChatQuery(List<int> UsersIdInChat, string ChatName, bool IsGroup, byte[] ChatImage);
public record GetBytesQuery(string UserSessionKey, string TypeFile, int? UserId, int? ChatId, int? MessageId, string TypeByte);
public record UpdateMessageStatusQuery(int UserId, string UserSessionKey, int MessageId, int ChatId);
public record GetMessageByIdQuery(int MessageId, int ChatId, int UserId, string UserSessionKey);