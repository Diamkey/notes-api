using System.Security.Claims;
using Application.Exceptions;
using Application.Helpers;
using Application.Repositories;
using Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Http;
using OpenIddict.Abstractions;
using OpenIddict.Server.AspNetCore;

namespace Application.Features.Users.Queries;

public record GetUserRequest(string Username, string Password)
    : IRequest<User>;
    
internal sealed class GetTokenRequestHandler(
    IUserRepository repository,
    IPasswordHasher passwordHasher)
    : IRequestHandler<GetUserRequest, User>
{
    public async Task<User> Handle(
        GetUserRequest request, 
        CancellationToken cancellationToken)
    {
        var user = await repository.FindByUsernameAsync(request.Username);
        if (user is null || passwordHasher.Verify(user.PasswordHash, request.Password) is not true)
            throw new InvalidUsernameOrPasswordException();

        return user;
    }
}