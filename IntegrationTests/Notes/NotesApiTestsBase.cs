using System.Net.Http.Headers;
using Domain.Entities;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace IntegrationTests.Notes;

public abstract class NotesApiTestsBase 
    : IClassFixture<NotesWebApplicationFactory>
{
    protected readonly NotesWebApplicationFactory _factory;
    protected readonly HttpClient _client;
    protected readonly string _notesApiPath = "notes";
    protected Guid UserId;

    public NotesApiTestsBase(NotesWebApplicationFactory factory)
    {
        _factory = factory;
        _client = _factory.CreateClient();

        _client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", _factory.Token);

        ClearDatabase();
    }

    private void ClearDatabase()
    {
        using var scope = _factory.Services.CreateScope();
        var context = scope.ServiceProvider
            .GetRequiredService<ApplicationDbContext>();
        context.Notes.ExecuteDelete();
    }
}