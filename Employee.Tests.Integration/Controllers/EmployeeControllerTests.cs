using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Employee.Contracts;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace Employee.Tests.Integration.Controllers;

public class EmployeeControllerTests : IClassFixture<CustomWebApplicationFactory<Program>>
{
    private readonly CustomWebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;

    public EmployeeControllerTests(CustomWebApplicationFactory<Program> factory)
    {
        _factory = factory;
        _client = _factory.CreateClient();
    }

    private async Task<string> GetAuthTokenAsync(int empId = 1, string password = "admin123")
    {
        var loginRequest = new LoginRequest { EmpId = empId, Password = password };
        var json = JsonSerializer.Serialize(loginRequest);
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        
        var response = await _client.PostAsync("/auth/login", content);
        var responseContent = await response.Content.ReadAsStringAsync();
        
        using var document = JsonDocument.Parse(responseContent);
        return document.RootElement.GetProperty("token").GetString()!;
    }

    [Fact]
    public async Task GetAllEmployees_WithAdminToken_ReturnsOk()
    {
        // Arrange
        var token = await GetAuthTokenAsync(1, "admin123"); // Admin user
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        // Act
        var response = await _client.GetAsync("/employees");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task GetAllEmployees_WithoutToken_ReturnsUnauthorized()
    {
        // Act
        var response = await _client.GetAsync("/employees");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task GetEmployeeById_WithValidId_ReturnsOk()
    {
        // Arrange
        var token = await GetAuthTokenAsync(1, "admin123");
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        // Act
        var response = await _client.GetAsync("/employees/2");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task GetEmployeeById_WithInvalidId_ReturnsNotFound()
    {
        // Arrange
        var token = await GetAuthTokenAsync(1, "admin123");
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        // Act
        var response = await _client.GetAsync("/employees/9999");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task CreateEmployee_WithAdminToken_ReturnsCreated()
    {
        // Arrange
        var token = await GetAuthTokenAsync(1, "admin123"); // Admin user
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var newEmployee = new EmployeeRequest
        {
            Username = "newuser",
            Email = "newuser@company.com",
            Role = "Employee",
            PasswordHash = "password123"
        };

        var json = JsonSerializer.Serialize(newEmployee);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        // Act
        var response = await _client.PostAsync("/employees", content);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);
    }

    [Fact]
    public async Task CreateEmployee_WithoutPassword_ReturnsBadRequest()
    {
        // Arrange
        var token = await GetAuthTokenAsync(1, "admin123");
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var newEmployee = new EmployeeRequest
        {
            Username = "newuser",
            Email = "newuser@company.com",
            Role = "User",
            PasswordHash = "" // Empty password
        };

        var json = JsonSerializer.Serialize(newEmployee);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        // Act
        var response = await _client.PostAsync("/employees", content);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }
}