using System.Reflection.Metadata;
using Application.Exceptions;
using Application.Features.Users.Queries;
using Application.Helpers;
using Application.Repositories;
using Domain.Entities;
using FluentAssertions;
using NSubstitute;
using UnitTests.Fakes;

namespace UnitTests.Application.Features.Users.Queries;

public class GetUserTests
{
    private readonly IUserRepository _repositoryMock;
    private readonly IPasswordHasher _passwordHasher;
    private readonly GetUserRequestHandler _handler;

    public GetUserTests()
    {
        _repositoryMock = Substitute.For<IUserRepository>();
        _passwordHasher = new FakePasswordHasher();
        _handler = new GetUserRequestHandler(_repositoryMock,
            _passwordHasher);
    }

    [Fact]
    public async Task Handle_WithValidUsernameAndPassword_ShouldReturnUser()
    {
        // Arrange
        var username = "username";
        var password = "password";
        var passwordHashe = _passwordHasher.Hash(password);
        var user = User.Create(username, password);
        _repositoryMock.FindByUsernameAsync(username, Arg.Any<CancellationToken>())
            .Returns(user);
        var request = new GetUserRequest(username, password);
        
        // Act
        var response = await _handler.Handle(request, CancellationToken.None);
        
        // Assert
        response.Username.Should().Be(username);
        response.PasswordHash.Should().Be(_passwordHasher.Hash(password));
    }

    [Fact]
    public async Task Handle_WithInvalidUsername_ShouldThrowInvalidUsernameOrPasswordException()
    {
        // Arrange
        var username = "username";
        var password = "password";
        _repositoryMock.FindByUsernameAsync(username, Arg.Any<CancellationToken>())
            .Returns(Task.FromResult<User?>(null!));
        var request = new GetUserRequest(username, password);
        
        // Act
        var act = () => _handler.Handle(request, CancellationToken.None);
        
        // Assert
        await act.Should().ThrowAsync<InvalidUsernameOrPasswordException>();
    }
    
    [Fact]
    public async Task Handle_WithInvalidPassword_ShouldThrowInvalidUsernameOrPasswordException()
    {
        // Arrange
        var username = "username";
        var password = "password";
        var user = User.Create(username, password);
        var wrongPassword = "wrong_password";
        _repositoryMock.FindByUsernameAsync(username, Arg.Any<CancellationToken>())
            .Returns(Task.FromResult<User?>(user));
        var request = new GetUserRequest(username, wrongPassword);
        
        // Act
        var act = () => _handler.Handle(request, CancellationToken.None);
        
        // Assert
        await act.Should().ThrowAsync<InvalidUsernameOrPasswordException>();
    }
}