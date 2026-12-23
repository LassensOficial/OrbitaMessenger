using System.ComponentModel.DataAnnotations.Schema;
using Domain.Entities.Messages;

namespace Domain.Entities.Chats;

public class Chat
{
    public int ChatId { get; set; }
    public int LastMessageId { get; set; }

    public string ChatName { get; set; }
    public string? LastMessage { get; set; } // если байты - тип сообщщения - "голосовое сообщение" или "изображение" и тд

    public bool IsGroup { get; set; }

    public List<int> UserIdInChat { get; set; }

    [NotMapped]
    public byte[] ChatBytes { get; set; }

    [NotMapped]
    public List<Message>? Messages { get; set; }
}