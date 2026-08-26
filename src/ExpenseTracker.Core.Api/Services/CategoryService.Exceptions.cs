// ---------------------------------------------------------------
// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using ExpenseTracker.Core.Api.Exceptions;
using ExpenseTracker.Core.Api.Models;

namespace ExpenseTracker.Core.Api.Services;

public partial class CategoryService
{
    private delegate ValueTask<Category> ReturningCategoryFunction();
    private delegate ValueTask<IQueryable<Category>> ReturningCategoryListFunction();

    private async ValueTask<Category> TryCatch(ReturningCategoryFunction function)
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

    private async ValueTask<IQueryable<Category>> TryCatch(ReturningCategoryListFunction function)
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
