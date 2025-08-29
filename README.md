# Clean Architecture .NET 8 Web API with Serilog

This is a clean architecture solution for a .NET 8 Web API project with Serilog integration. The project follows clean architecture principles and includes features for prompt management and user management with JWT authentication.

## Project Structure

- **API**: Controllers and API-specific configurations
- **Application**: Business logic, MediatR commands/queries
- **Domain**: Entities
- **Infrastructure**: DB context, repositories, JWT configuration, Serilog integration
- **Core.Logging**: Centralized, reusable logging setup

## Features

- **Prompt Management**: CRUD operations for prompts
- **User Management**: CRUD operations with JWT authentication
- **Logging**: Structured logging with Serilog
- **In-Memory Database**: Entity Framework Core InMemory provider
- **Clean Architecture**: Separation of concerns and dependencies flowing inward

## Getting Started

### Prerequisites

- .NET 8 SDK
- Visual Studio 2022 or Visual Studio Code

### Setup Instructions

1. **Clone the repository**:
   ```bash
   git clone https://your-repository-url.git
   cd CleanArchitectureAPI
   ```

2. **Build the solution**:
   ```bash
   dotnet build
   ```

3. **Run the API**:
   ```bash
   cd API
   dotnet run
   ```

The API will start with an in-memory database that is seeded with initial data. You can access the Swagger UI at `https://localhost:5001/swagger` or `http://localhost:5000/swagger` to test the endpoints.

## Authentication

The API uses JWT Bearer Authentication. To access protected endpoints:

1. Register a new user or use the seeded users:
   - Username: `admin`, Password: `Admin123!`
   - Username: `user`, Password: `User123!`

2. Obtain a JWT token by calling the `/api/auth/login` endpoint with valid credentials.

3. Include the token in the Authorization header for subsequent requests:
   ```
   Authorization: Bearer your_token_here
   ```

## Logging

Serilog is configured to log to both console and rolling files:

- Console logs show in the terminal window
- File logs are stored in the `logs` directory with daily rolling files

The logging setup is managed in the `Core.Logging` project, which can be easily integrated into other microservices.

## License

This project is licensed under the MIT License.
