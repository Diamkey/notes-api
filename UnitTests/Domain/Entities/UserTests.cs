using Domain.Entities;
using Domain.Exceptions;
using FluentAssertions;

namespace UnitTests.Domain.Entities;

public class UserTests
{
    [Theory]
    [InlineData("valid content")]
    [InlineData("  content with spaces  ")]
    public void CreateUser_WithValidUsername_ShouldCreateUser(string username)
    {
        // Arrange
        var passwordHash = "hash";
        
        // Act
        var user = User.Create(username, passwordHash);
        
        // Assert
        user.Username.Should().Be(username.Trim());
        user.PasswordHash.Should().Be(passwordHash);
        user.Id.Should().NotBeEmpty();
    }

    [Theory]
    [InlineData("")]
    [InlineData("    ")]
    public void CreateUser_WithInvalidPassword_ShouldThrowUserUsernameEmptyException(string username)
    {
        // Arrange
        string passwordHash = "hash";
        
        // Act
        var act = () => User.Create(username, passwordHash);
        
        // Assert
        act.Should().Throw<UserUsernameEmptyException>();
    }
}