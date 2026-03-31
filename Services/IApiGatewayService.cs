using ApiGateway.Models;

namespace ApiGateway.Services
{
    /// <summary>
    /// Interface for API Gateway service operations
    /// </summary>
    public interface IApiGatewayService
    {
        /// <summary>
        /// Processes a request and returns a static response
        /// </summary>
        /// <returns>A static response object</returns>
        Task<StaticResponse> ProcessRequestAsync();
    }
}