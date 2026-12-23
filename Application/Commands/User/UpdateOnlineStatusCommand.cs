using MediatR;

namespace Application.Commands.UserCommands;

public record UpdateOnlineStatusCommand(string UserSessionKey) : IRequest;