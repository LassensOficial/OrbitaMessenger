using Application.Interfaces.UserInterface;
using MediatR;

public class GetLastTimeOnlineCommandHandler(IUserRepository userRepository) : IRequestHandler<GetLastTimeOnlineCommand, DateTime>
{
    public async Task<DateTime> Handle(GetLastTimeOnlineCommand command, CancellationToken cnacellationToken)
    {
        return await userRepository.GetLastTimeOnlineByIdAsync(command.UserId);
    }
}