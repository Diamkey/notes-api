using System.Net;
using System.Net.Http.Headers;
using Application.Features.Users.Commands;
using FluentAssertions;
using Infrastructure.Persistence;
using Microsoft.Extensions.DependencyInjection;
using Xunit.Abstractions;

namespace IntegrationTests.Users;

public class GetToken : UsersApiTestsBase
{
    private readonly ITestOutputHelper _output;
    
    public GetToken(IntegrationTestsWebApplicationFactory factory)
        : base(factory) { }

    [Fact]
    public async Task GetToken_WithValidUsernameAndPassword_ShouldReturnValidToken()
    {
        // Arrange
        var username = "username";
        var password = "password";
        var initialRequest = new RegisterUserRequest(username, password);

        using var scope = _factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        context.Users.Count().Should().Be(0);
        
        var initialResponse = await _client.PostAsJsonAsync("register", initialRequest);
        initialResponse.StatusCode.Should().Be(HttpStatusCode.Created);
        var request = new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["grant_type"] = "password",
            ["client_id"] = TestClientId,
            ["client_secret"] = TestClientSecret,
            ["username"] = username,
            ["password"] = password
        });
        
        // Act
        var response = await _client.PostAsync("connect/token", request);
        
        // Assert
        response.EnsureSuccessStatusCode();
        var content = await response.Content.ReadFromJsonAsync<Dictionary<string, object>>()
            ?? throw new InvalidOperationException("Could not deserialize the response");
        var token = content["access_token"].ToString();

        var greetingRequest = new HttpRequestMessage(HttpMethod.Get, "greeting");
        greetingRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        var greetingResponse = await _client.SendAsync(greetingRequest);
        greetingResponse.StatusCode.Should().Be(HttpStatusCode.OK);
    }
}