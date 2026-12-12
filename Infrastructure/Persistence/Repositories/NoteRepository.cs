using Application.Repositories;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public class NoteRepository(ApplicationDbContext context) 
    : INoteRepository
{
    
    // Used AsNoTracking here for performance purposes
    public async Task<IReadOnlyList<Note>> GetAllNotesAsync(Guid userId, CancellationToken cancelationToken)
    {
        var notes = await context.Notes
            .AsNoTracking()
            .Where(n => n.UserId == userId)
            .ToListAsync(cancelationToken);
        return notes;
    }

    public async Task<Note?> GetNoteByIdAsync(Guid id, Guid userId, CancellationToken cancelationToken)
    {
        var note = await context.Notes.FirstOrDefaultAsync(note => 
            note.Id == id && note.UserId == userId, cancelationToken);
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