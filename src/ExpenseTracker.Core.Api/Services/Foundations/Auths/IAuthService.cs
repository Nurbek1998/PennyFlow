// ---------------------------------------------------------------
// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using ExpenseTracker.Core.Api.Models;

namespace ExpenseTracker.Core.Api.Services.Foundations.Auths;

public interface IAuthService
{
    ValueTask<ApplicationUser> AddApplicationUserAsync(
        ApplicationUser applicationUser,
        string password);
}
