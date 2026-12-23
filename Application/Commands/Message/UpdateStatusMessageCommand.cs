using MediatR;

public record UpdateStatusMessageCommand(string UserSessionKey, int UserId, int MessageId, int ChatId) : IRequest;