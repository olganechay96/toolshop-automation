using Microsoft.Extensions.DependencyInjection;
using Toolshop.Core;
using Toolshop.Core.Api;
using Toolshop.Core.Dto;
using Toolshop.Core.TestData;

namespace Toolshop.Tests.Api;

public class UsersApiTests : BaseApiTest
{
    private RegisterUserRequest _user = null!;

    [OneTimeSetUp]
    public async Task CreateTestUser()
    {
        _user = UserFactory.NewCustomer();

        var session = GlobalSetup.Services.GetRequiredService<BrowserSession>();
        await using var guest = await session.NewApiContextAsync();
        await new UsersClient(guest).RegisterAsync(_user);
    }
    
    [Test]
    public async Task GetMe_WithToken_ReturnsCurrentUser()
    {
        var token = await new UsersClient(Request).LoginAsync(_user.Email, _user.Password);
        var authed = await CreateAuthorizedRequestAsync(token);
        var response = await new UsersClient(authed).GetMeResponseAsync();
        
        Assert.That(response.Status, Is.EqualTo(200));      
        
        var user = await response.JsonAsync<UserDto>();
        Assert.That(user?.Email, Is.EqualTo(_user.Email));
    }

    [Test]
    public async Task GetMe_WithoutToken_ReturnsUnauthorized()
    {
        var response = await new UsersClient(Request).GetMeResponseAsync();
        Assert.That(response.Status, Is.EqualTo(401));
    }
}