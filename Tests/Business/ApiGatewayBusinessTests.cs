using ApiGateway.Business;
using ApiGateway.Models;
using ApiGateway.Services;
using Moq;
using Xunit;

namespace ApiGateway.Tests.Business
{
    /// <summary>
    /// Unit tests for ApiGatewayBusiness
    /// </summary>
    public class ApiGatewayBusinessTests
    {
        private readonly Mock<IApiGatewayService> _mockApiGatewayService;
        private readonly ApiGatewayBusiness _apiGatewayBusiness;

        public ApiGatewayBusinessTests()
        {
            _mockApiGatewayService = new Mock<IApiGatewayService>();
            _apiGatewayBusiness = new ApiGatewayBusiness(_mockApiGatewayService.Object);
        }

        [Fact]
        public async Task HandleRequestAsync_ShouldCallServiceAndReturnResponse()
        {
            // Arrange
            var expectedResponse = new StaticResponse { Message = "Test message" };
            _mockApiGatewayService.Setup(s => s.ProcessRequestAsync())
                .ReturnsAsync(expectedResponse);

            // Act
            var result = await _apiGatewayBusiness.HandleRequestAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(expectedResponse.Message, result.Message);
            _mockApiGatewayService.Verify(s => s.ProcessRequestAsync(), Times.Once);
        }

        [Fact]
        public async Task HandleRequestAsync_WithRequestData_ShouldCallServiceAndReturnResponse()
        {
            // Arrange
            var requestData = new { TestProperty = "TestValue" };
            var expectedResponse = new StaticResponse { Message = "Test message" };
            _mockApiGatewayService.Setup(s => s.ProcessRequestAsync())
                .ReturnsAsync(expectedResponse);

            // Act
            var result = await _apiGatewayBusiness.HandleRequestAsync(requestData);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(expectedResponse.Message, result.Message);
            _mockApiGatewayService.Verify(s => s.ProcessRequestAsync(), Times.Once);
        }

        [Fact]
        public void Constructor_WithNullService_ShouldThrowArgumentNullException()
        {
            // Act & Assert
            Assert.Throws<ArgumentNullException>(() => new ApiGatewayBusiness(null!));
        }
    }
}