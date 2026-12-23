using Domain.Entities.Messages;

public record QuerySendMessage(Message CurrentMessage, List<int> UsersIdInChat);