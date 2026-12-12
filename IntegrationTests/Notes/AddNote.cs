using System.Net;
using Api.ApiRequests;
using Application.DTOs;
using Application.Features.Notes.Commands;
using FluentAssertions;

namespace IntegrationTests.Notes;

public class AddNote : NotesApiTestsBase
{
    public AddNote(NotesWebApplicationFactory factory) 
        : base(factory) { }
    
    [Fact]
    public async Task AddNote_WithValidContent_ShouldAddNote()
    {
        // Arrange
        var validContent = "test";
        var addNoteApiRequest = new AddNoteApiRequest(validContent);
        
        // Act
        var response = await _client.PostAsJsonAsync(_notesApiPath, addNoteApiRequest);
        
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
        var addNoteRequest = new AddNoteApiRequest(invalidContent);
        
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

    
}