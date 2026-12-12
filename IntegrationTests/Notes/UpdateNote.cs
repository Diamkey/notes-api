using System.Net;
using Api.ApiRequests;
using Application.DTOs;
using Application.Features.Notes.Commands;
using FluentAssertions;

namespace IntegrationTests.Notes;

public class UpdateNote : NotesApiTestsBase
{
    public UpdateNote(NotesWebApplicationFactory factory) 
        : base(factory) { }
    
    [Fact]
    public async Task UpdateNote_WithValidContent_ShouldUpdateNote()
    {
        // Arrange
        var addNoteApiRequest = new AddNoteApiRequest("initial content");
        var addResponse = await _client.PostAsJsonAsync(_notesApiPath, addNoteApiRequest);
        addResponse.StatusCode.Should().Be(HttpStatusCode.Created);
        
        var getResponseInitial =  await _client.GetAsync(_notesApiPath);
        var notesInitial = await getResponseInitial.Content.ReadFromJsonAsync<IReadOnlyList<NoteDto>>();
        var id =  notesInitial[0].Id;
        
        var updatedContent = "updated content";
        var updateNoteApiRequest = new UpdateNoteApiRequest(updatedContent);
        
        // Act
        var response = await _client.PutAsJsonAsync($"{_notesApiPath}/{id}", updateNoteApiRequest);
        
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
        var addNoteRequest = new AddNoteApiRequest(initialContent);
        var addResponse = await _client.PostAsJsonAsync(_notesApiPath, addNoteRequest);
        addResponse.StatusCode.Should().Be(HttpStatusCode.Created);
        
        var getResponseInitial =  await _client.GetAsync(_notesApiPath);
        var notesInitial = await getResponseInitial.Content.ReadFromJsonAsync<IReadOnlyList<NoteDto>>();
        var id =  notesInitial[0].Id;
        
        var invalidContent = string.Empty;
        var updateNoteDto = new UpdateNoteApiRequest(invalidContent);
        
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
    public async Task UpdateNote_WithInvalidId_ShouldReturnNotFound()
    {
        // Arrange
        var id = Guid.NewGuid();
        var content = "content";
        var updateNoteDto = new UpdateNoteApiRequest(content);
        
        // Act
        var response = await _client.PutAsJsonAsync($"{_notesApiPath}/{id}", updateNoteDto);
        
        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }
}