using Domain.Entities.Dto.Users;
using Domain.Entities.Users;

namespace Application.Interfaces.UserInterface;

public interface IUserRepository
{
    Task<bool> ExistsUserByTagAsync(string userTag);
    Task<User> AddUserAsync(User user);
    Task<bool> ExistsPasswordByTagAsync(string userTag, string userPassword);
    Task<User> GetUserByTagAsync(string userTag);
    Task<bool> ExistsBySessionKeyAsync(string userSessionKey, int userId);
    Task<List<string>> GetUsersSessionKeyByIdAsync(List<int> usersId);
    Task<User> GetUserBySessionKeyAsync(string userSessionKey);
    Task<User> GetUserByIdAsync(int userId);
    Task UpdateOnlineStatusAsync(string userSessionKey, DateTime timeOnline);
    Task<DateTime> GetLastTimeOnlineByIdAsync(int userId);
    Task<List<User>> GetUsersProfileByTagAsync(string userTag);
    Task<string> GetUserNameById(int userId);
}