using ApiGateway.Models;

namespace ApiGateway.Services
{
    /// <summary>
    /// Service layer implementation for API Gateway operations
    /// </summary>
    public class ApiGatewayService : IApiGatewayService
    {
        /// <summary>
        /// Processes a request and returns a static response
        /// </summary>
        /// <returns>A static response object with a predefined message</returns>
        public async Task<StaticResponse> ProcessRequestAsync()
        {
            // Simulate async operation
            await Task.Delay(1);
            
            return new StaticResponse
            {
                Message = "Hello from API Gateway! This is a static response for testing layered architecture."
            };
        }
    }
}