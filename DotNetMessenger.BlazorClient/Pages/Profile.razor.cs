using System.Net.Http.Json;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Options;

namespace DotNetMessenger.BlazorClient.Pages;

public partial class Profile
{
    [Inject] public required HttpClient HttpClient { get; set; }
    private readonly ConnectOptions _options;

    public Profile(IOptions<ConnectOptions> options)
    {
        _options = options.Value;
    }

    public async Task<UserProfile> GetUserProfile(int userId)
    {
        var response = await HttpClient.GetAsync(_options.EndPoints["apiGetUserProfile"] + $"{userId}");

        if (response.IsSuccessStatusCode)
        {
            return await response.Content.ReadFromJsonAsync<UserProfile>();
        }
        else
        {
            return new UserProfile();
        }
    }
}