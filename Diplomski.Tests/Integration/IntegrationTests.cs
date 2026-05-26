using Xunit;
using System.Net;

namespace Diplomski.Tests.Integration
{
    public class IntegrationTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly CustomWebApplicationFactory _factory;

        public IntegrationTests(CustomWebApplicationFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task GetKlubovi_ReturnsOk()
        {
            var client = _factory.CreateClient();
            var res = await client.GetAsync("/klubovi");
            Assert.Equal(HttpStatusCode.OK, res.StatusCode);
        }
    }
}
