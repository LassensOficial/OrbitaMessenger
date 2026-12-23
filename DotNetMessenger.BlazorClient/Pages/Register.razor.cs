using System.Net.Cache;
using System.Net.Http.Json;
using System.Security.Cryptography;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Options;

namespace DotNetMessenger.BlazorClient.Pages;

public partial class Register
{
    [Inject] public required NavigationManager Nav { get; set; }
    [Inject] public required HttpClient HttpClient { get; set; }

    private string _username = "";
    private string _userTag = "";
    // private string _email = "";
    private string _userPassword = "";
    private string? _errorMessage;
    private bool _showPassword = false;
    private bool _isLoading = false;
    private bool _isSuccess = false;

    private ConnectOptions _options;

    public Register(IOptions<ConnectOptions> options)
    {
        _options = options.Value; 
    }

    private async Task UserRegisterAsync()
    {
        _errorMessage = null;

        var cleanName = _username?.Trim() ?? string.Empty;
        var cleanTag = _userTag?.Trim() ?? string.Empty;
        var cleanPassword = _userPassword ?? string.Empty;

        if (cleanName.Length <= 1)
        {
            _errorMessage = "Ник должен быть длиннее 1 символа.";
            return;
        }

        if (!cleanTag.StartsWith('@') || cleanTag.Length <= 3)
        {
            _errorMessage = "Тег должен начинаться с @ и быть длиннее 3 символов (например, @alex).";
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
            UserRegisterQuery query = new(cleanName, cleanTag, cleanPassword);

            var response = await HttpClient.PostAsJsonAsync(_options.EndPoints["apiRegister"], query);

            if (response.IsSuccessStatusCode)
            {
                UserRegisterResponse userRegisterResponse = await response.Content.ReadFromJsonAsync<UserRegisterResponse>();

                User.UserId = userRegisterResponse.UserId;
                User.UserSessionKey = userRegisterResponse.UserSessionKey;

                _isLoading = false;
                _isSuccess = true;

                StateHasChanged();

                await Task.Delay(2000);

                Nav.NavigateTo("messenger");
            }
            else
            {
                string ex = await response.Content.ReadFromJsonAsync<string>() ?? await response.Content.ReadAsStringAsync();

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

public record UserRegisterQuery(string UserName, string UserTag, string UserPassword);
public record UserRegisterResponse(int UserId, string UserSessionKey);