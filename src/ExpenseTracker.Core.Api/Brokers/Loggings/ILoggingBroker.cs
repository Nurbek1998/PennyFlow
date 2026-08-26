// ---------------------------------------------------------------
// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

namespace ExpenseTracker.Core.Api.Brokers.Loggings;

public interface ILoggingBroker
{
    void LogError(Exception exception);
    void LogInformation(string message);
}
