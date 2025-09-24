# MyEmployeeApi - ASP.NET Core REST API

A complete .NET 8 solution implementing an ASP.NET Core REST API with JWT authentication, role-based authorization, Dapper SQL Server data access, and built-in dependency injection.

## Solution Structure

### Employee.Contracts (Class Library)
- **EmployeeRequest.cs**: Employee data model with JSON property mapping
- **LoginRequest.cs**: Login credentials model
- **HashPasswordHelper.cs**: SHA256 password hashing utilities

### Employee.Services (Class Library)
- **DapperBase/DapperBase.cs**: Generic base class for async Dapper operations
- **DbConnectionFactory.cs**: SQL Server connection factory with error handling
- **Service/IEmployeeService.cs & EmployeeService.cs**: Employee business logic
- **AuthService/IJwtTokenService.cs & JwtTokenService.cs**: JWT token generation and validation

### Employee.Host (ASP.NET Core Web API)
- **Controllers/**: ASP.NET Core controllers for API endpoints
  - **AuthController.cs**: Authentication endpoints (`/auth/login`)
  - **EmployeeController.cs**: Employee CRUD endpoints (`/employees`)
  - **HomeController.cs**: Root endpoint
- **Validators/**: FluentValidation validators
- **Program.cs**: ASP.NET Core configuration and dependency injection

### Employee.Tests.Unit (Unit Test Project)
- **Contracts/**: Tests for data models and utilities
- **Services/**: Tests for business logic and JWT services
- **Host/**: Tests for validators and Nancy components
- **TestUtilities/**: Test data helpers and utilities

### Employee.Tests.Integration (Integration Test Project)
- **Modules/**: End-to-end API endpoint tests using Nancy.Testing
- **TestUtilities/**: Integration test helpers and bootstrappers

## Database Setup

1. Create a SQL Server database named `EmployeeDb`
2. Run the provided SQL script to create the Employees table:

```sql
CREATE TABLE [dbo].[Employees](
    [EmpId] [int] IDENTITY(1001,1) PRIMARY KEY,
    [Username] nvarchar(255) NOT NULL,
    [PasswordHash] nvarchar(255) NOT NULL,
    [Email] nvarchar(255) NOT NULL,
    [Role] nvarchar(50) NOT NULL,
    [CreatedAt] DATETIME NOT NULL DEFAULT GETDATE()
);
```

3. Update the connection string in `Employee.Host/appsettings.json`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Your SQL Server Connection String Here"
  }
}
```

## Configuration

### JWT Settings
Update the following settings in `Employee.Host/appsettings.json`:

```json
{
  "Jwt": {
    "Secret": "YourSecretKeyHere",
    "Issuer": "MyEmployeeApi",
    "Audience": "MyEmployeeApi",
    "TokenExpiryMinutes": "60"
  }
}
```

**Important**: Change the `JwtSecret` to a secure, randomly generated key in production.

## Building and Running

1. Ensure you have .NET 8 SDK installed
2. Open the solution in Visual Studio or your preferred IDE
3. Restore NuGet packages: `dotnet restore`
4. Build the solution: `dotnet build`
5. Run the application: `dotnet run --project Employee.Host`
6. The API will be available at: https://localhost:5001 or http://localhost:5000
7. Swagger UI is available at: https://localhost:5001/swagger

## API Endpoints

### Authentication
- **POST** `/auth/login` - Authenticate with EmpId and Password

### Employees (Protected)
- **GET** `/employees` - Get all employees (Admin only)
- **GET** `/employees/{id}` - Get employee by ID (Admin and User)
- **POST** `/employees` - Create new employee (Admin only)

### Authorization Roles
- **Admin**: Full access to all endpoints
- **User**: Read-only access to individual employee records

## Testing the API

### 1. Setup Test Data
Run the DatabaseSchema.sql script which includes sample users:
- Admin user: EmpId = 1001, Password = "secret"
- Regular user: EmpId = 1002, Password = "secret"

### 2. Authentication Flow

#### Login Request:
```bash
POST https://localhost:44313/auth/login
Content-Type: application/json

{
    "EmpId": 1001,
    "Password": "secret"
}
```

#### Login Response:
```json
{
    "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
    "employee": {
        "empId": 1001,
        "username": "admin",
        "email": "admin@company.com",
        "role": "Admin"
    }
}
```

### 3. Using Protected Endpoints

Include the JWT token in the Authorization header:
```bash
Authorization: Bearer {your-jwt-token-here}
```

#### Get All Employees (Admin only):
```bash
GET https://localhost:44313/employees
Authorization: Bearer {token}
```

#### Get Employee by ID:
```bash
GET https://localhost:44313/employees/1001
Authorization: Bearer {token}
```

#### Create Employee (Admin only):
```bash
POST https://localhost:44313/employees
Authorization: Bearer {token}
Content-Type: application/json

{
    "Username": "newuser",
    "Password": "password123",
    "Email": "newuser@company.com",
    "Role": "User"
}
```

## Security Features

- **Password Security**: SHA256 hashing with Base64 encoding
- **JWT Authentication**: Stateless token-based authentication
- **Role-based Authorization**: Admin and User role restrictions
- **Parameterized Queries**: SQL injection prevention
- **Configuration-based Secrets**: No hardcoded sensitive values

## Error Handling

The API returns appropriate HTTP status codes:
- **200**: Success
- **201**: Created
- **400**: Bad Request (validation errors)
- **401**: Unauthorized
- **403**: Forbidden
- **404**: Not Found
- **500**: Internal Server Error

## Package Versions

All packages are updated to .NET 8 compatible versions:
- ASP.NET Core 8.0
- Dapper 2.1.35
- Microsoft.Data.SqlClient 5.2.2
- FluentValidation.AspNetCore 11.3.0
- System.IdentityModel.Tokens.Jwt 8.1.2
- xUnit 2.9.2 (for testing)
- And more (see .csproj files)

## Testing

### Running Tests

1. **Setup Test Database**:
   ```sql
   CREATE DATABASE EmployeeDbTest;
   -- Run DatabaseSchema.sql on the test database
   ```

2. **Update Test Configuration**:
   - Update connection strings in test App.config files
   - Ensure test database has sample data

3. **Run Tests**:
   ```bash
   # Build solution
   dotnet build
   
   # Run all tests
   dotnet test
   
   # Run tests with coverage
   dotnet test --collect:"XPlat Code Coverage"
   
   # Or use Visual Studio Test Explorer
   ```

### Test Coverage

- **Unit Tests**: Password hashing, JWT tokens, validation, data models, services
- **Integration Tests**: API endpoints, authentication, authorization using ASP.NET Core Test Host
- **Total Coverage**: All major functionality and edge cases with xUnit and FluentAssertions

See `TestDocumentation.md` for detailed test specifications and coverage reports.

## Development Notes

- All database operations are async using Dapper
- JWT tokens contain EmpId, Username, and Role claims
- Password validation compares hashed values
- Connection string and JWT configuration are validated at startup
- ASP.NET Core controllers use attribute-based routing and built-in dependency injection
- Comprehensive test suite with xUnit ensures reliability and security
- Swagger/OpenAPI documentation available in development mode
- Uses .NET 8 features including nullable reference types and file-scoped namespaces