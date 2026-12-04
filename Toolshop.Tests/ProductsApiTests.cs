using Toolshop.Core.Api;

namespace Toolshop.Tests;

public class ProductsApiTests : BaseApiTest
{
    [Test]
    public async Task GetProductByExistingId_ReturnsValidProduct()
    {
        var productApiClient = new ProductsClient(Request);
        var expectedProductId = await Products.GetFirstProductIdAsync();
        var product = await productApiClient.GetProductAsync(expectedProductId);


        Assert.Multiple(() =>
        {
            Assert.That(product.Id, Is.EqualTo(expectedProductId));
            Assert.That(product.Name, Is.Not.Empty);
            Assert.That(product.Price, Is.GreaterThan(0));
        });
    }

    [Test]
    public async Task GetProductByNotExistingId_ReturnsNotFound()
    {
        var response = await Products.GetProductByIdResponseAsync("does-not-exist");
        var error = await response.JsonAsync<ErrorResponse>();

        Assert.Multiple(() =>
        {
            Assert.That(response.Status, Is.EqualTo(404));
            Assert.That(error!.Message, Is.EqualTo("Requested item not found"));
        });
    }
}