namespace Application.Interfaces.SessionKey;

public interface ISessionKey
{
    Task<string> CreateSessionKey();
}