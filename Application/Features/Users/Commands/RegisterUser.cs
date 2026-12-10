using Application.Exceptions;
using Application.Helpers;
using Application.Repositories;
using Domain.Entities;
using MediatR;

namespace Application.Features.Users.Commands;

public record RegisterUserRequest(string Username, string Password)
    : IRequest;

internal sealed class RegisterUserRequestHandler(
    IUserRepository repository,
    IPasswordHasher passwordHasher)
    : IRequestHandler<RegisterUserRequest>
{
    public async Task Handle(
        RegisterUserRequest request, 
        CancellationToken cancellationToken)
    {
        var existingUser = 
            await repository.FindByUsernameAsync(request.Username, cancellationToken);
        if (existingUser is not null)
            throw new UsernameAlreadyExistsException();
        
        if (request.Password.Contains(' '))
            throw new PasswordContainsSpacesException();
        var passwordHash = passwordHasher.Hash(request.Password);

        var user = User.Create(request.Username, passwordHash);
        await repository.AddAsync(user, cancellationToken);
    }
}
    