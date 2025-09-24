using System.Text.Json;
using Employee.Contracts;
using Employee.Tests.Unit.TestUtilities;
using FluentAssertions;
using Xunit;

namespace Employee.Tests.Unit.Contracts;

public class EmployeeRequestTests
{
    [Fact]
    public void EmployeeRequest_DefaultValues_AreSetCorrectly()
    {
        // Act
        var employee = new EmployeeRequest();

        // Assert
        employee.EmpId.Should().Be(0);
        employee.Username.Should().Be(string.Empty);
        employee.Email.Should().Be(string.Empty);
        employee.Role.Should().Be(string.Empty);
        employee.PasswordHash.Should().Be(string.Empty);
        employee.CreatedAt.Should().Be(default(DateTime));
    }

    [Fact]
    public void EmployeeRequest_Serialization_WorksCorrectly()
    {
        // Arrange
        var employee = TestDataHelper.CreateValidEmployeeRequest();

        // Act
        var json = JsonSerializer.Serialize(employee);
        var deserializedEmployee = JsonSerializer.Deserialize<EmployeeRequest>(json);

        // Assert
        deserializedEmployee.Should().NotBeNull();
        deserializedEmployee!.EmpId.Should().Be(employee.EmpId);
        deserializedEmployee.Username.Should().Be(employee.Username);
        deserializedEmployee.Email.Should().Be(employee.Email);
        deserializedEmployee.Role.Should().Be(employee.Role);
    }

    [Fact]
    public void EmployeeRequest_JsonPropertyName_MapsPasswordCorrectly()
    {
        // Arrange
        var json = """{"Password": "testpassword", "EmpId": 1001, "Username": "test", "Email": "test@test.com", "Role": "User"}""";

        // Act
        var employee = JsonSerializer.Deserialize<EmployeeRequest>(json);

        // Assert
        employee.Should().NotBeNull();
        employee!.PasswordHash.Should().Be("testpassword");
    }

    [Fact]
    public void EmployeeRequest_PropertyAssignment_WorksCorrectly()
    {
        // Arrange & Act
        var employee = new EmployeeRequest
        {
            EmpId = 1001,
            Username = "testuser",
            Email = "test@company.com",
            Role = "Admin",
            PasswordHash = "hashedpassword",
            CreatedAt = DateTime.Now
        };

        // Assert
        employee.EmpId.Should().Be(1001);
        employee.Username.Should().Be("testuser");
        employee.Email.Should().Be("test@company.com");
        employee.Role.Should().Be("Admin");
        employee.PasswordHash.Should().Be("hashedpassword");
        employee.CreatedAt.Should().BeCloseTo(DateTime.Now, TimeSpan.FromSeconds(1));
    }
}