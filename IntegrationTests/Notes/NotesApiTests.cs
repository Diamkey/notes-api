using System.Net;
using Api.DTOs;
using Application.DTOs;
using Application.Features.Notes.Commands;
using FluentAssertions;
using Infrastructure.Persistence;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace IntegrationTests.Notes;

public class NotesApiTests
    : IClassFixture<IntegrationTestsWebApplicationFactory>
{
    private readonly HttpClient _client;
    private readonly IntegrationTestsWebApplicationFactory _factory;
    private readonly string _notesApiPath = "notes";

    public NotesApiTests(IntegrationTestsWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
        _factory = factory;

        ClearDatabase();
    }

    private void ClearDatabase()
    {
        using var scope = _factory.Services.CreateScope();
        var applicationDbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        applicationDbContext.Notes.ExecuteDelete();
    }

    [Fact]
    public async Task AddNote_WithValidContent_ShouldAddNote()
    {
        // Arrange
        var validContent = "test";
        var addNoteRequest = new AddNoteRequest(validContent);
        
        // Act
        var response = await _client.PostAsJsonAsync(_notesApiPath, addNoteRequest);
        
        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);
        
        var getResponse = await _client.GetAsync(_notesApiPath);
        getResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        var notes = await getResponse.Content.ReadFromJsonAsync<List<NoteDto>>();
        notes.Should().NotBeNull();
        notes.Count.Should().Be(1);
        notes[0].Content.Should().Be(validContent);
    }

    [Fact]
    public async Task AddNote_WithInvalidContent_ShouldReturnBadRequestAndNotAddNote()
    {
        // Arrange
        var invalidContent = " ";
        var addNoteRequest = new AddNoteRequest(invalidContent);
        
        // Act
        var response = await _client.PostAsJsonAsync(_notesApiPath, addNoteRequest);
        
        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        
        var getResponse = await _client.GetAsync(_notesApiPath);
        getResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        var notes = await getResponse.Content.ReadFromJsonAsync<IReadOnlyList<NoteDto>>();
        notes.Should().NotBeNull();
        notes.Should().BeEmpty();
    }

    [Fact]
    public async Task UpdateNote_WithValidContent_ShouldUpdateNote()
    {
        // Arrange
        var addNoteRequest = new AddNoteRequest("initial content");
        var addResponse = await _client.PostAsJsonAsync(_notesApiPath, addNoteRequest);
        addResponse.StatusCode.Should().Be(HttpStatusCode.Created);
        
        var getResponseInitial =  await _client.GetAsync(_notesApiPath);
        var notesInitial = await getResponseInitial.Content.ReadFromJsonAsync<IReadOnlyList<NoteDto>>();
        var id =  notesInitial[0].Id;
        
        var updatedContent = "updated content";
        var updateNoteDto = new UpdateNoteDto(updatedContent);
        
        // Act
        var response = await _client.PutAsJsonAsync($"{_notesApiPath}/{id}", updateNoteDto);
        
        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        
        var getResponse =  await _client.GetAsync(_notesApiPath);
        getResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        
        var notesUpdated = await getResponse.Content.ReadFromJsonAsync<IReadOnlyList<NoteDto>>();
        notesUpdated.Should().NotBeNull();
        notesUpdated.Count.Should().Be(1);
        notesUpdated[0].Content.Should().Be(updatedContent);
    }
    
    [Fact]
    public async Task UpdateNote_WithInvalidContent_ShouldReturnBadRequestAndNotUpdateNote()
    {
        // Arrange
        var initialContent = "initial content";
        var addNoteRequest = new AddNoteRequest(initialContent);
        var addResponse = await _client.PostAsJsonAsync(_notesApiPath, addNoteRequest);
        addResponse.StatusCode.Should().Be(HttpStatusCode.Created);
        
        var getResponseInitial =  await _client.GetAsync(_notesApiPath);
        var notesInitial = await getResponseInitial.Content.ReadFromJsonAsync<IReadOnlyList<NoteDto>>();
        var id =  notesInitial[0].Id;
        
        var invalidContent = string.Empty;
        var updateNoteDto = new UpdateNoteDto(invalidContent);
        
        // Act
        var response = await _client.PutAsJsonAsync($"{_notesApiPath}/{id}", updateNoteDto);
        
        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        
        var getResponse =  await _client.GetAsync(_notesApiPath);
        getResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        
        var notesAfter =  await getResponse.Content.ReadFromJsonAsync<IReadOnlyList<NoteDto>>();
        notesAfter.Should().NotBeNull();
        notesAfter.Count.Should().Be(1);
        notesAfter[0].Content.Should().Be(initialContent);
    }

    [Fact]
    public async Task DeleteNote_WithValidId_ShouldDeleteNote()
    {
        // Arrange
        var initialContent = "initial content";
        var addNoteRequest = new AddNoteRequest(initialContent);
        var addResponse = await _client.PostAsJsonAsync(_notesApiPath, addNoteRequest);
        addResponse.StatusCode.Should().Be(HttpStatusCode.Created);
        
        var getResponseInitial =  await _client.GetAsync(_notesApiPath);
        var notesInitial = await getResponseInitial.Content.ReadFromJsonAsync<IReadOnlyList<NoteDto>>();
        var id =  notesInitial[0].Id;
        
        // Act
        var response = await _client.DeleteAsync($"{_notesApiPath}/{id}");
        
        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        
        var getResponse = await _client.GetAsync(_notesApiPath);
        getResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        var notes = await getResponse.Content.ReadFromJsonAsync<IReadOnlyList<NoteDto>>();
        notes.Should().BeEmpty();
    }
}