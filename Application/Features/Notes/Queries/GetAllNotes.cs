using Application.DTOs;
using Application.Repositories;
using AutoMapper;
using MediatR;

namespace Application.Features.Notes.Queries;

public record GetAllNotesRequest(Guid UserId)
    : IRequest<IReadOnlyList<NoteDto>>;
    
internal sealed class GetAllNotesRequestHandler(INoteRepository repository, IMapper mapper)
    :  IRequestHandler<GetAllNotesRequest, IReadOnlyList<NoteDto>>
{
    public async Task<IReadOnlyList<NoteDto>> Handle(GetAllNotesRequest request, 
        CancellationToken cancellationToken)
    {
        var notes = await repository.GetAllNotesAsync(request.UserId, cancellationToken);
        return mapper.Map<IReadOnlyList<NoteDto>>(notes);
    }
}