using Microsoft.Playwright;
using Toolshop.Core.Dto;

namespace Toolshop.Core.Api;

public class UsersClient
{
    private readonly IAPIRequestContext _request;

    public UsersClient(IAPIRequestContext request)
    {
        _request = request;
    }

    public async Task RegisterAsync(RegisterUserRequest user)
    {
        var response = await _request.PostAsync("/users/register", new() { DataObject = user});

        if (!response.Ok)
        {
            var body = await response.TextAsync();
            throw new InvalidOperationException(
                $"POST /users/register failed with status {response.Status}: {body}");
        }
    }

    public async Task<string> LoginAsync(string email, string password)
    {
        var response = await _request.PostAsync("/users/login", new() { DataObject = new LoginRequest
        {
            Email = email,
            Password = password
        }
        });

        if (!response.Ok)
        {
            var body = await response.TextAsync();
            throw new InvalidOperationException(
                $"POST /users/login failed with status {response.Status}: {body}");
        }

        var loginResponse = await response.JsonAsync<LoginResponse>() ?? throw new InvalidOperationException("POST /users/login returned empty body");
        
        return loginResponse.AccessToken;
    }

    public async Task<IAPIResponse> GetMeResponseAsync()
    {
        return await _request.GetAsync("/users/me");
    }
}