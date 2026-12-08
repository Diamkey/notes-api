namespace Application.Exceptions;

public abstract class ApplicationException(string message)
    : Exception(message);
    
public class NotFoundException(string item)
    : ApplicationException($"{item} not found");
    
public class NoteByIdNotFoundException(Guid id)
    : NotFoundException($"Note with id='{id}'");
    
public class UsernameAlreadyExistsException()
    : ApplicationException("Username is already taken.");
    
public class PasswordContainsSpacesException()
    : ApplicationException("Password cannot contain spaces.");
    
public class InvalidUsernameOrPasswordException()
    : ApplicationException("Invalid username or password.");