namespace ApiGateway.Models
{
    /// <summary>
    /// Represents a static response returned by the API Gateway
    /// </summary>
    public class StaticResponse
    {
        /// <summary>
        /// Static message returned by the service
        /// </summary>
        public string Message { get; set; } = string.Empty;
    }
}