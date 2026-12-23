using Application.Interfaces.UserInterface;
using Domain.Entities.Dto.Users;
using Domain.Entities.Users;
using Mapster;
using MediatR;

public class GetUserProfileCommandHandler(IUserRepository userRepository, IStorageService storageService) : IRequestHandler<GetUserProfileCommand, UserProfileDto>
{
    public async Task<UserProfileDto> Handle(GetUserProfileCommand command, CancellationToken cancellationToken)
    {
        try
        {
            User user = await userRepository.GetUserByIdAsync(command.UserId);

            byte[] userBytes = await storageService.GetBytesAsync(Path.Combine("UserAvatar", $"User_{user.UserId}_.png"));

            return (user.Adapt<UserProfileDto>());
        }
        catch
        {
            throw;
        }
    }
}