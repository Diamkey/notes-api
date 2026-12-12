using System.Net;
using Application.Features.Users.Commands;
using Domain.Entities;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;

namespace IntegrationTests.Notes;

public class NotesWebApplicationFactory
    : IntegrationTestsWebApplicationFactory
{
    public string Token { get; private set; }
    
    public override async Task InitializeAsync()
    {
        await base.InitializeAsync();

        var client = CreateClient();
        var username = "username";
        var password = "password";

        var registerRequest = new RegisterUserRequest(username, password);
        var registerResponse = await client.PostAsJsonAsync("register", registerRequest);
        registerResponse.StatusCode.Should().Be(HttpStatusCode.Created);
        
        var getTokenRequest = new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["grant_type"] = "password",
            ["client_id"] = TestClientId,
            ["client_secret"] = TestClientSecret,
            ["username"] = username,
            ["password"] = password
        });
        var getTokenResponse = await client.PostAsync("connect/token", getTokenRequest);
        getTokenResponse.EnsureSuccessStatusCode();
        var content = await getTokenResponse.Content.ReadFromJsonAsync<Dictionary<string, object>>()
                      ?? throw new InvalidOperationException("Could not deserialize the response");
        var token = content["access_token"].ToString();
        Token = token;
    }
}