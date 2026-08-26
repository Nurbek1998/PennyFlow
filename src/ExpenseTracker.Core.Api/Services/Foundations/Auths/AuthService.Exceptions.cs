// ---------------------------------------------------------------
// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using ExpenseTracker.Core.Api.Exceptions;
using ExpenseTracker.Core.Api.Models;

namespace ExpenseTracker.Core.Api.Services.Foundations.Auths;

public partial class AuthService
{
    private delegate ValueTask<ApplicationUser> ReturningApplicationUserFunction();

    private async ValueTask<ApplicationUser> TryCatch(ReturningApplicationUserFunction function)
    {
        try
        {
            return await function();
        }
        catch (ValidationException validationException)
        {
            this.loggingBroker.LogError(validationException);
            throw;
        }
        catch (Exception exception)
        {
            this.loggingBroker.LogError(exception);
            throw new ServiceException(exception);
        }
    }
}
