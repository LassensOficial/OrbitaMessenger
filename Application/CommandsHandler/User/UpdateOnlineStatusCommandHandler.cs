using Application.Interfaces.UserInterface;
using MediatR;
using Application.Commands.UserCommands;

public class UpdateOnlineStatusCommandHandler(IUserRepository userRepository) : IRequestHandler<UpdateOnlineStatusCommand>
{
    public async Task Handle(UpdateOnlineStatusCommand command, CancellationToken cancellationToken)
    {
        await userRepository.UpdateOnlineStatusAsync(command.UserSessionKey, DateTime.UtcNow);
    }
}