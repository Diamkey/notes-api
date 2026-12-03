using Application.Repositories;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public class NoteRepository(ApplicationDbContext context) 
    : INoteRepository
{
    
    // Used AsNoTracking here for performance purposes
    public async Task<IReadOnlyList<Note>> GetAllNotesAsync(CancellationToken cancelationToken)
    {
        var notes = await context.Notes.AsNoTracking().ToListAsync(cancelationToken);
        return notes;
    }

    public async Task<Note?> GetNoteByIdAsync(Guid id, CancellationToken cancelationToken)
    {
        var note = await context.Notes.FirstOrDefaultAsync(note => note.Id == id,  cancelationToken);
        return note;
    }

    public async Task AddNoteAsync(Note note, CancellationToken cancelationToken)
    {
        context.Notes.Add(note);
        await context.SaveChangesAsync(cancelationToken);
    }

    public async Task UpdateNoteAsync(Note note, CancellationToken cancelationToken)
    {
        context.Notes.Update(note);
        await context.SaveChangesAsync(cancelationToken);
    }

    public async Task DeleteNoteAsync(Note note, CancellationToken cancelationToken)
    {
        context.Notes.Remove(note);
        await context.SaveChangesAsync(cancelationToken);
    }
}