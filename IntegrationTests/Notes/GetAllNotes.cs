using System.Net;
using Api.ApiRequests;
using Application.DTOs;
using Application.Features.Notes.Commands;
using FluentAssertions;

namespace IntegrationTests.Notes;

public class GetAllNotes : NotesApiTestsBase
{
    public GetAllNotes(NotesWebApplicationFactory factory) 
        : base(factory) { }

    [Fact]
    public async Task GetAllNotes_ShouldReturnAllNotes()
    {
        // Arrange
        var content1 = "content1";
        var request1 = new AddNoteApiRequest(content1);
        var addReponse1 = await _client
            .PostAsJsonAsync(_notesApiPath, request1);
        addReponse1.StatusCode.Should().Be(HttpStatusCode.Created);
        
        var content2 = "content2";
        var request2 = new AddNoteApiRequest(content2);
        var addReponse2 = await _client
            .PostAsJsonAsync(_notesApiPath, request2);
        addReponse2.StatusCode.Should().Be(HttpStatusCode.Created);
        
        // Act
        var response = await _client.GetAsync(_notesApiPath);
        _client.GetAsync(_notesApiPath);
        
        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var notes = await response.Content.ReadFromJsonAsync<IReadOnlyList<NoteDto>>();
        notes.Count().Should().Be(2);
        notes[0].Content.Should().Be(content1);
        notes[1].Content.Should().Be(content2);
    }
}