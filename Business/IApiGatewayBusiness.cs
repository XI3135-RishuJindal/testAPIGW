using ApiGateway.Models;

namespace ApiGateway.Business
{
    /// <summary>
    /// Interface for API Gateway business logic operations
    /// </summary>
    public interface IApiGatewayBusiness
    {
        /// <summary>
        /// Handles business logic for processing gateway requests
        /// </summary>
        /// <param name="requestData">The incoming request data (can be any object)</param>
        /// <returns>A static response object</returns>
        Task<StaticResponse> HandleRequestAsync(object? requestData = null);
    }
}