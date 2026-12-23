using MediatR;

public record ExistsChatCommand(List<int> UsersIdInChat) : IRequest<bool>;