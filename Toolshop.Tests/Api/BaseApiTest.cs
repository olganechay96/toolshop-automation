using Microsoft.Extensions.DependencyInjection;
using Microsoft.Playwright;
using Toolshop.Core;
using Toolshop.Core.Api;

namespace Toolshop.Tests.Api;

public abstract class BaseApiTest
{
    private IAPIRequestContext _request = null!;
    private IAPIRequestContext? _authRequest;
    protected IAPIRequestContext Request => _request;
    protected ProductsClient Products => new(Request);

    [SetUp]
    public async Task SetUp()
    {
        var session = GlobalSetup.Services.GetRequiredService<BrowserSession>();

        _request = await session.NewApiContextAsync();
    }

    [TearDown]
    public async Task TearDown()
    {
        if (_request is not null) await _request.DisposeAsync();

        if (_authRequest is not null)
        {
            await _authRequest.DisposeAsync();
            _authRequest = null;
        }
    }

    protected async Task<IAPIRequestContext> CreateAuthorizedRequestAsync(string token)
    {
        var session = GlobalSetup.Services.GetRequiredService<BrowserSession>();

        _authRequest = await session.NewApiContextAsync(token);

        return _authRequest;
    }

}