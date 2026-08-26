// ---------------------------------------------------------------
// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

namespace ExpenseTracker.Core.Api.Exceptions;

public class ServiceException : Exception
{
    public ServiceException(Exception innerException)
        : base("Service error occurred.", innerException) { }
}
