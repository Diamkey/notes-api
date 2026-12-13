using System.Security.Claims;
using Application.Features.Users.Commands;
using Application.Features.Users.Queries;
using MediatR;
using Microsoft.AspNetCore;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OpenIddict.Abstractions;
using static OpenIddict.Abstractions.OpenIddictConstants;

namespace Api.Controllers;

[ApiController]
public class UsersController(IMediator mediator) 
    : ControllerBase
{
    /// <summary>
    /// Registers a new user.
    /// </summary>
    /// <param name="request">Contains username and password</param>
    /// <param name="cancellationToken"></param>
    [HttpPost]
    [Route("/register")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<IActionResult> Register(
        [FromBody] RegisterUserRequest request,
        CancellationToken cancellationToken)
    {
        await mediator.Send(request, cancellationToken);
        return Created();
    }

    /// <summary>
    /// Returns JsonWebToken for the user
    /// </summary>
    /// <param name="request">Contains username and password</param>
    /// <param name="cancellationToken"></param>
    [HttpPost]
    [Route("/connect/token")]
    [Consumes("application/x-www-form-urlencoded")]
    public async Task<IActionResult> GetToken(CancellationToken cancellationToken)
    {
        var openIddictServerRequest = HttpContext.GetOpenIddictServerRequest()
            ?? throw new InvalidOperationException("Invalid OpenIddict request context.");

        if (openIddictServerRequest.IsPasswordGrantType() is false)
            throw new InvalidOperationException("Invalid grant type.");

        var username = openIddictServerRequest.Username
            ?? throw new InvalidOperationException("Invalid username.");
        var password = openIddictServerRequest.Password
            ?? throw new InvalidOperationException("Invalid password.");
        var request = new GetUserRequest(username, password);
        var user = await mediator.Send(request, cancellationToken);

        var claims = new List<Claim>
        {
            new Claim(Claims.Subject, user.Id.ToString()),
            new Claim(Claims.Name, user.Username)
        };

        var claimsIdentity = new ClaimsIdentity(claims,
            OpenIddict.Server.AspNetCore.OpenIddictServerAspNetCoreDefaults.AuthenticationScheme);

        var claimsPrincipal = new ClaimsPrincipal(claimsIdentity);

        return SignIn(claimsPrincipal,
            OpenIddict.Server.AspNetCore.OpenIddictServerAspNetCoreDefaults.AuthenticationScheme);
    }

    [Authorize]
    [HttpGet]
    [Route("greeting")]
    public IActionResult Greeting()
    {
        var id = User.FindFirstValue(Claims.Subject)
            ?? throw new InvalidOperationException("Invalid token (could not find 'sub' claim).");
        return Ok($"Hi, {id}!");
    }
}