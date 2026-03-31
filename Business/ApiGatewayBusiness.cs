using ApiGateway.Models;
using ApiGateway.Services;

namespace ApiGateway.Business
{
    /// <summary>
    /// Business logic implementation for API Gateway operations
    /// </summary>
    public class ApiGatewayBusiness : IApiGatewayBusiness
    {
        private readonly IApiGatewayService _apiGatewayService;

        /// <summary>
        /// Initializes a new instance of the ApiGatewayBusiness class
        /// </summary>
        /// <param name="apiGatewayService">The API Gateway service dependency</param>
        public ApiGatewayBusiness(IApiGatewayService apiGatewayService)
        {
            _apiGatewayService = apiGatewayService ?? throw new ArgumentNullException(nameof(apiGatewayService));
        }

        /// <summary>
        /// Handles business logic for processing gateway requests
        /// </summary>
        /// <param name="requestData">The incoming request data (can be any object)</param>
        /// <returns>A static response object</returns>
        public async Task<StaticResponse> HandleRequestAsync(object? requestData = null)
        {
            // Business logic layer - in this simple case, we just delegate to the service
            // In a more complex scenario, this layer would contain validation, 
            // business rules, orchestration, etc.
            
            var response = await _apiGatewayService.ProcessRequestAsync();
            
            // Could add business logic here such as:
            // - Request validation
            // - Business rule enforcement
            // - Response transformation
            // - Logging business events
            
            return response;
        }
    }
}