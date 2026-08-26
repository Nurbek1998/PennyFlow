// ---------------------------------------------------------------
// Copyright (c) Coalition of the Good-Hearted Engineers
// FREE TO USE TO CONNECT THE WORLD
// ---------------------------------------------------------------

using ExpenseTracker.Core.Api.Brokers;
using ExpenseTracker.Core.Api.Brokers.Identities;
using ExpenseTracker.Core.Api.Brokers.Loggings;
using ExpenseTracker.Core.Api.Brokers.Storages;
using ExpenseTracker.Core.Api.Models;

namespace ExpenseTracker.Core.Api.Services;

public partial class ExpenseService : IExpenseService
{
    private readonly IStorageBroker storageBroker;
    private readonly ISystemTypeBroker systemTypeBroker;
    private readonly ILoggingBroker loggingBroker;
    private readonly IIdentityBroker identityBroker;

    public ExpenseService(
        IStorageBroker storageBroker,
        ISystemTypeBroker systemTypeBroker,
        ILoggingBroker loggingBroker,
        IIdentityBroker identityBroker)
    {
        this.storageBroker = storageBroker;
        this.systemTypeBroker = systemTypeBroker;
        this.loggingBroker = loggingBroker;
        this.identityBroker = identityBroker;
    }

    public ValueTask<Expense> AddExpenseAsync(Expense expense) =>
        TryCatch(async () =>
        {
            ValidateExpenseOnAdd(expense);

            Guid currentUserId = await this.identityBroker.GetCurrentUserIdAsync();
            expense.UserId = currentUserId;

            Category? maybeCategory =
                await this.storageBroker.SelectByIdAsync<Category>(expense.CategoryId);

            ValidateStorageCategory(maybeCategory, expense.CategoryId);

            if (maybeCategory!.Type == CategoryType.Expense)
            {
                decimal currentBalance = await CalculateBalanceAsync(currentUserId);
                ValidateExpenseBalance(expense.Amount, currentBalance);
            }

            expense.Id = this.systemTypeBroker.GetNewGuid();
            expense.CreatedDate = this.systemTypeBroker.GetCurrentDateTimeOffset();
            expense.UpdatedDate = expense.CreatedDate;

            return await this.storageBroker.InsertAsync(expense);
        });

    public ValueTask<IQueryable<Expense>> RetrieveAllExpensesAsync() =>
        TryCatch(async () =>
        {
            Guid currentUserId = await this.identityBroker.GetCurrentUserIdAsync();

            IQueryable<Expense> allExpenses =
                await this.storageBroker.SelectAllAsync<Expense>();

            return allExpenses.Where(expense => expense.UserId == currentUserId);
        });

    public ValueTask<Expense> RetrieveExpenseByIdAsync(Guid expenseId) =>
        TryCatch(async () =>
        {
            ValidateExpenseId(expenseId);

            Expense? maybeExpense =
                await this.storageBroker.SelectByIdAsync<Expense>(expenseId);

            ValidateStorageExpense(maybeExpense, expenseId);

            return maybeExpense!;
        });

    public ValueTask<Expense> RemoveExpenseByIdAsync(Guid expenseId) =>
        TryCatch(async () =>
        {
            ValidateExpenseId(expenseId);

            Expense? maybeExpense =
                await this.storageBroker.SelectByIdAsync<Expense>(expenseId);

            ValidateStorageExpense(maybeExpense, expenseId);

            return await this.storageBroker.DeleteAsync(maybeExpense!);
        });

    private async ValueTask<decimal> CalculateBalanceAsync(Guid userId)
    {
        IQueryable<Expense> allExpenses =
            await this.storageBroker.SelectAllAsync<Expense>();

        IQueryable<Category> allCategories =
            await this.storageBroker.SelectAllAsync<Category>();

        List<Expense> userExpenses = allExpenses
            .Where(expense => expense.UserId == userId)
            .ToList();

        List<Category> categories = allCategories.ToList();

        decimal totalIncome = userExpenses
            .Join(
                categories,
                expense => expense.CategoryId,
                category => category.Id,
                (expense, category) => new { expense.Amount, category.Type })
            .Where(x => x.Type == CategoryType.Income)
            .Sum(x => x.Amount);

        decimal totalExpense = userExpenses
            .Join(
                categories,
                expense => expense.CategoryId,
                category => category.Id,
                (expense, category) => new { expense.Amount, category.Type })
            .Where(x => x.Type == CategoryType.Expense)
            .Sum(x => x.Amount);

        return totalIncome - totalExpense;
    }
}
