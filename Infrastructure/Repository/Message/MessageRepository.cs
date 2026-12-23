using Domain.Entities.Chats;
using Domain.Entities.Messages;
using Microsoft.EntityFrameworkCore;

public class MessageRepository(ApplicationDbContext db) : IMessageRepository
{
    public async Task<bool> AddMessageTextTypeAsync(Message message)
    {
        await db.Messages.AddAsync(message);

        Chat chat = await db.Chats.FirstAsync(c => c.ChatId == message.ChatId);
        chat.LastMessage = message.MessageContext;

        await db.SaveChangesAsync();

        return true;
    }

    public async Task<bool> AddMessageByteTypeAsync(Message message)
    {
        await db.Messages.AddAsync(message);

        Chat chat = await db.Chats.FirstAsync(c => c.ChatId == message.ChatId);
        chat.LastMessage = "Файл";

        await db.SaveChangesAsync();

        string userProfilePath = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        string folderPath = Path.Combine(userProfilePath, "ChatsMessages", $"Chat_{message.ChatId}");

        Directory.CreateDirectory(folderPath);

        string wayFile = Path.Combine(folderPath, $"message_{message.MessageId}_.{message.TypeByte ?? ""}");

        await File.WriteAllBytesAsync(wayFile, message.MessageByte);

        return true;
    }

    public async Task<List<Message>> GetAllMessagesInChatByIdAsync(int chatId)
    {
        return await db.Messages.Where(m => m.ChatId == chatId).ToListAsync();

        // string folderUserProfile = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        // string folderPath = Path.Combine(folderUserProfile, "ChatsMessages", $"Chat_{chatId}");

        // foreach (Message message in messages)
        // {
        //     if (message.IsByte)
        //     {
        //         string filePath = Path.Combine(folderPath, $"message_{message.MessageId}_.{message.TypeByte ?? ""}");

        //         message.MessageByte = await File.ReadAllBytesAsync(filePath);
        //     }
        // }

        // return messages;
    }

    public async Task<Message> GetMessageByIdAsync(int messageId)
    {
        return await db.Messages.FirstAsync(m => m.MessageId == messageId);
    }

    public async Task UpdateStatusMessageAsync(int messageId)
    {
        Message message = await db.Messages.FirstAsync(m => m.MessageId == messageId);

        message.IsRead = true;
    }
}