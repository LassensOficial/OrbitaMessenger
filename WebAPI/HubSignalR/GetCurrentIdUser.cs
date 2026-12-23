using Microsoft.AspNetCore.SignalR;

public class GetCurrentIdUser : IUserIdProvider
{
    public string? GetUserId(HubConnectionContext connection)
    {
        return connection.GetHttpContext()?.Request.Query["userSessionKey"];
    }
}