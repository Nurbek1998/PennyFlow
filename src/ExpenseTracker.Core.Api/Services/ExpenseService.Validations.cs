// ---------------------------------------------------------------
// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using ExpenseTracker.Core.Api.Exceptions;
using ExpenseTracker.Core.Api.Models;

namespace ExpenseTracker.Core.Api.Services;

public partial class ExpenseService
{
    private void ValidateExpenseOnAdd(Expense expense)
    {
        ValidateExpenseIsNotNull(expense);

        Validate(
            (Rule: IsInvalid(expense.Amount), Parameter: nameof(Expense.Amount)),
            (Rule: IsInvalid(expense.Description), Parameter: nameof(Expense.Description)),
            (Rule: IsInvalid(expense.CategoryId), Parameter: nameof(Expense.CategoryId)));
    }

    private static void ValidateExpenseBalance(decimal amount, decimal balance)
    {
        if (amount > balance)
        {
            var validationException = new ValidationException("Expense amount exceeds current balance.");

            validationException.UpsertDataList(
                key: nameof(Expense.Amount),
                value: "Insufficient balance.");

            validationException.ThrowIfContainsErrors();
        }
    }

    private static void ValidateExpenseId(Guid expenseId) =>
        Validate((Rule: IsInvalid(expenseId), Parameter: nameof(Expense.Id)));

    private static void ValidateExpenseIsNotNull(Expense expense)
    {
        if (expense is null)
            throw new ValidationException("Expense is null.");
    }

    private static void ValidateStorageExpense(Expense? maybeExpense, Guid expenseId)
    {
        if (maybeExpense is null)
            throw new NotFoundException($"Expense not found with id: {expenseId}");
    }

    private static void ValidateStorageCategory(Category? maybeCategory, Guid categoryId)
    {
        if (maybeCategory is null)
            throw new NotFoundException($"Category not found with id: {categoryId}");
    }

    private static dynamic IsInvalid(Guid id) => new
    {
        Condition = id == Guid.Empty,
        Message = "Id is required"
    };

    private static dynamic IsInvalid(string? text) => new
    {
        Condition = string.IsNullOrWhiteSpace(text),
        Message = "Text is required"
    };

    private static dynamic IsInvalid(decimal amount) => new
    {
        Condition = amount <= 0,
        Message = "Amount must be greater than zero"
    };

    private static void Validate(params (dynamic Rule, string Parameter)[] validations)
    {
        var validationException = new ValidationException();

        foreach (var (rule, parameter) in validations)
        {
            if (rule.Condition)
            {
                validationException.UpsertDataList(
                    key: parameter,
                    value: rule.Message);
            }
        }

        validationException.ThrowIfContainsErrors();
    }
}
