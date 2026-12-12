using System.Net;
using Application.Features.Users.Commands;
using FluentAssertions;
using Infrastructure.Persistence;
using Microsoft.Extensions.DependencyInjection;

namespace IntegrationTests.Users;

public class RegisterUser : UsersApiTestsBase
{
    public RegisterUser(IntegrationTestsWebApplicationFactory factory)
        : base(factory) { }

    [Fact]
    public async Task Register_WithValidUsernameAndPassword_ShouldRegisterUser()
    {
        // Arrange
        var request = new RegisterUserRequest("username", "password");
        
        // Act
        var response = await _client.PostAsJsonAsync("register", request);
        
        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);
        using var scope = _factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var users = context.Users.ToList();
        users.Count.Should().Be(1);
        users[0].Username.Should().Be("username");
    }

    [Fact]
    public async Task Register_WithExistingUsername_ShouldReturnBadRequestAndNotRegisterUser()
    {
        // Arrange
        var username = "username";
        var initialRequest = new RegisterUserRequest(username, "password1");
        var initialResponse = await _client.PostAsJsonAsync("register",  initialRequest);
        initialResponse.StatusCode.Should().Be(HttpStatusCode.Created);
        var request = new RegisterUserRequest(username, "password2");
        
        // Act
        var response = await _client.PostAsJsonAsync("register", request);
        
        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var scope = _factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        context.Users.Count().Should().Be(1);
    }
}