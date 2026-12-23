using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Messages;

public class Message
{
    public int MessageId { get; set; }
    public int ChatId { get; set; }
    public int OwnerId { get; set; }
    
    public string? MessageContext { get; set; }
    public string? TypeByte { get; set; } // mp3 или mp4 или png и тд

    public bool IsByte { get; set; }
    public bool IsRead { get; set; }

    public DateTime DateSendMessage { get; set; }

    [NotMapped]
    public byte[]? MessageByte { get; set; }
}