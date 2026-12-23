using Domain.Entities.Chats;
using Microsoft.EntityFrameworkCore;

public class ChatRepository(ApplicationDbContext db) : IChatRepository
{
    public async Task<bool> ExistsChatAsync(List<int> usersIdInChat)
    {
        return await db.Chats.AnyAsync(c => c.IsGroup == false && c.UserIdInChat.Contains(usersIdInChat[0]) && c.UserIdInChat.Contains(usersIdInChat[1]));
    }
  
    public async Task<List<Chat>> GetAllChatsUserAsync(int userId)
    {
        List<Chat> chats = await db.Chats.AsNoTracking().Where(c => c.UserIdInChat.Contains(userId)).ToListAsync();

        string userProfilePath = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        
        foreach (Chat chat in chats)
        {
            if (!chat.IsGroup)
            {
                int userFriendId = chat.UserIdInChat.FirstOrDefault(id => id != userId);

                string wayFile = "";

                if (userFriendId == 0)
                    wayFile = Path.Combine(userProfilePath, "UserAvatar", $"User_{userId}_.png");
                else
                    wayFile = Path.Combine(userProfilePath, "UserAvatar", $"User_{userFriendId}_.png");

                chat.ChatBytes = await File.ReadAllBytesAsync(wayFile);
            }
            else
            {
                string wayFile = Path.Combine(userProfilePath, "ChatImage", $"Chat_{chat.ChatId}_.png");

                chat.ChatBytes = await File.ReadAllBytesAsync(wayFile);
            }
        }

        return chats;
    }

    public async Task<Chat> CreateChatAsync(List<int> usersIdInChat, string chatName, bool isGroup, byte[] chatImage)
    {
        Chat chat = new()
        {
            UserIdInChat = usersIdInChat,
            ChatName = chatName,
            IsGroup = isGroup
        };

        await db.Chats.AddAsync(chat);
        await db.SaveChangesAsync();

        if (chat.IsGroup)
        {
            string userProfilePath = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
            string folderPath = Path.Combine(userProfilePath, "ChatImage");

            Directory.CreateDirectory(folderPath);

            string wayFile = Path.Combine(folderPath, $"Chat_{chat.ChatId}_.png");

            await File.WriteAllBytesAsync(wayFile, chatImage);
        }

        return chat;
    }

    public async Task<Chat> GetChatByIdAsync(int chatId)
    {
        return await db.Chats.FirstAsync(c => c.ChatId == chatId);
    }

    public async Task<string> GetChatNameByIdAsync(int chatId)
    {
        return await db.Chats.Where(c => c.ChatId == chatId).Select(c => c.ChatName).FirstAsync();
    }
}