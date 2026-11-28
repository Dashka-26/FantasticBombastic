using System.Net;
using Tests.Common;
using Xunit;

namespace Api.Tests.Integration;

public sealed class ApiStartupTests(IntegrationTestWebFactory factory)
    : IClassFixture<IntegrationTestWebFactory>
{
    [Fact]
    public async Task GetSwaggerDocument_ReturnsOk()
    {
        var client = factory.CreateClient();

        var response = await client.GetAsync("/swagger/v1/swagger.json");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
}