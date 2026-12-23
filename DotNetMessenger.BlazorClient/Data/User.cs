using Microsoft.AspNetCore.SignalR.Client;

public static class User
{
    public static string UserName { get; set; }
    public static string UserTag { get; set; }
    
    public static int UserId { get; set; }
    public static string UserSessionKey { get; set; }

    public static List<Chat> chats { get; set; }
    public static List<int> ReadMessageIds { get; set; }
    public static HubConnection? Connection { get; set; }
    
    public static byte[] UserBytes { get; set; }
}