using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Users;

public class User
{
    public int UserId { get; set; }
    
    public string UserTag { get; set; }
    public string UserName { get; set; }
    public string UserPassword { get; set; }
    public string UserSessionKey { get; set; }

    public DateTime UserCreatedAccount { get; set; }
    public DateTime TimeLastOnline { get; set; }

    [NotMapped]
    public byte[] UserByte { get; set; }
}