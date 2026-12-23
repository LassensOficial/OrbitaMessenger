using MediatR;

public class GetChatNameByIdCommandHandler(IChatRepository chatRepository) : IRequestHandler<GetChatNameByIdCommand, string>
{
    public async Task<string> Handle(GetChatNameByIdCommand command, CancellationToken cancellationToken)
    {
        return await chatRepository.GetChatNameByIdAsync(command.ChatId);
    }
}