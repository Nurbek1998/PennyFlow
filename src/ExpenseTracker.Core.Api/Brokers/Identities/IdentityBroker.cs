// ---------------------------------------------------------------
// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using System.Security.Claims;
using ExpenseTracker.Core.Api.Models;
using Microsoft.AspNetCore.Identity;

namespace ExpenseTracker.Core.Api.Brokers.Identities;

public class IdentityBroker : IIdentityBroker
{
    private readonly UserManager<ApplicationUser> userManager;
    private readonly IHttpContextAccessor httpContextAccessor;

    public IdentityBroker(
        UserManager<ApplicationUser> userManager,
        IHttpContextAccessor httpContextAccessor)
    {
        this.userManager = userManager;
        this.httpContextAccessor = httpContextAccessor;
    }

    public IQueryable<ApplicationUser> GetAll() =>
        this.userManager.Users;

    public async Task<ApplicationUser> GetMeAsync()
    {
        var principal = this.httpContextAccessor.HttpContext?.User;

        return await this.userManager.GetUserAsync(principal);
    }

    public ValueTask<Guid> GetCurrentUserIdAsync()
    {
        string? idClaim = this.httpContextAccessor.HttpContext?.User
            .FindFirst(ClaimTypes.NameIdentifier)?.Value;

        Guid userId = Guid.TryParse(idClaim, out Guid parsedId) ? parsedId : Guid.Empty;

        return ValueTask.FromResult(userId);
    }

    public async ValueTask<IdentityResult> InsertUserAsync(
        ApplicationUser applicationUser,
        string password) =>
        await this.userManager.CreateAsync(applicationUser, password);
}
