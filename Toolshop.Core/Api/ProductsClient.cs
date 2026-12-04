using Microsoft.Playwright;
using Toolshop.Core.Api.DTO;

namespace Toolshop.Core.Api;

public class ProductsClient
{
    private readonly IAPIRequestContext _request;

    public ProductsClient(IAPIRequestContext request)
    {
        _request = request;
    }

    public Task<IAPIResponse> GetProductByIdResponseAsync(string id)
        => _request.GetAsync($"/products/{id}");

    public Task<IAPIResponse> GetProductsResponseAsync()
        => _request.GetAsync($"/products");

    public async Task<ProductDto> GetProductAsync(string id)
    {
        var response = await GetProductByIdResponseAsync(id);

        if (!response.Ok)
        {
            var body = await response.TextAsync();
            throw new InvalidOperationException(
                $"GET /products/{id} failed with status {response.Status}: {body}");
        }

        var product = await response.JsonAsync<ProductDto>();

        return product ?? throw new InvalidOperationException(
            $"GET /products/{id} returned an empty body");
    }

    public async Task<string> GetFirstProductIdAsync()
    {
        var response = await GetProductsResponseAsync();

        if (!response.Ok)
        {
            var body = await response.TextAsync();
            throw new InvalidOperationException(
                $"GET /products failed with status {response.Status}: {body}");
        }

        var products = await response.JsonAsync<PagedResponse<ProductDto>>();

        if (products is null || products.Data.Count == 0)
        {
            throw new InvalidOperationException("GET /products returned no products");
        }

        return products.Data[0].Id;
    }
}