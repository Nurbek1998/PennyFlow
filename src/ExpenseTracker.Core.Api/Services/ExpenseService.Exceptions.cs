// ---------------------------------------------------------------
// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using ExpenseTracker.Core.Api.Exceptions;
using ExpenseTracker.Core.Api.Models;

namespace ExpenseTracker.Core.Api.Services;

public partial class ExpenseService
{
    private delegate ValueTask<Expense> ReturningExpenseFunction();
    private delegate ValueTask<IQueryable<Expense>> ReturningExpenseListFunction();

    private async ValueTask<Expense> TryCatch(ReturningExpenseFunction function)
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
        catch (NotFoundException notFoundException)
        {
            this.loggingBroker.LogError(notFoundException);
            throw;
        }
        catch (Exception exception)
        {
            this.loggingBroker.LogError(exception);
            throw new ServiceException(exception);
        }
    }

    private async ValueTask<IQueryable<Expense>> TryCatch(ReturningExpenseListFunction function)
    {
        try
        {
            return await function();
        }
        catch (Exception exception)
        {
            this.loggingBroker.LogError(exception);
            throw new ServiceException(exception);
        }
    }
}
