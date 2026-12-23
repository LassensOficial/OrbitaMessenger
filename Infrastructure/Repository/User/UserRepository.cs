using Application.Interfaces.UserInterface;
using Microsoft.EntityFrameworkCore;
using Domain.Entities.Users;

public class UserRepository(ApplicationDbContext db) : IUserRepository
{
    public async Task<bool> ExistsUserByTagAsync(string userTag)
    {
        return await db.Users.AnyAsync(u => u.UserTag == userTag);
    }

    public async Task<User> AddUserAsync(User user)
    {
        await db.Users.AddAsync(user);
        await db.SaveChangesAsync();

        string userProfilePath = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        string folderPath = Path.Combine(userProfilePath, "UserAvatar");

        Directory.CreateDirectory(folderPath);

        string wayFile = Path.Combine(folderPath, $"User_{user.UserId}_.png");

        await File.WriteAllBytesAsync(wayFile, user.UserByte);

        return user;
    }

    public async Task<bool> ExistsPasswordByTagAsync(string userTag, string userPassword)
    {
        return await db.Users.AnyAsync(u => u.UserTag == userTag && u.UserPassword == userPassword);
    }

    public async Task<User> GetUserByTagAsync(string userTag)
    {
        return await db.Users.FirstAsync(u => u.UserTag == userTag);
    }

    public async Task<bool> ExistsBySessionKeyAsync(string userSessionKey, int userId)
    {
        return await db.Users.AnyAsync(u => u.UserSessionKey == userSessionKey && u.UserId == userId);
    }

    public async Task<List<string>> GetUsersSessionKeyByIdAsync(List<int> usersId)
    {
        return await db.Users.Where(u => usersId.Contains(u.UserId)).Select(u => u.UserSessionKey).ToListAsync();
    }

    public async Task<User> GetUserBySessionKeyAsync(string userSessionKey)
    {
        return await db.Users.FirstAsync(u => u.UserSessionKey == userSessionKey);
    }

    public async Task<User> GetUserByIdAsync(int userId)
    {
        return await db.Users.FirstOrDefaultAsync(u => u.UserId == userId);
    }

    public async Task UpdateOnlineStatusAsync(string userSessionKey, DateTime timeOnline)
    {
        User user = await db.Users.FirstAsync(u => u.UserSessionKey == userSessionKey);

        user.TimeLastOnline = timeOnline;

        await db.SaveChangesAsync();
    }

    public async Task<DateTime> GetLastTimeOnlineByIdAsync(int userId)
    {
        return await db.Users.AsNoTracking().Where(u => u.UserId == userId).Select(u => u.TimeLastOnline).FirstOrDefaultAsync();
    }

    public async Task<List<User>> GetUsersProfileByTagAsync(string userTag)
    {
        return await db.Users.Where(u => u.UserTag.Contains(userTag)).ToListAsync();
    }
    
    public async Task<string> GetUserNameById(int userId)
    {
        return await db.Users.Where(u => u.UserId == userId).Select(u => u.UserName).FirstOrDefaultAsync();
    }
}