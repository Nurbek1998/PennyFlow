// ---------------------------------------------------------------
// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using ExpenseTracker.Core.Api.Brokers;
using ExpenseTracker.Core.Api.Brokers.Identities;
using ExpenseTracker.Core.Api.Brokers.Loggings;
using ExpenseTracker.Core.Api.Models;
using Microsoft.AspNetCore.Identity;

namespace ExpenseTracker.Core.Api.Services.Foundations.Auths;

public partial class AuthService : IAuthService
{
    private readonly ISystemTypeBroker systemTypeBroker;
    private readonly ILoggingBroker loggingBroker;
    private readonly IIdentityBroker identityBroker;

    public AuthService(
        ISystemTypeBroker systemTypeBroker,
        ILoggingBroker loggingBroker,
        IIdentityBroker identityBroker)
    {
        this.systemTypeBroker = systemTypeBroker;
        this.loggingBroker = loggingBroker;
        this.identityBroker = identityBroker;
    }

    public ValueTask<ApplicationUser> AddApplicationUserAsync(
        ApplicationUser applicationUser,
        string password) =>
        TryCatch(async () =>
        {
            ValidateApplicationUserOnRegister(applicationUser, password);

            DateTimeOffset now = this.systemTypeBroker.GetCurrentDateTimeOffset();

            applicationUser.Id = this.systemTypeBroker.GetNewGuid();
            applicationUser.CreatedDate = now;
            applicationUser.UpdatedDate = now;
            applicationUser.UserName = applicationUser.Email;

            IdentityResult identityResult =
                await this.identityBroker.InsertUserAsync(applicationUser, password);

            ValidateIdentityResult(identityResult);

            return applicationUser;
        });
}
