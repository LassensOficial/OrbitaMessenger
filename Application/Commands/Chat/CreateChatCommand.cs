using MediatR;

public record CreateChatCommand(List<int> UsersIdInChat, string ChatName, bool IsGroup, byte[]? ChatImage) : IRequest<bool>;