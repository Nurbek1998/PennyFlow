// ---------------------------------------------------------------
// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using ExpenseTracker.Core.Api.Exceptions;
using ExpenseTracker.Core.Api.Models;

namespace ExpenseTracker.Core.Api.Services;

public partial class DashboardService
{
    private delegate ValueTask<DashboardSummary> ReturningDashboardSummaryFunction();

    private async ValueTask<DashboardSummary> TryCatch(ReturningDashboardSummaryFunction function)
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
