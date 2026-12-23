using Application.Interfaces.UserInterface;
using MediatR;

public class GetUserNameByIdCommandHandler(IUserRepository userRepository) : IRequestHandler<GetUserNameByIdCommand, string>
{
    public async Task<string> Handle(GetUserNameByIdCommand command, CancellationToken cancellationToken)
    {
        return await userRepository.GetUserNameById(command.UserId);
    }
}