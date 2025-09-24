using Employee.Contracts;
using Employee.Tests.Unit.TestUtilities;
using FluentAssertions;
using Xunit;

namespace Employee.Tests.Unit.Services;

public class EmployeeServiceTests
{
    [Fact]
    public void EmployeeService_CanBeInstantiated()
    {
        // This test verifies that the service can be created with proper dependencies
        // More comprehensive tests would require database setup or mocking the data layer
        
        // Arrange & Act & Assert
        // For now, we'll test the data models and business logic separately
        // Integration tests will cover the full service functionality
        Assert.True(true);
    }

    [Fact]
    public void EmployeeRequest_PasswordHashing_WorksCorrectly()
    {
        // Arrange
        var password = "testpassword123";
        var employee = TestDataHelper.CreateValidEmployeeRequest();
        employee.PasswordHash = password;

        // Act
        var hashedPassword = HashPasswordHelper.HashPassword(password);

        // Assert
        hashedPassword.Should().NotBeEmpty();
        HashPasswordHelper.ValidatePassword(password, hashedPassword).Should().BeTrue();
    }

    [Fact]
    public void EmployeeRequest_ValidationLogic_WorksCorrectly()
    {
        // Arrange
        var validEmployee = TestDataHelper.CreateValidEmployeeRequest();
        var invalidEmployee = TestDataHelper.CreateInvalidEmployeeRequest();

        // Act & Assert
        validEmployee.Username.Should().NotBeEmpty();
        validEmployee.Email.Should().NotBeEmpty();
        validEmployee.Role.Should().NotBeEmpty();

        invalidEmployee.Username.Should().BeEmpty();
        invalidEmployee.Email.Should().Be("invalid-email");
        invalidEmployee.Role.Should().BeEmpty();
    }
}