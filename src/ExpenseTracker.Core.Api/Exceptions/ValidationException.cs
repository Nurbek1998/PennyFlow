// ---------------------------------------------------------------
// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

namespace ExpenseTracker.Core.Api.Exceptions;

public class ValidationException : Exception
{
    public ValidationException()
        : base("Validation errors occurred.") { }

    public ValidationException(string message)
        : base(message) { }

    public void UpsertDataList(string key, string value)
    {
        if (!Data.Contains(key))
            Data[key] = new List<string>();

        ((List<string>)Data[key]!).Add(value);
    }

    public void ThrowIfContainsErrors()
    {
        if (Data.Count > 0)
            throw this;
    }
}
