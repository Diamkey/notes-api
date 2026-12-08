namespace Domain.Exceptions;

public abstract class DomainException(string message) 
    : Exception(message);

public class ArgumentEmptyException(string argumentName) 
    : DomainException($"{argumentName} cannot be empty.");

public class NoteContentEmptyException() 
    : ArgumentEmptyException("Note content");

public class UserUsernameEmptyException()
    : ArgumentEmptyException("User username");