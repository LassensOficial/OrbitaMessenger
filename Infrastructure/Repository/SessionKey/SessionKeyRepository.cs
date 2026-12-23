using Microsoft.EntityFrameworkCore;

public class SessionKeyRepository(ApplicationDbContext db) : ISessionKeyRepository
{
    public async Task<bool> ExistsSessionKeyAsync(string sessionKey)
    {
        return await db.Users.AnyAsync(u => u.UserSessionKey == sessionKey);
    }
}