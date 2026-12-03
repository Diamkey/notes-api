using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace IntegrationTests.Notes;

public abstract class NotesApiTestsBase 
    : IClassFixture<IntegrationTestsWebApplicationFactory>
{
    protected readonly IntegrationTestsWebApplicationFactory _factory;
    protected readonly HttpClient _client;
    protected readonly string _notesApiPath = "notes";

    public NotesApiTestsBase(IntegrationTestsWebApplicationFactory factory)
    {
        _factory = factory;
        _client = _factory.CreateClient();

        ClearDatabase();
    }

    private void ClearDatabase()
    {
        using var scope = _factory.Services.CreateScope();
        var context = scope.ServiceProvider.
            GetRequiredService<ApplicationDbContext>();
        context.Notes.ExecuteDelete();
    }
}