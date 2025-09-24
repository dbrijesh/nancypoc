using Employee.Contracts;
using Employee.Host.Validators;
using Employee.Tests.Unit.TestUtilities;
using FluentAssertions;
using Xunit;

namespace Employee.Tests.Unit.Validators;

public class ValidatorTests
{
    [Fact]
    public void LoginValidator_ValidRequest_PassesValidation()
    {
        // Arrange
        var validator = new LoginValidator();
        var request = TestDataHelper.CreateValidLoginRequest();

        // Act
        var result = validator.Validate(request);

        // Assert
        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void LoginValidator_InvalidEmpId_FailsValidation()
    {
        // Arrange
        var validator = new LoginValidator();
        var request = new LoginRequest { EmpId = 0, Password = "validpassword" };

        // Act
        var result = validator.Validate(request);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "EmpId");
    }

    [Fact]
    public void LoginValidator_EmptyPassword_FailsValidation()
    {
        // Arrange
        var validator = new LoginValidator();
        var request = new LoginRequest { EmpId = 1001, Password = "" };

        // Act
        var result = validator.Validate(request);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Password");
    }

    [Fact]
    public void EmployeeValidator_ValidRequest_PassesValidation()
    {
        // Arrange
        var validator = new EmployeeValidator();
        var request = TestDataHelper.CreateValidEmployeeRequest();

        // Act
        var result = validator.Validate(request);

        // Assert
        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void EmployeeValidator_EmptyUsername_FailsValidation()
    {
        // Arrange
        var validator = new EmployeeValidator();
        var request = TestDataHelper.CreateValidEmployeeRequest();
        request.Username = "";

        // Act
        var result = validator.Validate(request);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Username");
    }

    [Fact]
    public void EmployeeValidator_InvalidEmail_FailsValidation()
    {
        // Arrange
        var validator = new EmployeeValidator();
        var request = TestDataHelper.CreateValidEmployeeRequest();
        request.Email = "invalid-email";

        // Act
        var result = validator.Validate(request);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Email");
    }

    [Fact]
    public void EmployeeValidator_EmptyRole_FailsValidation()
    {
        // Arrange
        var validator = new EmployeeValidator();
        var request = TestDataHelper.CreateValidEmployeeRequest();
        request.Role = "";

        // Act
        var result = validator.Validate(request);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Role");
    }

    [Fact]
    public void EmployeeValidator_NewEmployeeWithoutPassword_FailsValidation()
    {
        // Arrange
        var validator = new EmployeeValidator();
        var request = TestDataHelper.CreateValidEmployeeRequest();
        request.EmpId = 0; // New employee
        request.PasswordHash = "";

        // Act
        var result = validator.Validate(request);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "PasswordHash");
    }

    [Fact]
    public void EmployeeValidator_NewEmployeeWithShortPassword_FailsValidation()
    {
        // Arrange
        var validator = new EmployeeValidator();
        var request = TestDataHelper.CreateValidEmployeeRequest();
        request.EmpId = 0; // New employee
        request.PasswordHash = "123"; // Too short

        // Act
        var result = validator.Validate(request);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "PasswordHash");
    }
}