// ---------------------------------------------------------------
// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using ExpenseTracker.Core.Api.Models;
using ExpenseTracker.Core.Api.Services.Foundations.Auths;
using Microsoft.AspNetCore.Mvc;

namespace ExpenseTracker.Core.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService authService;

    public AuthController(IAuthService authService) =>
        this.authService = authService;

    [HttpPost("register")]
    public async ValueTask<ActionResult<RegisterResponse>> RegisterAsync(
        [FromBody] ApplicationUser applicationUser,
        [FromQuery] string password)
    {
        ApplicationUser createdUser =
            await this.authService.AddApplicationUserAsync(applicationUser, password);

        return Created($"/api/users/{createdUser.Id}", new RegisterResponse
        {
            Id = createdUser.Id,
            Email = createdUser.Email,
            FirstName = createdUser.FirstName,
            LastName = createdUser.LastName
        });
    }
}
