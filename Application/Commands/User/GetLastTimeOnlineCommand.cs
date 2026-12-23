using MediatR;

public record GetLastTimeOnlineCommand(int UserId) : IRequest<DateTime>;