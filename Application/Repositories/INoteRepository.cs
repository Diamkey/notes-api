using Domain.Entities;

namespace Application.Repositories;

public interface INoteRepository
{
    Task<IReadOnlyList<Note>> GetAllNotesAsync(CancellationToken cancellationToken);
    Task<Note?> GetNoteByIdAsync(Guid id, CancellationToken cancelationToken);
    Task AddNoteAsync(Note note, CancellationToken cancelationToken);
    Task UpdateNoteAsync(Note note, CancellationToken cancelationToken);
    Task DeleteNoteAsync(Note note, CancellationToken cancelationToken);
}