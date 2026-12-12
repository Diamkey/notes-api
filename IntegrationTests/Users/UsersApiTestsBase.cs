using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace IntegrationTests.Users;

public abstract class UsersApiTestsBase
    : IClassFixture<IntegrationTestsWebApplicationFactory>
{
    protected readonly IntegrationTestsWebApplicationFactory _factory;
    protected readonly HttpClient _client;
    protected readonly string TestClientId;
    protected readonly string TestClientSecret;

    public UsersApiTestsBase(IntegrationTestsWebApplicationFactory factory)
    {
        _factory = factory;
        _client = _factory.CreateClient();
        TestClientId = _factory.TestClientId;
        TestClientSecret = _factory.TestClientSecret;

        ClearDatabase();
    }

    private void ClearDatabase()
    {
        using var scope = _factory.Services.CreateScope();
        var context = scope.ServiceProvider
            .GetRequiredService<ApplicationDbContext>();
        context.Users.ExecuteDelete();
    }
}