using Application.Exceptions;
using Application.Features.Users.Commands;
using Application.Repositories;
using Domain.Entities;
using FluentAssertions;
using NSubstitute;
using UnitTests.Fakes;

namespace UnitTests.Application.Features.Users.Commands;

public class RegisterUserTests
{
    private readonly IUserRepository _repositoryMock;
    private readonly RegisterUserRequestHandler _handler;

    public RegisterUserTests()
    {
        _repositoryMock = Substitute.For<IUserRepository>();
        _handler = new RegisterUserRequestHandler(_repositoryMock, 
            new FakePasswordHasher());
    }

    [Fact]
    public async Task Handle_WithValidUsernameAndPassword_ShouldRegisterUser()
    {
        // Arrange
        var username = "valid username";
        var password = "valid_password";
        var request = new RegisterUserRequest(username, password);
        _repositoryMock.FindByUsernameAsync(username, Arg.Any<CancellationToken>())
            .Returns(Task.FromResult<User?>(null));
        _repositoryMock.AddAsync(Arg.Any<User>(), Arg.Any<CancellationToken>())
            .Returns(Task.CompletedTask);
        
        // Act
        await _handler.Handle(request, CancellationToken.None);
        
        // Assert
        await _repositoryMock.Received(1)
            .FindByUsernameAsync(username, Arg.Any<CancellationToken>());
        await _repositoryMock.Received(1)
            .AddAsync(Arg.Any<User>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_WithInvalidPassword_ShouldThrowPasswordContainsSpacesException()
    {
        // Arrange
        var username = "valid username";
        var password = "invalid password";
        var request = new RegisterUserRequest(username, password);
        _repositoryMock.FindByUsernameAsync(username, Arg.Any<CancellationToken>())
            .Returns(Task.FromResult<User?>(null));
        
        // Act
        var act = () =>  _handler.Handle(request, CancellationToken.None);
        
        // Assert
        await act.Should().ThrowAsync<PasswordContainsSpacesException>();
    }

    [Fact]
    public async Task Handle_WithExistingUsername_ShouldThrowUsernameAlreadyExistsException()
    {
        // Arrange
        var username = "valid username";
        _repositoryMock.FindByUsernameAsync(username, Arg.Any<CancellationToken>())
            .Returns(Task.FromResult<User?>(User.Create(username, "hash1")));
        var request = new RegisterUserRequest(username, "hash2");
        
        // Act
        var act = () => _handler.Handle(request, 
            CancellationToken.None); 
        
        // Assert
        await act.Should().ThrowAsync<UsernameAlreadyExistsException>();
    }
}