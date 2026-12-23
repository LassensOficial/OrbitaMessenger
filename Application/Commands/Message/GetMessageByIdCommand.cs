using Domain.Entities.Messages;
using MediatR;

public record GetMessageByIdCommand(int MessageId, int ChatId, int UserId, string UserSessionKey) : IRequest<Message>;