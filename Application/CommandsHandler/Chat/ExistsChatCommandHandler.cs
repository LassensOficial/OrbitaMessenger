using MediatR;

public class ExistsChatCommandHandler(IChatRepository chatRepository) : IRequestHandler<ExistsChatCommand, bool>
{
    public async Task<bool> Handle(ExistsChatCommand command, CancellationToken cancellationToken)
    {
        return await chatRepository.ExistsChatAsync(command.UsersIdInChat);
    }
}