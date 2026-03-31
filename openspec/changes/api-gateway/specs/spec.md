```markdown
# Specifications for API Gateway

## Purpose
The API Gateway serves as a minimal .NET Core Web API for testing purposes, demonstrating a layered architecture.

### Requirement
- The service shall provide one POST endpoint.

#### Scenario
**Given** the API Gateway is running,  
**When** a POST request is made to the endpoint,  
**Then** the service shall return a static response.

## Technologies
- C# with .NET Core Web API

## Components
- **ApiGatewayController**: Handles incoming HTTP requests.
- **ApiGatewayBusiness**: Contains business logic.
- **ApiGatewayService**: Provides the service layer for processing requests.

## APIs
### POST /api/gateway
- **Purpose**: To receive a request and return a static response.
- **Inputs**: 
  - Request body: JSON object (details not specified, as it returns a static response).
- **Outputs**: 
  - Response: JSON object with a static message.

## Data Models
- **StaticResponse**
  - `message`: string (static message returned by the service)

## Interactions with Dependencies
- No external services or data stores are involved.
```