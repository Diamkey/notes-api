using Application.Features.Notes.Commands;
using Application.Mappings;
using Application.Repositories;
using AutoMapper;
using Castle.Core.Logging;
using Domain.Entities;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;
using UnitTests.Factories;

namespace UnitTests.Application.Features.Notes.Commands;

public sealed class AddNoteTests
{
    private readonly INoteRepository _repositoryMock;
    private readonly AddNoteRequestHandler _handler;

    public AddNoteTests()
    {
        _repositoryMock = Substitute.For<INoteRepository>();
        _handler = new AddNoteRequestHandler(_repositoryMock);
    }

    [Fact]
    public async Task Handle_WithValidContent_ShouldAddNote()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var content = "Test";
        var request = new AddNoteRequest(userId, content);
        _repositoryMock.AddNoteAsync(Arg.Any<Note>(), CancellationToken.None)
            .Returns(Task.CompletedTask);
        
        // Act
        await _handler.Handle(request, CancellationToken.None);
        
        // Assert
        await _repositoryMock.Received(1)
            .AddNoteAsync(Arg.Is<Note>(n => n.Content == content), CancellationToken.None);
    }
}