using MediatR;

public record GetChatNameByIdCommand(int ChatId) : IRequest<string>;