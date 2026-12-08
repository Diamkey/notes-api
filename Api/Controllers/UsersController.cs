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
    [HttpPost]
    [Route("/register")]
    public async Task<IActionResult> Register(
        [FromBody] RegisterUserRequest request,
        CancellationToken cancellationToken)
    {
        await mediator.Send(request, cancellationToken);
        return Created();
    }

    [HttpPost]
    [Route("/connect/token")]
    public async Task<IActionResult> GetToken(CancellationToken cancellationToken)
    {
        var request = HttpContext.GetOpenIddictServerRequest()
            ?? throw new InvalidOperationException("Invalid OpenIddict request context.");

        if (request.IsPasswordGrantType() is false)
            throw new InvalidOperationException("Invalid grant type.");

        //////////////////////////--------------------//////////////////////////////
        var getUserRequest = new GetUserRequest(request.Username, request.Password);
        var user = await mediator.Send(getUserRequest, cancellationToken);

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
    public IActionResult SecuredEndpoint()
    {
        //var username = HttpContext.User.Identity?.Name
        //    ?? throw new InvalidOperationException("Invalid identity context.");
        var id = User.FindFirstValue(Claims.Subject);
        return Ok($"Hi, {id}!");
    }
}