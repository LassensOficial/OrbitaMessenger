using Application.Interfaces.SessionKey;
using System.Security.Cryptography;

public class GenerateSessionKey(ISessionKeyRepository sessionKeyRepository) : ISessionKey
{
    private string _alf = "QWERTYUIOPASDFGHJKLZXCVBNM1234567890qwertyuiopasdfghjklzxcvbnm!@#$%^&*";

    public async Task<string> CreateSessionKey()
    {
        bool sessionKeyFound = false;
        string sessionKey = "";

        do
        {
            sessionKey = RandomNumberGenerator.GetString(_alf, 64);

            sessionKeyFound = await sessionKeyRepository.ExistsSessionKeyAsync(sessionKey);
        }
        while (sessionKeyFound);

        return sessionKey;
    }
}