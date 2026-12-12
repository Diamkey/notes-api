using Application.Exceptions;
using Application.Features.Notes.Commands;
using Application.Repositories;
using Domain.Entities;
using FluentAssertions;
using NSubstitute;

namespace UnitTests.Application.Features.Notes.Commands;

public class DeleteNoteTests
{
    private readonly INoteRepository _repositoryMock;
    private readonly DeleteNoteRequestHandler _handler;

    public DeleteNoteTests()
    {
        _repositoryMock = Substitute.For<INoteRepository>();
        _handler = new DeleteNoteRequestHandler(_repositoryMock);
    }

    [Fact]
    public async Task Handle_WithValidId_ShouldDeleteNote()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var note = Note.Create(userId, "test");
        var request = new DeleteNoteRequest(note.Id, userId);
        _repositoryMock.GetNoteByIdAsync(note.Id, userId, CancellationToken.None)
            .Returns(note);
        _repositoryMock.DeleteNoteAsync(note, CancellationToken.None)
            .Returns(Task.CompletedTask);
        
        // Act
        await _handler.Handle(request, CancellationToken.None);
        
        // Assert
        await _repositoryMock.Received(1)
            .GetNoteByIdAsync(note.Id, userId, CancellationToken.None);
        await _repositoryMock.Received(1)
            .DeleteNoteAsync(note, CancellationToken.None);
    }

    [Fact]
    public async Task Handle_WithInvalidId_ShouldThrowNoteByIdNotFoundException()
    {
        // Arrange
        var id = Guid.NewGuid();
        var userId = Guid.NewGuid();
        var request = new DeleteNoteRequest(id, userId);
        _repositoryMock.GetNoteByIdAsync(id, userId, CancellationToken.None)
            .Returns(Task.FromResult<Note?>(null));
        
        // Act
        var act = async () => await _handler.Handle(request, CancellationToken.None);
        
        // Assert
        await act.Should().ThrowAsync<NoteByIdNotFoundException>();
    }
}