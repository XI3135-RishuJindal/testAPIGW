using ApiGateway.Services;
using ApiGateway.Models;
using Xunit;

namespace ApiGateway.Tests.Services
{
    /// <summary>
    /// Unit tests for ApiGatewayService
    /// </summary>
    public class ApiGatewayServiceTests
    {
        [Fact]
        public async Task ProcessRequestAsync_ShouldReturnStaticResponse()
        {
            // Arrange
            var service = new ApiGatewayService();

            // Act
            var result = await service.ProcessRequestAsync();

            // Assert
            Assert.NotNull(result);
            Assert.IsType<StaticResponse>(result);
            Assert.False(string.IsNullOrEmpty(result.Message));
            Assert.Equal("Hello from API Gateway! This is a static response for testing layered architecture.", result.Message);
        }
    }
}