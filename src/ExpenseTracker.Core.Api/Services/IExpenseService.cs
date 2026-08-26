// ---------------------------------------------------------------
// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using ExpenseTracker.Core.Api.Models;

namespace ExpenseTracker.Core.Api.Services;

public interface IExpenseService
{
    ValueTask<Expense> AddExpenseAsync(Expense expense);
    ValueTask<IQueryable<Expense>> RetrieveAllExpensesAsync();
    ValueTask<Expense> RetrieveExpenseByIdAsync(Guid expenseId);
    ValueTask<Expense> RemoveExpenseByIdAsync(Guid expenseId);
}
