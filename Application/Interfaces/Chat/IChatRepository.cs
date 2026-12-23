using Domain.Entities.Chats;

public interface IChatRepository
{
    Task<List<Chat>> GetAllChatsUserAsync(int userId);
    Task<bool> ExistsChatAsync(List<int> usersInInChat);
    Task<Chat> CreateChatAsync(List<int> usersIdInChat, string chatName, bool isGroup, byte[] chatImage);
    Task<Chat> GetChatByIdAsync(int chatId);
    Task<string> GetChatNameByIdAsync(int chatId);
}