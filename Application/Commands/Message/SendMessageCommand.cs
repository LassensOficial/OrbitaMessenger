using Domain.Entities.Messages;
using MediatR;

namespace Application.Commands.MessageCommand;

public record SendMessageCommand(Message message, List<int> UsersIdInChat) : IRequest<bool>;