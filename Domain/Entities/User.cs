using Domain.Exceptions;

namespace Domain.Entities;

public class User
{
    // Private ctor for EF Core
    private User() { }

    /// <summary>
    /// Creates a new user
    /// </summary>
    /// <param name="id"></param>
    /// <param name="username"></param>
    /// <param name="passwordHash"></param>
    private User(Guid id, string username, string passwordHash)
    {
        Id = id;
        Username = username;
        PasswordHash = passwordHash;
    }
    
    public Guid Id { get; private set; }
    public string Username { get; private set; }
    public string PasswordHash { get; private set; }

    // Fabric method to create a new instance of class User
    // Trims the provided username and checks if it is empty
    public static User Create(string username, string passwordHash)
    {
        username = username.Trim();
        if (username == string.Empty)
            throw new UserUsernameEmptyException();

        Guid id = Guid.NewGuid();

        return new User(id, username, passwordHash);
    }
}