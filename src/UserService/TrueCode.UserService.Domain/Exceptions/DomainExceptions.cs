namespace TrueCode.UserService.Domain.Exceptions;

public class UserAlreadyExistsException(string name)
    : InvalidOperationException($"User '{name}' already exists.");

public class UserNotFoundException(string name)
    : InvalidOperationException($"User '{name}' not found.");

public class InvalidCredentialsException()
    : InvalidOperationException("Invalid credentials.");
