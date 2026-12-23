using MediatR;
using Domain.Entities.Dto.Users;

public record GetUserProfileCommand(int UserId) : IRequest<UserProfileDto>;