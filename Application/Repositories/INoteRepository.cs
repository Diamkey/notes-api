using Domain.Entities;

namespace Application.Repositories;

public interface INoteRepository
{
    Task<IReadOnlyList<Note>> GetAllNotesAsync(Guid userId, CancellationToken cancellationToken);
    Task<Note?> GetNoteByIdAsync(Guid id, Guid userId, CancellationToken cancelationToken);
    Task AddNoteAsync(Note note, CancellationToken cancelationToken);
    Task UpdateNoteAsync(Note note, CancellationToken cancelationToken);
    Task DeleteNoteAsync(Note note, CancellationToken cancelationToken);
}