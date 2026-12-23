using System.Net.Cache;
using System.Net.Http.Json;
using System.Security.Cryptography;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Options;

namespace DotNetMessenger.BlazorClient.Pages;

public partial class Login
{
    public Login(IOptions<ConnectOptions> options)
    {
        _options = options.Value;
    }
    
    [Inject] public required HttpClient HttpClient { get; set; }
    [Inject] public required NavigationManager Nav { get; set; }

    private readonly ConnectOptions _options;

    private string _userTag = "";
    private string _userPassword = "";
    private string? _errorMessage;
    private bool _showPassword = false;
    private bool _isLoading = false;
    private bool _isSuccess = false;

    private async Task UserLogin()
    {
        _errorMessage = null;

        var cleanTag = _userTag?.Trim() ?? string.Empty;
        var cleanPassword = _userPassword ?? string.Empty;

        if (!cleanTag.StartsWith('@') || cleanTag.Length <= 3)
        {
            _errorMessage = "Тег должен начинаться с @ и быть длиннее 3 символов.";
            return;
        }

        if (cleanPassword.Length <= 6)
        {
            _errorMessage = "Пароль должен быть длиннее 6 символов.";
            return;
        }

        _isLoading = true;

        try
        {
            UserLoginQuery query = new(cleanTag, cleanPassword);

            var response = await HttpClient.PostAsJsonAsync(_options.EndPoints["apiLogin"], query);

            if (response.IsSuccessStatusCode)
            {
                var loginUserResponse = await response.Content.ReadFromJsonAsync<UserLoginResponse>();

                User.UserId = loginUserResponse.UserId;
                User.UserSessionKey = loginUserResponse.UserSessionKey;

                _isLoading = false;
                _isSuccess = true;

                StateHasChanged();

                await Task.Delay(2000);

                Nav.NavigateTo("messenger");
            }
            else
            {
                string ex = await response.Content.ReadAsStringAsync();

                _errorMessage = $"Ошибка: {ex}";
                _isSuccess = false;
            }
        }
        finally
        {
            _isLoading = false;
        }
    }

}

public record UserLoginQuery(string UserTag, string UserPassword);
public record UserLoginResponse(int UserId, string UserSessionKey);