using MediatR;

public record GetUserNameByIdCommand(int UserId) : IRequest<string>;