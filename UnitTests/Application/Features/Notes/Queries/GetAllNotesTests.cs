using Application.DTOs;
using Application.Features.Notes.Queries;
using Application.Repositories;
using AutoMapper;
using Domain.Entities;
using FluentAssertions;
using NSubstitute;
using UnitTests.Factories;

namespace UnitTests.Application.Features.Notes.Queries;

public class GetAllNotesTests
{
    private readonly INoteRepository _repositoryMock;
    private readonly IMapper _mapper;
    private readonly GetAllNotesRequestHandler _handler;

    public GetAllNotesTests()
    {
        _repositoryMock = Substitute.For<INoteRepository>();
        _mapper = MapperFactory.Create();
        _handler = new GetAllNotesRequestHandler(_repositoryMock, _mapper);
    }

    [Fact]
    public async Task Handle_WithValidRequest_ShouldReturnAllNotes()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var note1 = Note.Create(userId, "test1");
        var note2 = Note.Create(userId, "test2");
        var notes = new List<Note>()
        {
            note1,
            note2
        };
        _repositoryMock.GetAllNotesAsync(userId, CancellationToken.None)
            .Returns(notes);
        var notesDtos = _mapper.Map<List<NoteDto>>(notes);
        var request = new GetAllNotesRequest(userId);
        
        // Act
        var result = await _handler.Handle(request, CancellationToken.None);
        
        // Assert
        result.Should().HaveCount(2);
        result.Should().BeEquivalentTo(notesDtos);
    }
}