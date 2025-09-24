using System.Text.Json;
using Employee.Contracts;
using Employee.Tests.Unit.TestUtilities;
using FluentAssertions;
using Xunit;

namespace Employee.Tests.Unit.Contracts;

public class LoginRequestTests
{
    [Fact]
    public void LoginRequest_DefaultValues_AreSetCorrectly()
    {
        // Act
        var loginRequest = new LoginRequest();

        // Assert
        loginRequest.EmpId.Should().Be(0);
        loginRequest.Password.Should().Be(string.Empty);
    }

    [Fact]
    public void LoginRequest_Serialization_WorksCorrectly()
    {
        // Arrange
        var loginRequest = TestDataHelper.CreateValidLoginRequest();

        // Act
        var json = JsonSerializer.Serialize(loginRequest);
        var deserializedRequest = JsonSerializer.Deserialize<LoginRequest>(json);

        // Assert
        deserializedRequest.Should().NotBeNull();
        deserializedRequest!.EmpId.Should().Be(loginRequest.EmpId);
        deserializedRequest.Password.Should().Be(loginRequest.Password);
    }

    [Fact]
    public void LoginRequest_PropertyAssignment_WorksCorrectly()
    {
        // Arrange & Act
        var loginRequest = new LoginRequest
        {
            EmpId = 1001,
            Password = "testpassword"
        };

        // Assert
        loginRequest.EmpId.Should().Be(1001);
        loginRequest.Password.Should().Be("testpassword");
    }

    [Fact]
    public void LoginRequest_FromJson_DeserializesCorrectly()
    {
        // Arrange
        var json = """{"EmpId": 1001, "Password": "testpassword"}""";

        // Act
        var loginRequest = JsonSerializer.Deserialize<LoginRequest>(json);

        // Assert
        loginRequest.Should().NotBeNull();
        loginRequest!.EmpId.Should().Be(1001);
        loginRequest.Password.Should().Be("testpassword");
    }
}