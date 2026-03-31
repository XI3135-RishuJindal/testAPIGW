using ApiGateway.Business;
using ApiGateway.Models;
using Microsoft.AspNetCore.Mvc;

namespace ApiGateway.Controllers
{
    /// <summary>
    /// API Gateway controller for handling HTTP requests
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class GatewayController : ControllerBase
    {
        private readonly IApiGatewayBusiness _apiGatewayBusiness;
        private readonly ILogger<GatewayController> _logger;

        /// <summary>
        /// Initializes a new instance of the GatewayController class
        /// </summary>
        /// <param name="apiGatewayBusiness">The API Gateway business logic dependency</param>
        /// <param name="logger">The logger dependency</param>
        public GatewayController(IApiGatewayBusiness apiGatewayBusiness, ILogger<GatewayController> logger)
        {
            _apiGatewayBusiness = apiGatewayBusiness ?? throw new ArgumentNullException(nameof(apiGatewayBusiness));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        /// <summary>
        /// Handles POST requests to the gateway endpoint
        /// </summary>
        /// <param name="requestData">The incoming request data (can be any JSON object)</param>
        /// <returns>A static response object</returns>
        [HttpPost]
        [ProducesResponseType(typeof(StaticResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<StaticResponse>> PostAsync([FromBody] object? requestData = null)
        {
            try
            {
                _logger.LogInformation("Processing POST request to API Gateway");
                
                var response = await _apiGatewayBusiness.HandleRequestAsync(requestData);
                
                _logger.LogInformation("Successfully processed POST request to API Gateway");
                
                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing POST request to API Gateway");
                return StatusCode(StatusCodes.Status500InternalServerError, 
                    new { message = "An error occurred while processing the request" });
            }
        }
    }
}