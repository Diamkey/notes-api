using System.Data;
using Domain.Exceptions;

namespace Domain.Entities;

public class Note
{
    // Private ctor for EF Core
    private Note() { }

    /// <summary>
    /// Creates a new note
    /// </summary>
    /// <param name="id"></param>
    /// <param name="content"></param>
    /// <param name="createdAt"></param>
    private Note(Guid id, string content, DateTimeOffset createdAt)
    {
        Id = id;
        Content = content;
        CreatedAt = createdAt;
        UpdatedAt = null;
    }
    
    public Guid Id { get; private set; }
    public string Content { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset? UpdatedAt { get; private set; }

    // Fabric method to create a new instance of class Note
    // Trims content and checks whether it is empty
    public static Note Create(string content, TimeProvider? timeProvider = null)
    {
        content = content.Trim();
        if (content == string.Empty)
            throw new NoteContentEmptyException();
        
        Guid id = Guid.NewGuid();

        DateTimeOffset createdAt = timeProvider?.GetUtcNow() ?? DateTimeOffset.UtcNow;

        return new Note(id, content, createdAt);
    }

    // Updates content of the note
    // Trims the provided content and checks whether it is empty
    public void Update(string content, TimeProvider? timeProvider = null)
    {
        content = content.Trim();
        if (content == string.Empty)
            throw new NoteContentEmptyException();
        
        DateTimeOffset updatedAt = timeProvider?.GetUtcNow() ?? DateTimeOffset.UtcNow;

        Content = content;
        UpdatedAt = updatedAt;
    }
}