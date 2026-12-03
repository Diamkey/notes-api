using System.Net;
using Application.DTOs;
using Application.Features.Notes.Commands;
using FluentAssertions;

namespace IntegrationTests.Notes;

public class DeleteNote : NotesApiTestsBase
{
    public DeleteNote(IntegrationTestsWebApplicationFactory factory) 
        : base(factory) { }
    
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
    
    [Fact]
    public async Task DeleteNote_WithInvalidId_ShouldReturnNotFound()
    {
        // Arrange
        var id = Guid.NewGuid();
        
        // Act
        var response = await _client.DeleteAsync($"{_notesApiPath}/{id}");
        
        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }
}