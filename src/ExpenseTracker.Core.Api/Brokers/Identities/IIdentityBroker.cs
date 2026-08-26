// ---------------------------------------------------------------
// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using ExpenseTracker.Core.Api.Models;
using Microsoft.AspNetCore.Identity;

namespace ExpenseTracker.Core.Api.Brokers.Identities;

public interface IIdentityBroker
{
    Task<ApplicationUser> GetMeAsync();
    IQueryable<ApplicationUser> GetAll();
    ValueTask<Guid> GetCurrentUserIdAsync();
    ValueTask<IdentityResult> InsertUserAsync(ApplicationUser applicationUser, string password);
}
