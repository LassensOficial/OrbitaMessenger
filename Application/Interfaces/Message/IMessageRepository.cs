using Domain.Entities.Messages;

public interface IMessageRepository
{
    Task<bool> AddMessageTextTypeAsync(Message message);
    Task<bool> AddMessageByteTypeAsync(Message message);
    Task<List<Message>> GetAllMessagesInChatByIdAsync(int chatId);
    Task<Message> GetMessageByIdAsync(int messageId);
    Task UpdateStatusMessageAsync(int messageId);
}