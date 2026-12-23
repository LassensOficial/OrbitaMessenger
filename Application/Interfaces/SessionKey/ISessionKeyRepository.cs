public interface ISessionKeyRepository
{
    Task<bool> ExistsSessionKeyAsync(string sessionKey);
}