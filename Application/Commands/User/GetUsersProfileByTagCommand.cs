using Domain.Entities.Dto.Users;
using MediatR;

public record GetUsersProfileByTagCommand(string UserTag) : IRequest<List<UserProfileDto>>;