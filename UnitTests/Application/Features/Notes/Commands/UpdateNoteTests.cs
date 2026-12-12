using Application.Exceptions;
using Application.Features.Notes.Commands;
using Application.Repositories;
using Domain.Entities;
using FluentAssertions;
using NSubstitute;

namespace UnitTests.Application.Features.Notes.Commands;

public class UpdateNoteTests
{
    private readonly INoteRepository _repositoryMock;
    private readonly UpdateNoteRequestHandler _handler;

    public UpdateNoteTests()
    {
        _repositoryMock = Substitute.For<INoteRepository>();
        _handler = new UpdateNoteRequestHandler(_repositoryMock);        
    }

    [Fact]
    public async Task Handle_WithValidIdAndContent_ShouldUpdateNote()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var note = Note.Create(userId, "initial content");
        var updatedContent = "updated content";
        var request = new UpdateNoteRequest(note.Id, userId, updatedContent);
        _repositoryMock.GetNoteByIdAsync(note.Id, userId, CancellationToken.None)
            .Returns(note);
        _repositoryMock.UpdateNoteAsync(Arg.Any<Note>(), CancellationToken.None)
            .Returns(Task.CompletedTask);
        
        // Act
        await _handler.Handle(request, CancellationToken.None);
        
        // Assert
        _repositoryMock.Received(1).GetNoteByIdAsync(note.Id, userId, CancellationToken.None);
        _repositoryMock.Received(1).
            UpdateNoteAsync(Arg.Is<Note>(n => n.Content == updatedContent), 
                CancellationToken.None);
    }

    [Fact]
    public async Task Handle_WithInvalidId_ShouldThrowNoteByIdNotFoundException()
    {
        // Arrange
        var id = Guid.NewGuid();
        var userId = Guid.NewGuid();
        var request = new UpdateNoteRequest(id, userId, "content");
        _repositoryMock.GetNoteByIdAsync(Arg.Any<Guid>(), Arg.Any<Guid>(), CancellationToken.None)
            .Returns((Note?)null);
        
        // Act
        var act = async () => await _handler.Handle(request, CancellationToken.None);
        
        // Assert
        await act.Should().ThrowAsync<NoteByIdNotFoundException>();
    }
}