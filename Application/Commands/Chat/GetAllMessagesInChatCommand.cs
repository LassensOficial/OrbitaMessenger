using Domain.Entities.Chats;
using Domain.Entities.Messages;
using MediatR;

namespace Application.Commands.ChatCommands;

public record GetAllMessagesInChatCommand(string UserSessionKey, int ChatId, int UserId) : IRequest<List<Message>>;