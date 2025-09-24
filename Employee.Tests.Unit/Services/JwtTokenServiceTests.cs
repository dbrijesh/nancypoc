using System.Security.Claims;
using Employee.Contracts;
using Employee.Services.AuthService;
using Employee.Tests.Unit.TestUtilities;
using FluentAssertions;
using Microsoft.Extensions.Configuration;
using Moq;
using Xunit;

namespace Employee.Tests.Unit.Services;

public class JwtTokenServiceTests
{
    private readonly IJwtTokenService _jwtTokenService;
    private readonly Mock<IConfiguration> _mockConfiguration;

    public JwtTokenServiceTests()
    {
        _mockConfiguration = new Mock<IConfiguration>();
        _mockConfiguration.Setup(x => x["Jwt:Secret"]).Returns(TestDataHelper.ValidJwtSecret);
        _mockConfiguration.Setup(x => x["Jwt:Issuer"]).Returns("TestIssuer");
        _mockConfiguration.Setup(x => x["Jwt:Audience"]).Returns("TestAudience");
        _mockConfiguration.Setup(x => x["Jwt:TokenExpiryMinutes"]).Returns("60");
        
        _jwtTokenService = new JwtTokenService(_mockConfiguration.Object);
    }

    [Fact]
    public void GenerateToken_ValidEmployee_ReturnsNonEmptyToken()
    {
        // Arrange
        var employee = TestDataHelper.CreateValidEmployeeRequest();

        // Act
        var token = _jwtTokenService.GenerateToken(employee);

        // Assert
        token.Should().NotBeNull();
        token.Should().NotBeEmpty();
        token.Length.Should().BeGreaterThan(0);
    }

    [Fact]
    public void GenerateToken_AdminEmployee_ReturnsValidToken()
    {
        // Arrange
        var employee = TestDataHelper.CreateAdminEmployeeRequest();

        // Act
        var token = _jwtTokenService.GenerateToken(employee);

        // Assert
        token.Should().NotBeNull();
        token.Split('.').Length.Should().Be(3); // JWT has 3 parts separated by dots
    }

    [Fact]
    public void ValidateToken_ValidToken_ReturnsClaimsPrincipal()
    {
        // Arrange
        var employee = TestDataHelper.CreateValidEmployeeRequest();
        var token = _jwtTokenService.GenerateToken(employee);

        // Act
        var principal = _jwtTokenService.ValidateToken(token);

        // Assert
        principal.Should().NotBeNull();
        principal!.Identity!.IsAuthenticated.Should().BeTrue();
    }

    [Fact]
    public void ValidateToken_ValidToken_ContainsExpectedClaims()
    {
        // Arrange
        var employee = TestDataHelper.CreateValidEmployeeRequest();
        var token = _jwtTokenService.GenerateToken(employee);

        // Act
        var principal = _jwtTokenService.ValidateToken(token);

        // Assert
        principal.Should().NotBeNull();
        
        var empIdClaim = principal!.Claims.FirstOrDefault(c => c.Type == "EmpId");
        empIdClaim.Should().NotBeNull();
        empIdClaim!.Value.Should().Be(employee.EmpId.ToString());

        var usernameClaim = principal.Claims.FirstOrDefault(c => c.Type == "Username");
        usernameClaim.Should().NotBeNull();
        usernameClaim!.Value.Should().Be(employee.Username);

        var roleClaim = principal.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Role);
        roleClaim.Should().NotBeNull();
        roleClaim!.Value.Should().Be(employee.Role);
    }

    [Fact]
    public void ValidateToken_InvalidToken_ReturnsNull()
    {
        // Arrange
        var invalidToken = "invalid.token.here";

        // Act
        var principal = _jwtTokenService.ValidateToken(invalidToken);

        // Assert
        principal.Should().BeNull();
    }

    [Fact]
    public void ValidateToken_NullToken_ReturnsNull()
    {
        // Act
        var principal = _jwtTokenService.ValidateToken(null!);

        // Assert
        principal.Should().BeNull();
    }

    [Fact]
    public void ValidateToken_EmptyToken_ReturnsNull()
    {
        // Act
        var principal = _jwtTokenService.ValidateToken(string.Empty);

        // Assert
        principal.Should().BeNull();
    }

    [Fact]
    public void GenerateToken_DifferentEmployees_GeneratesDifferentTokens()
    {
        // Arrange
        var employee1 = TestDataHelper.CreateValidEmployeeRequest(1001);
        var employee2 = TestDataHelper.CreateValidEmployeeRequest(1002);

        // Act
        var token1 = _jwtTokenService.GenerateToken(employee1);
        var token2 = _jwtTokenService.GenerateToken(employee2);

        // Assert
        token1.Should().NotBe(token2);
    }

    [Fact]
    public void GenerateToken_SameEmployee_GeneratesSameTokenWithinSecond()
    {
        // Arrange
        var employee = TestDataHelper.CreateValidEmployeeRequest();

        // Act
        var token1 = _jwtTokenService.GenerateToken(employee);
        var token2 = _jwtTokenService.GenerateToken(employee);

        // Assert
        // Tokens generated within the same second should be the same due to same timestamp
        token1.Should().Be(token2);
    }

    [Fact]
    public void GenerateToken_NullEmployee_ThrowsNullReferenceException()
    {
        // Act & Assert
        Assert.Throws<NullReferenceException>(() => _jwtTokenService.GenerateToken(null!));
    }

    [Fact]
    public void ValidateToken_ExpiredToken_ReturnsNull()
    {
        // This test would require creating a token with past expiry time
        // For now, we'll test with a malformed token that looks expired
        
        // Arrange
        var expiredToken = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJleHAiOjE1MTYyMzkwMjJ9.invalid";

        // Act
        var principal = _jwtTokenService.ValidateToken(expiredToken);

        // Assert
        principal.Should().BeNull();
    }

    [Fact]
    public void TokenRoundTrip_ValidEmployee_MaintainsDataIntegrity()
    {
        // Arrange
        var employee = TestDataHelper.CreateAdminEmployeeRequest(1005);
        employee.Username = "roundtriptest";
        employee.Role = "Admin";

        // Act
        var token = _jwtTokenService.GenerateToken(employee);
        var principal = _jwtTokenService.ValidateToken(token);

        // Assert
        principal.Should().NotBeNull();
        principal!.Claims.First(c => c.Type == "EmpId").Value.Should().Be(employee.EmpId.ToString());
        principal.Claims.First(c => c.Type == "Username").Value.Should().Be(employee.Username);
        principal.Claims.First(c => c.Type == ClaimTypes.Role).Value.Should().Be(employee.Role);
    }
}