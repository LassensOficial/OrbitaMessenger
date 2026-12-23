using MediatR;
using Domain.Entities.Chats;

namespace Application.Commands.ChatCommands;

public record GetAllChatsUserCommand(string UserSessionKey, int UserId) : IRequest<List<Chat>>;