using ApiGateway.Business;
using ApiGateway.Controllers;
using ApiGateway.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace ApiGateway.Tests.Controllers
{
    /// <summary>
    /// Unit tests for GatewayController
    /// </summary>
    public class GatewayControllerTests
    {
        private readonly Mock<IApiGatewayBusiness> _mockApiGatewayBusiness;
        private readonly Mock<ILogger<GatewayController>> _mockLogger;
        private readonly GatewayController _controller;

        public GatewayControllerTests()
        {
            _mockApiGatewayBusiness = new Mock<IApiGatewayBusiness>();
            _mockLogger = new Mock<ILogger<GatewayController>>();
            _controller = new GatewayController(_mockApiGatewayBusiness.Object, _mockLogger.Object);
        }

        [Fact]
        public async Task PostAsync_ShouldReturnOkWithStaticResponse()
        {
            // Arrange
            var expectedResponse = new StaticResponse { Message = "Test message" };
            _mockApiGatewayBusiness.Setup(b => b.HandleRequestAsync(It.IsAny<object>()))
                .ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.PostAsync();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var response = Assert.IsType<StaticResponse>(okResult.Value);
            Assert.Equal(expectedResponse.Message, response.Message);
            _mockApiGatewayBusiness.Verify(b => b.HandleRequestAsync(It.IsAny<object>()), Times.Once);
        }

        [Fact]
        public async Task PostAsync_WithRequestData_ShouldReturnOkWithStaticResponse()
        {
            // Arrange
            var requestData = new { TestProperty = "TestValue" };
            var expectedResponse = new StaticResponse { Message = "Test message" };
            _mockApiGatewayBusiness.Setup(b => b.HandleRequestAsync(requestData))
                .ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.PostAsync(requestData);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var response = Assert.IsType<StaticResponse>(okResult.Value);
            Assert.Equal(expectedResponse.Message, response.Message);
            _mockApiGatewayBusiness.Verify(b => b.HandleRequestAsync(requestData), Times.Once);
        }

        [Fact]
        public async Task PostAsync_WhenBusinessThrowsException_ShouldReturnInternalServerError()
        {
            // Arrange
            _mockApiGatewayBusiness.Setup(b => b.HandleRequestAsync(It.IsAny<object>()))
                .ThrowsAsync(new Exception("Test exception"));

            // Act
            var result = await _controller.PostAsync();

            // Assert
            var statusCodeResult = Assert.IsType<ObjectResult>(result.Result);
            Assert.Equal(500, statusCodeResult.StatusCode);
        }

        [Fact]
        public void Constructor_WithNullBusiness_ShouldThrowArgumentNullException()
        {
            // Act & Assert
            Assert.Throws<ArgumentNullException>(() => new GatewayController(null!, _mockLogger.Object));
        }

        [Fact]
        public void Constructor_WithNullLogger_ShouldThrowArgumentNullException()
        {
            // Act & Assert
            Assert.Throws<ArgumentNullException>(() => new GatewayController(_mockApiGatewayBusiness.Object, null!));
        }
    }
}