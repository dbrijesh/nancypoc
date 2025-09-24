using Employee.Contracts;
using FluentAssertions;
using Xunit;

namespace Employee.Tests.Unit.Contracts;

public class HashPasswordHelperTests
{
    [Fact]
    public void HashPassword_ValidPassword_ReturnsNonEmptyHash()
    {
        // Arrange
        var password = "testpassword123";

        // Act
        var hash = HashPasswordHelper.HashPassword(password);

        // Assert
        hash.Should().NotBeNull();
        hash.Should().NotBeEmpty();
        hash.Length.Should().BeGreaterThan(0);
    }

    [Fact]
    public void HashPassword_SamePassword_ReturnsSameHash()
    {
        // Arrange
        var password = "testpassword123";

        // Act
        var hash1 = HashPasswordHelper.HashPassword(password);
        var hash2 = HashPasswordHelper.HashPassword(password);

        // Assert
        hash1.Should().Be(hash2);
    }

    [Fact]
    public void HashPassword_DifferentPasswords_ReturnsDifferentHashes()
    {
        // Arrange
        var password1 = "testpassword123";
        var password2 = "testpassword456";

        // Act
        var hash1 = HashPasswordHelper.HashPassword(password1);
        var hash2 = HashPasswordHelper.HashPassword(password2);

        // Assert
        hash1.Should().NotBe(hash2);
    }

    [Fact]
    public void HashPassword_NullPassword_ThrowsArgumentException()
    {
        // Act & Assert
        Assert.Throws<ArgumentException>(() => HashPasswordHelper.HashPassword(null!));
    }

    [Fact]
    public void HashPassword_EmptyPassword_ThrowsArgumentException()
    {
        // Act & Assert
        Assert.Throws<ArgumentException>(() => HashPasswordHelper.HashPassword(string.Empty));
    }

    [Fact]
    public void ValidatePassword_CorrectPassword_ReturnsTrue()
    {
        // Arrange
        var password = "testpassword123";
        var hash = HashPasswordHelper.HashPassword(password);

        // Act
        var result = HashPasswordHelper.ValidatePassword(password, hash);

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public void ValidatePassword_IncorrectPassword_ReturnsFalse()
    {
        // Arrange
        var correctPassword = "testpassword123";
        var incorrectPassword = "wrongpassword";
        var hash = HashPasswordHelper.HashPassword(correctPassword);

        // Act
        var result = HashPasswordHelper.ValidatePassword(incorrectPassword, hash);

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public void ValidatePassword_NullPassword_ReturnsFalse()
    {
        // Arrange
        var hash = HashPasswordHelper.HashPassword("testpassword123");

        // Act
        var result = HashPasswordHelper.ValidatePassword(null!, hash);

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public void ValidatePassword_NullHash_ReturnsFalse()
    {
        // Act
        var result = HashPasswordHelper.ValidatePassword("testpassword123", null!);

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public void ValidatePassword_EmptyPassword_ReturnsFalse()
    {
        // Arrange
        var hash = HashPasswordHelper.HashPassword("testpassword123");

        // Act
        var result = HashPasswordHelper.ValidatePassword(string.Empty, hash);

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public void ValidatePassword_EmptyHash_ReturnsFalse()
    {
        // Act
        var result = HashPasswordHelper.ValidatePassword("testpassword123", string.Empty);

        // Assert
        result.Should().BeFalse();
    }
}