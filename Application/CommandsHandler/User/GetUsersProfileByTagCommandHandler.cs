using Application.Interfaces.UserInterface;
using Domain.Entities.Dto.Users;
using Domain.Entities.Users;
using Mapster;
using MediatR;

public class GetUsersProfileByTagCommandHandler(IUserRepository userRepository) : IRequestHandler<GetUsersProfileByTagCommand, List<UserProfileDto>>
{
    public async Task<List<UserProfileDto>> Handle(GetUsersProfileByTagCommand command, CancellationToken cancellationToken)
    {
        List<User> users = await userRepository.GetUsersProfileByTagAsync(command.UserTag.ToLower());

        return (users.Adapt<List<UserProfileDto>>());
    }
}