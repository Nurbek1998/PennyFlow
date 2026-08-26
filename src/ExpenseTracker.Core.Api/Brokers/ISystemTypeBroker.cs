// ---------------------------------------------------------------
// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

namespace ExpenseTracker.Core.Api.Brokers;

public interface ISystemTypeBroker
{
    Guid GetNewGuid();
    DateTimeOffset GetCurrentDateTimeOffset();
}
