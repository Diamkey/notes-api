using Application.Repositories;
using AutoMapper;
using Domain.Entities;
using MediatR;

namespace Application.Features.Notes.Commands;

public sealed record AddNoteRequest(Guid UserId, string Content)
    : IRequest;
    
internal sealed class AddNoteRequestHandler(INoteRepository repository)
    : IRequestHandler<AddNoteRequest>
{
    public async Task Handle(AddNoteRequest request, CancellationToken cancellationToken)
    {
        var note = Note.Create(request.UserId, request.Content);
        await repository.AddNoteAsync(note,  cancellationToken);
    }
}